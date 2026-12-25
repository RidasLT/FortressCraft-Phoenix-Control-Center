// The real src/Mod.cs with the real settings, light and graphics backends, driven as the native loader and the game drive it:
// every plugin component is created first (Awake), Register() is called on all of them afterwards.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using PhoenixControlCenter;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
static partial class HostTests
{
    static int pass,fail;
    internal static void Check(bool ok,string name,string detail=""){if(ok)pass++;else fail++;Console.WriteLine((ok?"PASS ":"FAIL ")+name+(detail==""?"":"  "+detail));}
    internal static void Call(object o,string method,params object[] a)=>o.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).Invoke(o,a);
    static T Peek<T>(object o,string field)=>(T)o.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    internal static PhoenixControlCenterMod Create(){var m=new PhoenixControlCenterMod();Call(m,"Awake");return m;}
    internal static void Remove(PhoenixControlCenterMod m){m.isActiveAndEnabled=false;Call(m,"OnDisable");Call(m,"OnDestroy");}
    internal static Dictionary<string,string> Frame(PhoenixControlCenterMod m,Action stack=null)
    {
        Dictionary<string,string> inside=null;Time.frameCount++;Time.Now+=1/60.0;
        if(m!=null)Call(m,"LateUpdate");PhoenixInput.Pressed=KeyCode.None;
        RenderPipelineManager.Render(Scene.Cam,stack,()=>inside=Scene.State());return inside;
    }
    internal static void Press(PhoenixControlCenterMod m,KeyCode k){PhoenixInput.Pressed=k;Frame(m);if(PhoenixInput.TextInputOwner==null){Cursor.lockState=CursorLockMode.Locked;}Frame(m);}
    internal static Parameter Row(string name)=>Surface.Last.Sections.SelectMany(s=>s.Parameters).First(p=>p.Name==name);
    internal static void NewGame(string dir){Application.persistentDataPath=dir;Directory.CreateDirectory(dir);PhoenixInput.TextInputOwner=null;Cursor.lockState=CursorLockMode.Locked;GameState.State=GameStateEnum.Playing;Scene.New();}

    internal static void Run(string dir)
    {
        Console.WriteLine("--- 1. start, shortcut and menu");
        string root=Path.Combine(dir,"a");NewGame(root);string own=Path.Combine(root,"PhoenixControlCenter");
        // Files of the combined mod and of Phoenix Global Illumination that this mod must leave alone.
        foreach(var (folder,file) in new[]{("PhoenixUltraGI","graphics-v3.cfg"),("PhoenixUltraGI","reflections-v5.cfg"),("PhoenixGlobalIllumination","eye-v1.cfg")}){Directory.CreateDirectory(Path.Combine(root,folder));File.WriteAllText(Path.Combine(root,folder,file),"Colors/Contrast=77");}
        int hooks=RenderPipelineManager.Hooks;var m=Create();
        Check(RenderPipelineManager.Hooks==hooks+1,"Awake adds one camera callback");
        var native=Scene.State();Check(Scene.Same(native,Frame(null)),"before Register it does nothing");
        m.Register();Check(RenderPipelineManager.Hooks==hooks+4,"Register adds the other three");
        Check(Debug.Lines.Any(l=>l.StartsWith("[PhoenixCC] ")) && Debug.Lines.Any(l=>l.Contains("Phoenix Control Center 0.1.0 registered / NumPad /")),"start line in the log",Debug.Lines.Last());
        for(int i=0;i<5;i++)Frame(m);Check(Surface.Shown==0,"the menu stays closed by itself");
        Press(m,KeyCode.KeypadMultiply);Check(Surface.Shown==0,"NumPad * does not open it");
        var other=new object();PhoenixInput.BeginTextInput(other);Cursor.lockState=CursorLockMode.None;Press(m,KeyCode.KeypadDivide);Check(Surface.Shown==0 && ReferenceEquals(PhoenixInput.TextInputOwner,other),"NumPad / does nothing while another mod's menu is open");PhoenixInput.EndTextInput(other);Cursor.lockState=CursorLockMode.Locked;
        PhoenixInput.Bound="<Keyboard>/numpadDivide";Press(m,KeyCode.KeypadDivide);Check(Surface.Shown==0,"not when the player has bound NumPad / to a game action");PhoenixInput.Bound="<Keyboard>/numpadMultiply";
        Press(m,KeyCode.KeypadDivide);Check(Surface.Shown==1 && PhoenixInput.OwnsTextInput(m) && Cursor.visible,"NumPad / opens it; a binding of NumPad * does not matter");PhoenixInput.Bound="";
        Check(string.Join("|",Surface.Last.Sections.Select(s=>s.Title))=="Reflections|Spot Lights|Point Lights|Surface Lighting|Diagnostics|Colors|Lighting|Atmosphere|Post Processing","the eight categories and Diagnostics");
        Check(Surface.Last.Share!=null,"Share Settings is there");
        Press(m,KeyCode.KeypadDivide);Check(PhoenixInput.TextInputOwner==null && Cursor.lockState==CursorLockMode.Locked,"NumPad / closes it");
        Press(m,KeyCode.KeypadDivide);Press(m,KeyCode.Escape);Check(PhoenixInput.TextInputOwner==null && Surface.Shown==2,"Esc closes it");
        Press(m,KeyCode.KeypadDivide);Application.isFocused=false;Call(m,"OnApplicationFocus",false);Check(PhoenixInput.TextInputOwner==null,"losing the window closes it");Application.isFocused=true;
        Check(!Directory.Exists(own),"without a change no settings folder is created");

        Console.WriteLine("--- 2. settings, persistence, one reset, Restore Game Defaults");
        Frame(m);Check(Scene.Same(native,Frame(m)),"defaults write nothing");
        Press(m,KeyCode.KeypadDivide);
        Row("Exposure comp.").Set(50);Row("Saturation").Set(-40);Row("Fog density").Set(30);Row("Sun intensity").Set(70);
        var inside=Frame(m);Check(inside["Exposure.compensation"]=="5" && inside["ColorAdjustments.saturation"]=="-40" && inside["Fog.meanFreePath"]=="400" && Scene.Same(native,Scene.State()),"changed values exist only while the camera renders",Scene.Changes(native,inside));
        Row("Saturation").ResetOne();var one=Frame(m);Check(one["ColorAdjustments.saturation"]==native["ColorAdjustments.saturation"] && one["Exposure.compensation"]=="5" && one["Fog.meanFreePath"]=="400","the arrow resets only its own setting");
        Press(m,KeyCode.KeypadDivide);Check(Scene.Same(one,Frame(m)),"the values stay after the menu closes");
        Check(File.ReadAllLines(Path.Combine(own,"graphics-v1.cfg")).OrderBy(x=>x).SequenceEqual(new[]{"Atmosphere/Fog density=30","Lighting/Exposure comp.=50","Lighting/Sun intensity=70"}),"saved in its own folder",string.Join(", ",Directory.GetFiles(own).Select(Path.GetFileName)));
        Check(File.ReadAllText(Path.Combine(root,"PhoenixUltraGI","graphics-v3.cfg"))=="Colors/Contrast=77" && Directory.GetFiles(Path.Combine(root,"PhoenixUltraGI")).Length==2 && Directory.GetFiles(Path.Combine(root,"PhoenixGlobalIllumination")).Length==1 && one["ColorAdjustments.contrast"]==native["ColorAdjustments.contrast"],"folders of the other mods are neither read nor written");
        Remove(m);Check(RenderPipelineManager.Hooks==hooks && SoftnessPass.Live==0 && Scene.Same(native,Scene.State()) && Scene.Same(native,Frame(null)),"unload removes every callback and leaves native values");
        m=Create();m.Register();Press(m,KeyCode.KeypadDivide);Check(Scene.Same(one,Frame(m)),"after a restart the same values are back (menu opened)");
        // Values that other mods or the game hold in the same frame.
        void Foreign(){var e=Scene.Stack.GetComponent<Exposure>();e.limitMin.value=-7;e.mode.value=ExposureMode.AutomaticHistogram;Scene.Stack.GetComponent<ShadowsMidtonesHighlights>().shadows.value=new Vector4(.9f,.95f,1.1f,0);Scene.Stack.GetComponent<ColorCurves>().lumVsSat.overrideState=true;Scene.Stack.GetComponent<ColorAdjustments>().postExposure.value=.5f;Scene.Stack.GetComponent<Bloom>().scatter.value=.4f;}
        Foreign();var foreign=Scene.State();Surface.Last.Defaults();var reset=Frame(m);
        Check(Scene.Same(foreign,reset) && Scene.Same(foreign,Scene.State()),"Restore Game Defaults releases this mod's values and leaves foreign ones",Scene.Changes(native,reset));
        Check(File.ReadAllText(Path.Combine(own,"graphics-v1.cfg"))=="" && File.ReadAllText(Path.Combine(own,"lights-v1.cfg"))=="1|1|100|1|1|1|0|0|100|100|0|100","and is saved");
        Scene.Stack.GetComponent<Exposure>().compensation.value=0;Row("Exposure comp.").Set(20);Frame(m,()=>{});
        bool kept=false;Time.frameCount++;Call(m,"LateUpdate");RenderPipelineManager.Render(Scene.Cam,null,()=>Scene.Stack.GetComponent<Exposure>().compensation.value=-1);kept=Scene.Stack.GetComponent<Exposure>().compensation.value==-1;
        Check(kept,"a value that another mod writes during the frame is not overwritten");Remove(m);

        Console.WriteLine("--- 3. when stored settings start to act (known, taken over unchanged from 0.3.17)");
        root=Path.Combine(dir,"b");NewGame(root);own=Path.Combine(root,"PhoenixControlCenter");Directory.CreateDirectory(own);File.WriteAllText(Path.Combine(own,"graphics-v1.cfg"),"Lighting/Exposure comp.=50\nColors/Contrast=25");File.WriteAllText(Path.Combine(own,"lights-v1.cfg"),"1|0|100|1|1|1|0|0|100|100|0|100");
        var floor=UnityBaseManager.instance.mRP=new PlanarReflectionProbe();native=Scene.State();m=Create();m.Register();
        Check(Peek<Preferences>(m,"preferences").Ground==false && Peek<GraphicsPanel>(m,"graphics").ShareItems().Count(i=>i.Get().HasValue)==2,"both files are read at start, without the menu");
        bool idle=true;for(int i=0;i<120;i++){Time.Now+=.05;idle&=Scene.Same(native,Frame(m)) && floor.weight==.75f;}
        Check(idle,"KNOWN DEFECT confirmed: until the menu is opened once the stored values are not applied","120 frames in the world, 0 changes");
        Press(m,KeyCode.KeypadDivide);for(int i=0;i<20;i++){Time.Now+=.05;inside=Frame(m);}Check(inside["Exposure.compensation"]=="5" && inside["ColorAdjustments.contrast"]=="25" && floor.weight==0,"opening the menu applies all of them");
        Press(m,KeyCode.KeypadDivide);GameState.State=GameStateEnum.Menu;for(int i=0;i<3;i++)Frame(m);Check(Scene.Same(native,Scene.State()) && floor.weight==.75f,"leaving the world gives the native values back");
        GameState.State=GameStateEnum.Playing;bool again=true;for(int i=0;i<30;i++){Time.Now+=.05;again&=Scene.Same(native,Frame(m));}Check(again,"KNOWN DEFECT confirmed: after loading a world again the menu has to be opened again");
        Press(m,KeyCode.KeypadDivide);Check(Frame(m)["Exposure.compensation"]=="5","and then they act");Remove(m);Check(floor.weight==.75f,"unload restores the floor probe");UnityBaseManager.instance.mRP=null;

        Console.WriteLine("--- 4. callback order next to another mod");
        foreach(bool first in new[]{true,false})
        {
            NewGame(Path.Combine(dir,"c"+first));float seen=-9;Action<ScriptableRenderContext,Camera> late=(c,cam)=>seen=Scene.Stack.GetComponent<Exposure>().compensation.value;
            m=Create();if(first){m.Register();RenderPipelineManager.beginCameraRendering+=late;}else{RenderPipelineManager.beginCameraRendering+=late;m.Register();}
            Press(m,KeyCode.KeypadDivide);Row("Exposure comp.").Set(50);Frame(m);Check(seen==5,"a mod that hooks the camera in Register() sees Exposure comp. of this menu, registered "+(first?"after it":"before it"),"seen "+seen);
            m.isActiveAndEnabled=false;Call(m,"OnDisable");Frame(null);Check(seen==0,"switched off: the native value");m.isActiveAndEnabled=true;Call(m,"OnEnable");Press(m,KeyCode.KeypadDivide);Press(m,KeyCode.KeypadDivide);Frame(m);Check(seen==5,"switched on again: still first");
            Remove(m);RenderPipelineManager.beginCameraRendering-=late;
        }
        Application.isBatchMode=true;NewGame(Path.Combine(dir,"d"));m=Create();m.Register();Check(RenderPipelineManager.Hooks==hooks+1 && Scene.Same(Scene.State(),Frame(m)),"inactive on a dedicated server");Remove(m);Application.isBatchMode=false;
        Check(!Debug.Lines.Any(l=>l.Contains("EXCEPTION")),"no exception in the log",Debug.Lines.FirstOrDefault(l=>l.Contains("EXCEPTION"))??"");
    }
}
