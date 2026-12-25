// The Reflections category as the player uses it: the real Mod.cs and the real menu window, a mouse, and the game's floor reflection.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using PhoenixControlCenter;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UIElements;
static class MenuTests
{
    static int pass,fail;static PhoenixControlCenterMod m;static string own;static Vector2 mouse;static Dictionary<string,string> inside;
    static void Check(bool ok,string name,string detail=""){if(ok)pass++;else fail++;Console.WriteLine((ok?"PASS ":"FAIL ")+name+(detail==""?"":"  "+detail));}
    static void Call(string method){try{m.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).Invoke(m,null);}catch(TargetInvocationException e){throw e.InnerException;}}
    static VisualElement Root=>UIDocument.Last.rootVisualElement;
    static readonly string[] Three={"Ground reflections","Floor intensity","Capture specular"},Five={"Ground reflections","Floor intensity","Screen space reflections","Floor roughness filter","Capture specular"};
    static Label Text(string t)=>Root.All().OfType<Label>().FirstOrDefault(l=>l.text==t);
    static VisualElement Line(string name)=>Text(name)?.Parent;
    static bool Shown(string name)=>Line(name)?.Shown==true;
    static string Row(string name)=>string.Join("|",Line(name).All().OfType<Label>().Skip(1).Select(l=>l.text));
    static VisualElement Track(string name)=>Line(name).Kids.First(k=>k.style.width.v==Layout.Track && k is not Label);
    static VisualElement Arrow(string name)=>Line(name).Kids.Last(k=>k.generateVisualContent!=null);
    static string Status=>Root.Kids[0].Kids.OfType<Label>().Single().text;
    static string Lights=>File.ReadAllText(Path.Combine(own,"lights-v1.cfg"));
    static void Frame()
    {
        Time.frameCount++;Time.Now+=1/60.0;Floor.Update();float z=UIDocument.Last==null?1:UIDocument.Last.panelSettings.scale;PhoenixInput.MousePosition=new Vector2(mouse.x*z,Screen.height-mouse.y*z);
        Call("LateUpdate");PhoenixInput.Pressed=KeyCode.None;PhoenixInput.MouseDown=false;
        RenderPipelineManager.Render(Scene.Cam,null,()=>inside=Scene.State());Floor.Render();
        if(UIDocument.Last!=null){z=UIDocument.Last.panelSettings.scale;Root.Arrange(0,0,Screen.width/z,Screen.height/z);}
    }
    static void Frames(int n){for(int i=0;i<n;i++)Frame();}
    static void Press(KeyCode k){PhoenixInput.Pressed=k;Frame();if(PhoenixInput.TextInputOwner==null)Cursor.lockState=CursorLockMode.Locked;Frame();}
    static void Down(VisualElement v,float t=.5f){var r=v.worldBound;mouse=new Vector2(r.xMin+r.width*t,r.center.y);PhoenixInput.Mouse=PhoenixInput.MouseDown=true;Frame();}
    static void Up(){PhoenixInput.Mouse=false;Frame();}
    static void Click(VisualElement v){Down(v);Up();}
    static void Start(string dir,string name,string lights="1|1|1|1|1|1|0|10|1|50|100|1")
    {
        Application.persistentDataPath=Path.Combine(dir,name);own=Path.Combine(dir,name,"PhoenixControlCenter");Directory.CreateDirectory(own);if(lights!=null)File.WriteAllText(Path.Combine(own,"lights-v1.cfg"),lights);
        PhoenixInput.TextInputOwner=null;PhoenixInput.Mouse=false;Cursor.lockState=CursorLockMode.Locked;GameState.State=GameStateEnum.Playing;UIManager.GamePaused=false;Application.isFocused=true;UIDocument.Last=null;mouse=new Vector2(5,5);
        UnityEngine.Object.Others.Clear();UnityEngine.Object.Others.Add(new UIDocument{panelSettings=new PanelSettings{themeStyleSheet=new UnityEngine.Object()}});UIDocument.Last=null;
        Scene.New();HDCamera.Current.frameSettings.SetEnabled(FrameSettingsField.SSR,false);Floor.New();Load(); // SSR is off in the owner's game as well
    }
    static void Load(){m=new PhoenixControlCenterMod();Call("Awake");m.Register();}
    static void Unload(){m.isActiveAndEnabled=false;Call("OnDisable");Call("OnDestroy");UIDocument.Last=null;}
    // What the eye sees while nothing is touched: rows that appear or vanish, texts and dimming that change, elements made anew.
    static (int flips,int looks,int made) Watch(int frames,Action<int> each=null)
    {
        int made=VisualElement.Made+VisualElement.Cleared,looks=0;int Flips()=>Root.All().Sum(v=>v.style.Flips);int flips=Flips();string Look()=>string.Join("/",Root.All().OfType<Label>().Where(l=>l.Shown && !l.text.Contains("Default")).Select(l=>l.text+l.style.color))+string.Join("",Root.All().Select(v=>v.style.opacity));string last=Look();
        for(int i=0;i<frames;i++){each?.Invoke(i);Frame();string now=Look();if(now!=last)looks++;last=now;}
        return (Flips()-flips,looks,VisualElement.Made+VisualElement.Cleared-made);
    }
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;string dir=Directory.CreateTempSubdirectory("menu").FullName;
        try{Run(dir);}finally{Directory.Delete(dir,true);}
        Console.WriteLine($"TOTAL pass={pass} fail={fail}");return fail==0?0:1;
    }
    static void Run(string dir)
    {
        Console.WriteLine("--- 1. the owner's report: the menu open near the base, the game captures the floor every 1 to 4 frames");
        Start(dir,"report");Frames(60);Check(Floor.Probe.multiplier==.01f,"the stored floor intensity acts without the menu");
        Press(KeyCode.KeypadDivide);Frames(40);
        foreach(int interval in new[]{1,2,3,4})
        {
            Floor.Interval=interval;Frames(40);var seen=Watch(600);Check(seen==(0,0,0),$"capture every {interval} frames: nothing on the screen changes in 600 frames",$"rows appeared or vanished {seen.flips} times, looks changed {seen.looks}, elements made {seen.made}");
            int hit=0;for(int i=0;i<60;i++){string before=Lights;Click(Line("Ground reflections").Kids.OfType<Label>().Last());Frames(1+i%4);if(Lights!=before)hit++;}
            Check(hit==60,"every click on Ground reflections counts",hit+" of 60");
            int kept=0;for(int i=0;i<30;i++){var at=Shown("Capture specular")?Track("Capture specular"):null;if(at==null){Frame();continue;}Down(at,.2f);for(int k=0;k<12;k++){mouse.x+=at.worldBound.width*.05f;Frame();}Up();Frames(1+i%4);if(Lights.EndsWith("|"+Expected(at))) kept++;}
            Check(kept==30,"a drag of Capture specular is never interrupted",kept+" of 30");
            int captures=Floor.Captures,applied=Floor.Applied;Frames(240);captures=Floor.Captures-captures;applied=Floor.Applied-applied;
            Check(captures==applied,"and its value acts in every capture",$"{applied} of {captures}");
        }

        Console.WriteLine("--- 2. walking away and back with the menu open");
        Floor.Interval=3;Frames(40);string saved=Lights;var lines=Three.Select(Line).ToArray();
        Floor.Near=false;Frames(40);Check(Five.Count(Shown)==5,"away from the base every row is still there",string.Join(", ",Five.Where(Shown)));
        Finish(dir,saved,lines);
        Unload();
#if !OLD
        More(dir);
#endif
    }
    static int Expected(VisualElement track){var r=track.worldBound;return (int)MathF.Round(100*Math.Clamp((mouse.x-(r.xMin+Layout.Knob/2f))/(r.width-Layout.Knob),0,1));}
    static void Finish(string dir,string saved,VisualElement[] lines)
    {
        var seen=Watch(300);Check(seen==(0,0,0),"and nothing blinks there",$"{seen}");
        Floor.Near=true;Frames(40);Check(Three.Select(Line).SequenceEqual(lines) && Lights==saved,"back at the base: the same rows, the stored values untouched");
        int made=VisualElement.Made+VisualElement.Cleared,wrong=0;
        for(int i=0;i<200;i++){Floor.Near=!Floor.Near;Floor.InView=i%3!=0;Floor.Interval=1+i%4;Floor.Lights=i%5==0?0:20+i;Frames(3+i*7%40);if(Five.Count(Shown)!=5 || !Three.Select(Line).SequenceEqual(lines))wrong++;}
        Check(wrong==0 && VisualElement.Made+VisualElement.Cleared==made && Lights==saved,"200 walks away and back, floor in and out of view, with and without lights: same rows, none made anew, nothing stored",$"{wrong} wrong");
    }
#if !OLD
    static string Note(string name)=>Line(name).All().OfType<Label>().Skip(1).First().text;
    static bool Hold(string name,float from,float to,int steps,Action<int> each)
    {
        var at=Track(name);Down(at,from);for(int i=1;i<=steps;i++){each(i);mouse.x=at.worldBound.xMin+at.worldBound.width*(from+(to-from)*i/steps);Frame();if(!ReferenceEquals(Track(name),at)){Up();return false;}}Up();return Row(name).Contains(Expected(at)+"%");
    }
    static void More(string dir)
    {
        Console.WriteLine("--- 3. using the controls while the floor comes and goes");
        Start(dir,"use");Frames(60);Press(KeyCode.KeypadDivide);Frames(40);var p=Floor.Probe;
        foreach(string name in new[]{"Floor intensity","Capture specular"})
        {
            int good=0;for(int i=0;i<20;i++){float a=i%2==0?.2f:.8f;if(Hold(name,a,1-a,30,k=>{if(k%7==0)Floor.Near=!Floor.Near;Floor.Interval=1+k%4;}))good++;Floor.Near=true;Frames(12);}
            Check(good==20,$"a drag of {name} survives every change of the floor",good+" of 20");
        }
        mouse=new Vector2(5,5);Floor.Near=false;Frames(20);Check(Status==Reflections.NoFloorHelp && Note("Ground reflections")==Reflections.NoFloor,"without a floor the menu says why nothing acts",Status);
        Hold("Floor intensity",.9f,.5f,10,_=>{});Hold("Capture specular",.9f,.3f,10,_=>{});Frames(5);string stored=Lights;var f=stored.Split('|');
        Check(p.multiplier==1 && int.Parse(f[2]) is >45 and <55 && int.Parse(f[11]) is >20 and <40,"both sliders can be set there; they are stored and the probe is not touched",stored);
        Floor.Near=true;Frames(12);Check(Math.Abs(p.multiplier-int.Parse(f[2])/100f)<1e-4 && Lights==stored,"they act as soon as the floor returns");
        mouse=new Vector2(5,5);Frames(40);Check(Status=="Arrow resets one slider","and the explanation goes away",Status);
        Floor.Near=false;Frames(20);Click(Line("Ground reflections").Kids.OfType<Label>().Last());Frames(5);Check(Lights.StartsWith("1|0|"+f[2]+"|") && p.weight==1,"Ground reflections OFF away from the base is stored, Floor intensity stays",Lights);
        Floor.Near=true;Frames(12);Check(p.weight==0 && Line("Floor intensity").style.opacity<1 && Line("Capture specular").style.opacity<1 && Status==Reflections.GroundOffHelp,"it acts on return; the two dependent rows are dimmed with a reason",Status);
        var before=Lights;Click(Track("Floor intensity"));Check(Lights==before,"a dimmed row changes nothing");
        Click(Line("Ground reflections").Kids.OfType<Label>().Last());Frames(40);Check(p.weight==1 && Status=="Arrow resets one slider" && Line("Capture specular").style.opacity==1,"ON again: everything as before");
        before=Lights;SoftnessPass.Broken=true;Frames(3);Check(Status==Reflections.BrokenHelp && Shown("Capture specular") && Lights==before,"a light pass that stopped: the row stays and says so",Status);SoftnessPass.Broken=false;Frames(3);
        Check(Note("Screen space reflections")==Reflections.SsrOff && Line("Screen space reflections").style.opacity<1,"Screen space reflections stays, dimmed: "+Note("Screen space reflections"));
        Floor.InView=false;Frames(80);Check(Status==Reflections.UnlitHelp && Shown("Capture specular") && Line("Capture specular").style.opacity==1 && Lights==before,"the floor out of view: the row stays, can be set and says why it has no effect",Status);
        Floor.InView=true;Frames(5);Check(Status=="Arrow resets one slider","in view again",Status);
        int hasty=0;foreach(int interval in new[]{1,2,3,4}){Floor.Interval=interval;Press(KeyCode.KeypadDivide);Frames(10);Press(KeyCode.KeypadDivide);for(int i=0;i<60;i++){Frame();if(Status!="Arrow resets one slider")hasty++;}Floor.Near=false;Frames(40);Floor.Near=true;Frames(11);for(int i=0;i<60;i++){Frame();if(Status!="Arrow resets one slider")hasty++;}}
        Check(hasty==0,"no explanation flashes up after opening the menu or returning to the base",$"{hasty} frames");
        Unload();

        Console.WriteLine("--- 4. stored values through every step of a session");
        Start(dir,"keep","1|1|40|1|1|1|1|10|1|50|100|30");p=Floor.Probe;p.settingsRaw.roughReflections=false;stored=Lights;int hooks=0;
        bool Acts()=>Math.Abs(p.multiplier-.4f)<1e-4 && p.settings.roughReflections;bool Native()=>p.multiplier==1 && !p.settings.roughReflections;
        void Expect(bool on,string when){Frames(20);Check((on?Acts():Native()) && Lights==stored,when,$"multiplier {p.multiplier}, filter {p.settings.roughReflections}");}
        Expect(true,"world loaded, menu never opened");hooks=RenderPipelineManager.Hooks;
        int c0=Floor.Captures,a0=Floor.Applied;Floor.Interval=3;Frames(90);Check(Floor.Captures-c0==Floor.Applied-a0 && Floor.Applied>a0,"Capture specular acts without the menu, also with a capture every third frame");
        Press(KeyCode.KeypadDivide);Expect(true,"menu open");
        Floor.Near=false;Expect(false,"away from the base: the probe has the game's values");Floor.Near=true;Expect(true,"back at the base");
        var base0=p;var room=new PlanarReflectionProbe{weight=1,multiplier=1};UnityBaseManager.instance.IntroFloorProbe=room;Frames(20);Check(Math.Abs(room.multiplier-.4f)<1e-4 && Acts(),"a second floor in a room gets the values too");
        room.isActiveAndEnabled=false;Frames(20);Check(room.multiplier==1 && Acts() && Lights==stored,"and gives them back when the player leaves");UnityBaseManager.instance.IntroFloorProbe=null;
        foreach(string tab in new[]{"Spot Lights","Colors","Lighting","Reflections"}){Click(Text(tab));Frames(5);}Expect(true,"after other categories");
        Check(Five.Count(Shown)==5,"Reflections is complete again");
        Application.isFocused=false;Frames(10);Application.isFocused=true;Expect(true,"after Alt+Tab");
        var toggle=Text("Mod Enabled").Parent.Kids[Text("Mod Enabled").Parent.Kids.IndexOf(Text("Mod Enabled"))+1];Click(toggle);Expect(false,"mod OFF");Check(Five.Count(Shown)==5,"the rows stay, locked");Click(toggle);Expect(true,"mod ON");
        Press(KeyCode.KeypadDivide);Expect(true,"menu closed");Floor.Near=false;Frames(30);Floor.Near=true;Expect(true,"away and back with the menu closed");
        for(int i=0;i<10;i++){Press(KeyCode.KeypadDivide);Frames(5);Press(KeyCode.KeypadDivide);Frames(5);}Check(RenderPipelineManager.Hooks==hooks,"ten times opened and closed: no callback twice",$"{hooks}");
        p.settingsRaw.roughReflections=false;Frames(20);Check(!p.settings.roughReflections && Lights==stored,"the game takes the filter back: its value stays there, the stored one is kept");
        Floor.Near=false;Frames(20);Floor.Near=true;Expect(true,"and it is set again at the next visit");
        Unload();Check(Native() && Lights==stored,"world left: the game's values are back");int none=RenderPipelineManager.Hooks;
        Floor.New();p=Floor.Probe;p.settingsRaw.roughReflections=false;Load();Expect(true,"game started again");Unload();Check(RenderPipelineManager.Hooks==none,"no callback left behind",$"{none}");

        Console.WriteLine("--- 5. a room that writes its own reflection strength in every frame, Ground reflections OFF");
        Start(dir,"room","1|0|40|1|1|1|0|0|100|100|0|100");p=Floor.Probe;stored=Lights;Press(KeyCode.KeypadDivide);Frames(20);Check(p.weight==0,"OFF acts at the base");
        int tries=0;float last=0;var log=Watch(1500,_=>{if(p.weight!=last && p.weight==0)tries++;p.weight=1;last=1;});
        Check(Status==Reflections.HeldHelp && Note("Ground reflections")==Reflections.Held && Row("Ground reflections").EndsWith("OFF") && Lights==stored,"the menu says that the game holds the value; the stored one is kept",Status);
        Check(Five.Count(Shown)==5 && log.flips==0,"the rows stay still");
        Floor.Near=false;Frames(20);Floor.Near=true;Frames(200);Check(p.weight==0 && Math.Abs(p.multiplier-.4f)<1e-4,"at the next floor the stored values act again, with the menu open");
        Press(KeyCode.KeypadDivide);for(int i=0;i<1500;i++){p.weight=1;Frame();}Floor.Near=false;Frames(20);Floor.Near=true;Frames(200);Check(p.weight==0 && Lights==stored,"and with the menu closed");
        Unload();

        Console.WriteLine("--- 6. the other categories");
        Start(dir,"other");Frames(30);Press(KeyCode.KeypadDivide);Floor.Interval=3;Frames(40);
        foreach(string tab in new[]{"Spot Lights","Point Lights","Surface Lighting","Colors","Lighting"})
        {
            Click(Text(tab));Frames(10);var s=Watch(300,i=>{if(i%50==0)Floor.Near=!Floor.Near;});Check(s.flips==0 && s.made==0,tab+": nothing blinks while the floor comes and goes",$"{s}");Floor.Near=true;
        }
        Unload();
    }
#endif
}
