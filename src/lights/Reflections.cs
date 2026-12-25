using System.Collections.Generic;

namespace PhoenixControlCenter
{
    internal sealed partial class Reflections : ISection
    {
        readonly Controls c;
        internal readonly Highlights Highlights;
        internal readonly Softness Softness;
        internal readonly Intensity Points, Spots;
        readonly Preferences prefs;
        bool floorPending, specPending, ssrPending;
        static readonly string[] Labels = BuildLabels();
        static string[] BuildLabels()
        {
            var labels = new string[101];
            for (int i = 0; i < labels.Length; i++) labels[i] = "Original × " + i + "%";
            return labels;
        }
        public string Title => "Reflections";
        public string Status => prefs.Failed ? "Light settings file error" : prefs.Dirty ? "Unsaved" : "Arrow resets one slider";
        // The mod is OFF: the rows show the stored values and are locked.
        internal bool Parked {get;set;}
        public IReadOnlyList<Parameter> Parameters { get; }
        internal Reflections(Controls controls, Preferences settings)
        {
            c = controls; prefs = settings;
            Highlights = new Highlights(c, prefs);
            Softness=new Softness(prefs,c);
            Points=new Intensity(1,prefs,c,Softness);
            Spots=new Intensity(2,prefs,c,Softness);
            Parameters = new[]{
                new Parameter("Ground reflections",()=>new Reading(true,true,prefs.Ground?1:0,"Floor probes",FloorNote),v=>Floor(v==1,prefs.Percent)),
                new Parameter("Floor intensity",()=>new Reading(true,prefs.Ground,prefs.Percent,Labels[prefs.Percent],prefs.Ground?FloorNote:GroundOff),v=>Floor(true,v),"%",0,100),
                new Parameter("Direct specular",Direct,v=>Change(false,v==1)),
                new Parameter("Screen space reflections",ScreenSpace,v=>Change(true,v==1)),
                new Parameter("Spotlight specular",Highlights.SpotReading,Highlights.SetSpot),
                new Parameter("Floor roughness filter",Filter,Highlights.SetFilter),
                new Parameter("Spotlight highlight softness",Softness.Read,Softness.Set,"%",0,100),
                Points.Slider("Point specular"),
                Spots.Slider("Spot specular level"),
                new Parameter("Point softness",()=>new Reading(Softness.Ready && PointCount>0 && c.Sampled && c.SpecEffective && prefs.Spec,true,prefs.PointSoft,""),
                    v=>{prefs.PointSoft=v;prefs.Dirty=true;ModLog.Write($"Point softness requested={v}%");},"%",0,100),
                new Parameter("Capture specular",()=>new Reading(true,prefs.Ground && prefs.Percent>0,prefs.Capture,"",CaptureNote),
                    v=>{prefs.Capture=v;prefs.Dirty=true;ModLog.Write($"Floor capture specular requested={v}%");},"%",0,100)
            };
            var stored=new System.Func<int>[]{()=>prefs.Ground?1:0,()=>prefs.Percent,()=>prefs.Spec?1:0,()=>prefs.Ssr?1:0,()=>prefs.Spot?1:0,()=>prefs.Filter?1:0,
                ()=>prefs.Softness,()=>prefs.PointPower,()=>prefs.SpotPower,()=>prefs.PointSoft,()=>prefs.Capture};
            for(int i=0;i<stored.Length;i++)Parameters[i].Park(()=>Parked,stored[i]);
            foreach(int index in new[]{1,7,8,10})Parameters[index].Relative(false);
            foreach(int index in new[]{6,9})Parameters[index].Relative(true);
            Parameters[1].ResetOne=()=>Floor(prefs.Ground,Parameters[1].Native());
        }
        Reading Direct() => new Reading(c.Custom && (!c.Spec || (c.Sampled && c.SpecEffective)), c.Sampled, c.Spec ? 1 : 0,
            !c.Sampled ? "Reading…" : c.SpecEffective ? "Camera on" : "Camera off");

        // The rows of the Reflections category stay where they are, whatever the game has at the moment. They show the stored
        // value, never a runtime one, and say in a note when it does not act. Floor probes come and go as the player walks.
        internal const string NoFloor="No reflective floor here", Held="The game holds this value", GroundOff="Ground reflections are off",
            Zero="Floor intensity is 0%", Unlit="No lit floor picture now", SsrOff="Off in the game", FilterOn="Already on in the game here", NoFilter="Not used by this floor", Broken="Not available at the moment";
        internal const string NoFloorHelp="No reflective floor here. Your values are kept and act as soon as it returns.",
            HeldHelp="The game holds the floor values here. Yours are kept and set again at the next floor.",
            GroundOffHelp="Ground reflections are off, so Floor intensity and Capture specular have no effect.",
            ZeroHelp="Floor intensity is 0%, so Capture specular has no effect.",
            UnlitHelp="The game draws no floor picture with lights now. Capture specular is kept and acts when it does.",
            BrokenHelp="Capture specular is not available at the moment. Its value is kept.";
        bool FloorHeld => c.Ground != prefs.Ground || c.Percent != prefs.Percent;
        string FloorNote => c.Count == 0 ? NoFloor : FloorHeld ? Held : null;
        string CaptureNote => !prefs.Ground ? GroundOff : prefs.Percent == 0 ? Zero : CaptureFailed ? Broken : c.Count == 0 ? NoFloor : dark > CaptureTrack.Hold ? Unlit : null;
        string Help => c.Count == 0 ? NoFloorHelp : FloorHeld ? HeldHelp : !prefs.Ground ? GroundOffHelp : prefs.Percent == 0 ? ZeroHelp : CaptureFailed ? BrokenHelp : dark > CaptureTrack.Hold ? UnlitHelp : null;
        Reading Filter()
        {
            bool usable = prefs.Filter || (prefs.Ground && prefs.Percent > 0);
            return new Reading(true, usable, prefs.Filter ? 1 : 0, Highlights.FilterReading().Applied,
                !usable ? prefs.Ground ? Zero : GroundOff : c.Count == 0 ? NoFloor : Highlights.FilterNote);
        }
        bool ssrUsed; // as of the last camera sample: a toggle needs a new one, and the row must not blink meanwhile
        Reading ScreenSpace()
        {
            if (c.Sampled) ssrUsed = !c.Ssr || c.SsrEffective;
            bool used = c.Custom && ssrUsed;
            return new Reading(true, used, prefs.Ssr ? 1 : 0, prefs.Ssr ? "Camera on" : "Camera off",
                !used ? SsrOff : c.Ssr != prefs.Ssr && !ssrPending ? Held : null);
        }
        void Floor(bool on, int value)
        {
            floorPending = false;
            c.SetGround(on, value);
            prefs.Ground = c.Ground; prefs.Percent = c.Percent; prefs.Dirty = true;
        }
        void Change(bool reflection, bool desired)
        {
            if ((reflection ? c.Ssr : c.Spec) != desired) c.Toggle(reflection);
            if ((reflection ? c.Ssr : c.Spec) != desired) return;
            if (reflection) { ssrPending = false; prefs.Ssr = desired; }
            else { specPending = false; prefs.Spec = desired; }
            prefs.Dirty = true;
        }
        internal bool Pending => floorPending || specPending || ssrPending;
        internal void Begin()
        {
            floorPending = !prefs.Ground || prefs.Percent != 100;
            specPending = !prefs.Spec; ssrPending = !prefs.Ssr;
        }
        // A toggle invalidates the current camera sample. Wait for another before applying the next.
        internal void ApplyPending()
        {
            if (floorPending && c.Count > 0) { floorPending = false; c.SetGround(prefs.Ground, prefs.Percent); }
            if (!c.Custom || !c.Sampled) return;
            // 0.3.17: an import can also ask for ON again while the camera setting is off.
            if (specPending && (c.SpecEffective || !c.Spec)) { specPending = false; if (c.Spec != prefs.Spec) c.Toggle(false); return; }
            if (ssrPending && (c.SsrEffective || !c.Ssr)) { ssrPending = false; if (c.Ssr != prefs.Ssr) c.Toggle(true); }
        }
        public void RestoreDefaults()
        {
            ModLog.Write("Restore button / Reflections");
            floorPending = specPending = ssrPending = false;
            c.Reset(); prefs.Defaults(); Highlights.Reset();
        }
    }
}

