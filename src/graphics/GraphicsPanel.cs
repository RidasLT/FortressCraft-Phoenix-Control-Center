using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Field=PhoenixControlCenter.GraphicsState.Field;
using F=UnityEngine.Rendering.HighDefinition.FrameSettingsField;

namespace PhoenixControlCenter
{
    internal sealed partial class GraphicsPanel
    {
        sealed class Tab:ISection
        {
            internal readonly List<Parameter> Items=new List<Parameter>();
            internal GraphicsPanel Owner;
            public string Title{get;set;}
            public string Status=>Owner.state.Failed?"Graphics settings file error":"Arrow resets one slider     /     "+Owner.gpu;
            public IReadOnlyList<Parameter> Parameters=>Items;
            public void RestoreDefaults()=>Owner.Reset();
        }
        readonly GraphicsState state;
        readonly List<Tab> tabs=new List<Tab>();
        readonly List<Action> sample=new List<Action>(), restore=new List<Action>();
        readonly FrameTiming[] timing=new FrameTiming[1];
        string gpu="GPU timing unavailable";
        HDCamera hd;
        Light sun;
        HDAdditionalLightData sunData;
        int cameraId,last=-100;
        bool inside,blocked,timingFailed,shown;
        internal GraphicsPanel(string folder)
        {
            state=new GraphicsState(Path.Combine(folder,"graphics-v1.cfg"),ModLog.Write);
            Setup();
            state.Load();
        }
        internal ISection[] Pages(ISection[] existing)
        {
            var pages=new List<ISection>(existing);pages.AddRange(tabs);return pages.ToArray();
        }
        Tab Page(string title)
        {
            var tab=new Tab{Title=title,Owner=this};tabs.Add(tab);return tab;
        }
        Field Add(Tab page,string group,string name,int min=0,int max=1,string unit=null)
        {
            var f=new Field(state,page.Title,group,name,min,max,unit);
            page.Items.Add(f.UI);return f;
        }
        bool Flag(F f)=>hd.frameSettings.IsEnabled(f);
        bool Post(F f)=>Flag(F.Postprocess) && Flag(f) && CoreUtils.ArePostProcessesEnabled(hd.camera);
        T Get<T>() where T:VolumeComponent=>hd.volumeStack.GetComponent<T>();

        void Bind<T>(Field[] fields,Func<bool> gate,Func<T> read,Action<T> write,Func<T,T> adjust,bool sunlight=false,Func<T,string> describe=null)
        {
            string ShowValue(T v)=>describe==null?v.ToString():describe(v);
            var frame=new FrameValue<T>(read,write);
            bool wasAvailable=false,broken=false;
            int previousTarget=0;
            sample.Add(()=>{
                // Without the menu only the bindings that the player changed do any work.
                if(!shown && !Array.Exists(fields,f=>f.Desired.HasValue || f.Pending))return;
                bool available=false;
                if(!broken)
                    try{available=gate();}
                    catch(Exception e){broken=true;ModLog.Write(fields[0].Key+" unavailable "+e);}
                if(!available)
                {
                    foreach(var f in fields)
                    {
                        f.Visible=false;
                        if(f.Pending || (wasAvailable && f.Desired.HasValue))
                            ModLog.Write($"{f.Key} camera={cameraId} original=unavailable requestedUI={f.Desired} applied=none reason=inactive frame gate, mode or target {gpu}");
                        f.Pending=false;
                    }
                    wasAvailable=false;return;
                }
                try
                {
                    int targetId=sunlight?sun.GetInstanceID():cameraId;
                    var original=read();
                    var requested=adjust(original);
                    if(state.Parked)return; // the rows show the game's values, nothing is written
                    frame.Apply(requested);
                    foreach(var f in fields)
                    {
                        if(f.Pending || ((!wasAvailable || previousTarget!=targetId) && f.Desired.HasValue))
                        {
                            string target=sunlight?"sun#"+sun.GetInstanceID():"volumeStack#"+cameraId;
                            bool exact=EqualityComparer<T>.Default.Equals(frame.Applied,requested);
                            ModLog.Write($"{f.Key} target={target} original={ShowValue(original)} requestedUI={f.Desired?.ToString()??"game"} requested={ShowValue(requested)} applied={ShowValue(frame.Applied)} readback={(exact?"OK":"clamped/mismatch")} frame={Time.frameCount} {gpu}");
                        }
                        f.Pending=false;
                    }
                    previousTarget=targetId;wasAvailable=true;
                }
                catch(Exception e)
                {
                    broken=true;
                    foreach(var f in fields)f.Visible=false;
                    ModLog.Write($"{fields[0].Key} camera={cameraId} failed {e}");
                    frame.Restore();
                }
            });
            restore.Add(()=>{
                if(!frame.Restore())
                {
                    broken=true;
                    ModLog.Write(fields[0].Key+" restore mismatch or external change, suspended");
                }
            });
        }
        void Volume<T>(Field[] fields,Func<bool> gate,Func<VolumeParameter<T>> resolve,Func<T,T> adjust)
        {
            VolumeParameter<T> target=null;
            Bind(fields,()=>gate() && (target=resolve())!=null,()=>target.value,v=>target.value=v,adjust);
        }
        void Number(Tab tab,string group,string name,Func<bool> gate,Func<VolumeParameter<float>> resolve,
                    int min,int max,float scale=1,string unit="",int on=0)
        {
            var toggle=on>0?Add(tab,group,group):null;
            var f=Add(tab,group,name,min,max,unit);
            if(scale!=1 && unit!="%")f.UI.Format=v=>(v/scale).ToString("0.##")+unit;
            if(toggle!=null)
            {
                f.Changed=v=>toggle.Change(v>0?1:0);
                toggle.Changed=v=>{if(v==1 && (f.Desired??f.Original)<=0)f.Change(on);};
            }
            Volume<float>(toggle==null?new[]{f}:new[]{toggle,f},gate,resolve,x=>{
                f.Sample(Mathf.RoundToInt(x*scale));
                f.NativeText=Math.Abs(x-f.Original/scale)>.00001f || f.Original<min || f.Original>max ? x : (float?)null;
                if(toggle!=null && toggle.Sample(x>0?1:0)==0)return 0;
                return f.Desired.HasValue?f.Desired.Value/scale:x;
            });
        }
        void Switch(Tab t,string group,string name,Func<bool> gate,Func<VolumeParameter<bool>> resolve)
        {
            var f=Add(t,group,name);
            Volume<bool>(new[]{f},gate,resolve,x=>f.Sample(x?1:0)!=0);
        }
        void Choice<T>(Tab tab,string group,string name,Func<bool> gate,Func<VolumeParameter<T>> resolve,T[] options) where T:struct
        {
            var f=Add(tab,group,name,0,options.Length-1,"");
            f.UI.Cycle=true;f.UI.Format=v=>options[v].ToString();
            Volume<T>(new[]{f},()=>gate() && Array.IndexOf(options,resolve().value)>=0,resolve,x=>options[f.Sample(Array.IndexOf(options,x))]);
        }
        // HDRP extinction = 1 / meanFreePath. Zero is a sentinel for the master fog gate.
        void Density(Tab tab,Func<bool> gate,Func<VolumeParameter<bool>> enabled,Func<VolumeParameter<float>> path)
        {
            var density=Add(tab,"Fog density","Fog density",0,200,"%");
            VolumeParameter<bool> active=null;
            VolumeParameter<float> distance=null;
            float native=0;
            density.UI.NativeLabel=()=>"100% of zone";
            Bind<float>(new[]{density},()=>gate() && (active=enabled())!=null &&
                (distance=path())!=null && distance.value>=1f && distance.value<=float.MaxValue,
                ()=>active.value?distance.value:0f,
                value=>{
                    if(value==0)active.value=false;
                    else if(!active.value)active.value=true;
                    else distance.value=value;
                },x=>{
                    native=x;
                    int percent=density.Sample(100);
                    if(percent==100)return x;
                    if(percent==0)return 0f;
                    return (float)Math.Max(1.0,Math.Min(float.MaxValue,(double)x*100/percent));
                },describe:v=>v==0?"0% (fog off)":$"{100.0*native/v:G6}% (path={v:G7})");
        }
        void Picker(Tab t,string label,Func<bool> gate,Func<VolumeParameter<Color>> resolve,bool sunlight=false)
        {
            var rgb=new Field[3];
            int swatch=0;
            for(int i=0;i<3;i++)
            {
                rgb[i]=Add(t,label,label+" "+"RGB"[i],0,255,"");
                rgb[i].UI.Swatch=()=>swatch;
            }
            Color Adjust(Color x)
            {
                swatch=0;
                for(int i=0;i<3;i++)
                {
                    rgb[i].NativeText=x[i]<0 || x[i]>1?x[i]:(float?)null;
                    int v=rgb[i].Sample(Mathf.Clamp(Mathf.RoundToInt(x[i]*255),0,255));
                    if(rgb[i].Desired.HasValue)x[i]=v/255f;
                    swatch=(swatch<<8)|v;
                }
                return x;
            }
            if(sunlight)Bind<Color>(rgb,gate,()=>sun.color,v=>sun.color=v,Adjust,true);
            else Volume<Color>(rgb,gate,resolve,Adjust);
        }
        internal string Timing=>gpu;
        // A stored setting is reason enough to run.
        internal bool Wanted=>state.Fields.Exists(f=>f.Desired.HasValue);
        // The mod is OFF: the native values are back, the settings stay.
        internal bool Parked
        {
            get=>state.Parked;
            set{if(state.Parked==value)return;if(value)Release();state.Parked=value;}
        }
        // menu: the rows are visible, so every binding is read. Otherwise only the changed ones.
        internal void Begin(Camera cam,bool menu=true)
        {
            if(blocked || (!menu && (state.Parked || !Wanted)))return;
            shown=menu;
            if(inside){End();blocked=true;ModLog.Write("graphics overlapping camera, suspended");return;}
            try
            {
                hd=HDCamera.GetOrCreate(cam);
                if(hd.volumeStack==null)return;
                cameraId=cam.GetInstanceID();last=Time.frameCount;inside=true;
                sun=RenderSettings.sun;sunData=null;
                if(sun && sun.type==LightType.Directional && sun.isActiveAndEnabled && sun.bakingOutput.lightmapBakeType!=LightmapBakeType.Baked)
                    sun.TryGetComponent(out sunData);
                foreach(var run in sample)run();
            }
            catch(Exception e){ModLog.Write("graphics camera="+cameraId+" "+e);blocked=true;End();}
        }
        partial void ProbeShadows();
        internal void End()
        {
            if(!inside)return;
            try{ProbeShadows();}catch(Exception e){ModLog.Write("shadow sample failed "+e.Message);}
            for(int i=restore.Count-1;i>=0;i--)
                try{restore[i]();}catch(Exception e){blocked=true;ModLog.Write("graphics restore failure "+e);}
            inside=false;hd=null;sun=null;sunData=null;
        }
        internal void Check()
        {
            if(inside){End();blocked=true;ModLog.Write("graphics missing camera end, suspended");}
            if(blocked || Time.frameCount-last>2){foreach(var f in state.Fields)f.Visible=false;}
            if(!timingFailed && !blocked && Time.frameCount-last<=2 && Time.frameCount%30==0)
            {
                try
                {
                    if(FrameTimingManager.IsFeatureEnabled())
                    {
                        FrameTimingManager.CaptureFrameTimings();
                        gpu=FrameTimingManager.GetLatestTimings(1,timing)>0 && timing[0].gpuFrameTime>0?
                            $"Recent GPU {timing[0].gpuFrameTime:0.00} ms":"GPU timing unavailable";
                    }
                }
                catch(Exception e){timingFailed=true;gpu="GPU timing unavailable";ModLog.Write("GPU timing "+e.Message);}
            }
        }
        internal void Reset(){state.Reset();Save();}
        internal void Save()=>state.Save();
        // Share Settings: true when every changed value is on disk.
        internal bool SaveNow()
        {
            if(!state.Dirty && !state.Unsaved)return true;
            state.Dirty=true;state.Save();return !state.Dirty && !state.Failed;
        }
        internal IEnumerable<ShareItem> ShareItems()
        {
            foreach(var field in state.Fields)
            {
                var f=field;
                yield return new ShareItem{Key=f.Key,Label=f.UI.Name,Min=f.UI.Min,Max=f.UI.Max,Optional=true,
                    Get=()=>f.Desired,Set=f.Change,Show=v=>f.UI.IsSwitch?v==1?"ON":"OFF":f.UI.Display(v)};
            }
        }
        internal void Release(){End();Save();foreach(var f in state.Fields){f.Visible=false;f.Pending=f.Desired.HasValue;}last=-100;}
    }
}
