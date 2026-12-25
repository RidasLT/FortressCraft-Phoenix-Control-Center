// Start without the menu, late resources, "Mod Enabled", input and idle cost of the real src/Mod.cs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PhoenixControlCenter;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
static partial class HostTests
{
    const string AllLights="1|0|100|0|0|0|1|40|50|60|70|80"; // every light setting changed
    static void Stages(string dir)
    {
        PhoenixControlCenterMod m=null;string own=null;Dictionary<string,string> inside=null,native;
        void Step(int n){for(int i=0;i<n;i++){Time.Now+=.05;inside=Frame(m);}}
        void Begin(string name,string graphics="Lighting/Exposure comp.=50\nColors/Contrast=25",string lights=AllLights,string mod=null)
        {
            NewGame(Path.Combine(dir,name));own=Path.Combine(dir,name,"PhoenixControlCenter");Directory.CreateDirectory(own);
            if(graphics!=null)File.WriteAllText(Path.Combine(own,"graphics-v1.cfg"),graphics);if(lights!=null)File.WriteAllText(Path.Combine(own,"lights-v1.cfg"),lights);if(mod!=null)File.WriteAllText(Path.Combine(own,"mod-v1.cfg"),mod);
            UnityBaseManager.instance.mRP=new PlanarReflectionProbe();Bits(true);
        }
        HDAdditionalCameraData Data(){Scene.Cam.TryGetComponent<HDAdditionalCameraData>(out var d);return d;}
        void Bits(bool on){foreach(var f in new[]{FrameSettingsField.SSR,FrameSettingsField.DirectSpecularLighting}){Data().renderingPathCustomFrameSettings.SetEnabled(f,on);Data().renderingPathCustomFrameSettingsOverrideMask.mask[(uint)f]=true;}}
        bool Bit(FrameSettingsField f)=>Data().renderingPathCustomFrameSettings.IsEnabled(f);
        PlanarReflectionProbe Floor()=>UnityBaseManager.instance.mRP;
        bool Graphics()=>inside["Exposure.compensation"]=="5" && inside["ColorAdjustments.contrast"]=="25";
        bool Lights()=>Floor().weight==0 && Floor().settings.roughReflections && !Bit(FrameSettingsField.SSR) && !Bit(FrameSettingsField.DirectSpecularLighting) && SoftnessPass.Live==1;
        bool Untouched()=>Floor().weight==.75f && Floor().multiplier==2 && !Floor().settings.roughReflections && Bit(FrameSettingsField.SSR) && Bit(FrameSettingsField.DirectSpecularLighting) && SoftnessPass.Live==0 && Scene.Same(native,Scene.State());
        int menus;

        Console.WriteLine("--- 5. start with the world, late resources");
        Begin("late");native=Scene.State();menus=Surface.Shown;
        var cam=Scene.Cam;var probe=Floor();UnityBaseManager.instance.mRP=null;var stack=HDCamera.Current.volumeStack;GameState.PlayerSpawnedAndHadUpdates=false;WorldScript.instance.localPlayerInstance.PlayerCamera=null;
        m=Create();m.Register();Step(10);WorldScript.instance.localPlayerInstance.PlayerCamera=cam;Step(10);UnityBaseManager.instance.mRP=probe;
        Check(Untouched(),"nothing happens before the player is in the world");UnityBaseManager.instance.mRP=null;
        GameState.PlayerSpawnedAndHadUpdates=true;HDCamera.Current.volumeStack=null;Time.frameCount++;Call(m,"LateUpdate");RenderPipelineManager.Render(Scene.Cam,null,null);HDCamera.Current.volumeStack=stack;
        Step(10);Check(Graphics() && !Bit(FrameSettingsField.SSR),"it starts as soon as the camera and its volumes are there");
        UnityBaseManager.instance.mRP=probe;Step(10);Check(Graphics() && Lights() && Surface.Shown==menus,"a floor probe that appears later gets its values too, without the menu");
        // The game replaces the camera.
        var old=Data();Scene.New();Bits(true);Step(1);Step(10);Check(Graphics() && Lights() && old.renderingPathCustomFrameSettings.IsEnabled(FrameSettingsField.SSR),"a new camera gets the values, the old one its own back");
        WorldScript.instance.localPlayerInstance.PlayerCamera=null;Step(2);Check(Floor().weight==.75f && SoftnessPass.Live==0,"without a camera everything is given back");
        WorldScript.instance.localPlayerInstance.PlayerCamera=Scene.Cam;Step(10);Check(Graphics() && Lights(),"and set again when it returns");
        // Another world: the loader removes the component and registers a new one.
        for(int w=0;w<3;w++){int hooks=RenderPipelineManager.Hooks;Remove(m);native=Scene.State();Check(Untouched(),"world "+(w+1)+" left: native values");Scene.New();Bits(true);native=Scene.State();UnityBaseManager.instance.mRP=new PlanarReflectionProbe();m=Create();m.Register();Step(20);Check(Graphics() && Lights() && RenderPipelineManager.Hooks==hooks,"next world: set again, no callback twice");}
        Remove(m);
        foreach(var (g,l,name) in new[]{("Colors/Contrast=25",(string)null,"only graphics settings"),(null,"1|1|100|1|0|1|0|0|100|100|0|100","only one light setting")})
        {Begin("one "+name.Length,g,l);m=Create();m.Register();Step(20);Check(g!=null?inside["ColorAdjustments.contrast"]=="25" && SoftnessPass.Live==0:!Bit(FrameSettingsField.SSR),name+" start it as well");Remove(m);}
        Begin("damaged","Colors/Contrast=9999","nonsense","?");native=Scene.State();m=Create();m.Register();Step(20);Check(Untouched() && Scene.Same(native,inside) && File.ReadAllText(Path.Combine(own,"lights-v1.cfg"))=="nonsense","damaged files: the game's own image, files left alone");Remove(m);

        Console.WriteLine("--- 6. values that the game takes back, passes that stop");
        Begin("yield",null,"1|1|100|1|0|1|0|0|100|100|0|100");m=Create();m.Register();Step(20);
        void Game(){Data().renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSR,true);Data().renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.SSR]=true;}
        Game();Step(5);Check(Bit(FrameSettingsField.SSR),"a changed quality option is respected at first");Step(60);Check(!Bit(FrameSettingsField.SSR),"then the stored setting is applied again");
        for(int i=0;i<2;i++){Game();Step(65);}Game();Step(400);Check(Bit(FrameSettingsField.SSR),"after three times the game keeps the value");Remove(m);Check(Bit(FrameSettingsField.SSR),"and it is not written on unload");
        Begin("pass",null,"1|1|100|1|1|1|0|40|100|100|0|100");SoftnessPass.Broken=true;int made=SoftnessPass.Made;m=Create();m.Register();Step(600);
        Check(SoftnessPass.Made-made==1+Retry.Limit && SoftnessPass.Live==1,"a stopped light pass is made again three times, not for ever",(SoftnessPass.Made-made)+" made");SoftnessPass.Broken=false;Remove(m);

        Console.WriteLine("--- 7. Mod Enabled");
        Begin("master");native=Scene.State();m=Create();m.Register();Step(20);int all=RenderPipelineManager.Hooks;
        string[] files=Directory.GetFiles(own).OrderBy(x=>x).ToArray();var texts=files.Select(File.ReadAllText).ToArray();bool Kept()=>files.Select(File.ReadAllText).Zip(texts).All(x=>x.First==x.Second);
        void Foreign(){Scene.Stack.GetComponent<Exposure>().limitMin.value=-7;Scene.Stack.GetComponent<ShadowsMidtonesHighlights>().shadows.value=new Vector4(.9f,.95f,1.1f,0);}
        Foreign();native=Scene.State();Press(m,KeyCode.KeypadDivide);
        for(int k=0;k<20;k++){Surface.Last.Master.Set(0);if(k==0){Check(Untouched(),"OFF gives everything back at once");Step(3);Check(Scene.Same(native,inside) && Untouched(),"and nothing is written afterwards; values of other mods stay");}Step(1);Surface.Last.Master.Set(1);Step(15);}
        Check(Graphics() && Lights() && Kept() && RenderPipelineManager.Hooks==all,"ON brings the stored values back, 20 times, without a restart");
        Surface.Last.Master.Set(0);Step(5);var rows=Surface.Last.Sections.SelectMany(s=>s.Parameters).ToArray();
        Check(rows.Take(11).All(p=>p.Read().Supported) && rows.All(p=>!p.Read().Enabled) && Row("Contrast").Read().Value==25 && Row("Floor intensity").Read().Value==100 && Row("Capture specular").Read().Value==80,"OFF: the menu shows the stored values, locked");
        foreach(var p in rows)p.Set(p.Read().Value==p.Min?p.Max:p.Min);Step(5);Check(Kept() && Untouched(),"a locked row changes nothing");
        Press(m,KeyCode.KeypadDivide);int searches=UnityEngine.Object.Searches;Step(200);Check(UnityEngine.Object.Searches==searches && Untouched(),"OFF with the menu closed: no search, no work");
        Remove(m);m=Create();m.Register();Step(20);Check(Untouched() && Kept(),"OFF survives a restart");
        Press(m,KeyCode.KeypadDivide);Check(Surface.Last.Alive && Surface.Last.Master.Read().Value==0,"and the menu still opens");
        // Share import and Restore Game Defaults while OFF change what is stored.
        void Import(string key,int? v)=>Peek<Reflections>(m,"section").ShareItems().Concat(Peek<GraphicsPanel>(m,"graphics").ShareItems()).Single(i=>i.Key==key).Set(v);
        Import("Reflections/Floor intensity",50);Import("Reflections/Screen space reflections",1);Import("Colors/Contrast",-30);Step(10);Check(Untouched() && Row("Contrast").Read().Value==-30 && Row("Floor intensity").Read().Value==50,"an import while OFF is stored and shown, not applied");
        Surface.Last.Master.Set(1);Step(20);Check(inside["ColorAdjustments.contrast"]=="-30" && Floor().multiplier==1 && Bit(FrameSettingsField.SSR) && !Bit(FrameSettingsField.DirectSpecularLighting),"then ON applies it");Surface.Last.Master.Set(0);
        Surface.Last.Defaults();Step(5);Check(Untouched(),"Restore Game Defaults while OFF");Surface.Last.Master.Set(1);Step(20);Check(Scene.Same(native,inside) && Floor().weight==.75f && Bit(FrameSettingsField.SSR),"then ON: the game's own image");Remove(m);

        Console.WriteLine("--- 8. input: walking, Alt+Tab, pause, other menus");
        Begin("input",null,null);m=Create();m.Register();Press(m,KeyCode.KeypadDivide);
        void RightClick(){PhoenixInput.Right=PhoenixInput.RightDown=true;Step(1);PhoenixInput.RightDown=false;Step(2);PhoenixInput.Right=false;Step(1);}
        RightClick();Check(PhoenixInput.TextInputOwner==null && Cursor.lockState==CursorLockMode.Locked && !Cursor.visible && Surface.Last.Alive && !Surface.Last.Hidden && Surface.Last.Walking,"right click: the player walks and looks around, the menu stays visible");
        Check(UIManager.Rules.Count==1 && UIManager.Rules["PhoenixControlCenter.Walk"]==(UIRules.RestrictBuilding|UIRules.RestrictInteracting),"building, digging and machines are off meanwhile");
        int pressed=Surface.Pressable;PhoenixInput.Mouse=true;Step(5);PhoenixInput.Mouse=false;Step(5);Check(Surface.Pressable==pressed,"a click while walking reaches no control");
        RightClick();Check(PhoenixInput.OwnsTextInput(m) && Cursor.visible && UIManager.Rules.Count==0,"right click again: the mouse is back in the menu");
        RightClick();Press(m,KeyCode.KeypadDivide);Check(!Surface.Last.Alive && UIManager.Rules.Count==0 && PhoenixInput.TextInputOwner==null,"NUM / closes it while walking");
        Press(m,KeyCode.KeypadDivide);int shown=Surface.Shown;var same=Surface.Last;
        for(int k=0;k<30;k++)
        {
            Application.isFocused=false;Step(5);if(k%2==0){UIManager.GamePaused=true;PhoenixInput.TextInputOwner=null;Cursor.lockState=CursorLockMode.None;}Step(5);
            if(k==0)Check(Surface.Last.Hidden && !Surface.Last.Walking,"Alt+Tab into the pause screen hides the menu");
            Application.isFocused=true;Step(3);if(UIManager.GamePaused){if(k==0)Check(Surface.Last.Hidden && PhoenixInput.TextInputOwner==null,"it does not disturb the pause screen");UIManager.GamePaused=false;Cursor.lockState=CursorLockMode.Locked;}Step(5);
            if(k%3==0){RightClick();RightClick();}
        }
        Check(Surface.Last==same && Surface.Shown==shown && !same.Hidden && PhoenixInput.OwnsTextInput(m) && UIManager.Rules.Count==0 && RenderPipelineManager.Hooks==all,"after 30 rounds the same single menu is back, no callback twice");
        WorldScript.instance.localPlayerInstance.PlayerCamera=null;Step(3);Check(same.Hidden && PhoenixInput.TextInputOwner==null,"a camera missing for a moment sets it aside");WorldScript.instance.localPlayerInstance.PlayerCamera=Scene.Cam;Step(5);Check(!same.Hidden && PhoenixInput.OwnsTextInput(m),"and it returns with the camera");
        RightClick();var other=new OtherMod();PhoenixInput.BeginTextInput(other);Step(3);Check(!same.Alive && ReferenceEquals(PhoenixInput.TextInputOwner,other) && UIManager.Rules.Count==0,"the menu of another mod, opened while walking, replaces it");PhoenixInput.EndTextInput(other);
        Press(m,KeyCode.KeypadDivide);RightClick();GameState.State=GameStateEnum.Loading;Step(2);Check(!Surface.Last.Alive && PhoenixInput.TextInputOwner==null && UIManager.Rules.Count==0,"leaving the world closes it");GameState.State=GameStateEnum.Playing;
        Press(m,KeyCode.KeypadDivide);RightClick();Remove(m);Check(!Surface.Last.Alive && UIManager.Rules.Count==0 && PhoenixInput.TextInputOwner==null,"unloading while walking leaves nothing behind");

        Console.WriteLine("--- 9. cost with the menu closed");
        long Cost(out int found,out int lines)
        {
            Step(60);found=UnityEngine.Object.Searches;lines=Debug.Lines.Count;var tick=(Action)Delegate.CreateDelegate(typeof(Action),m,"LateUpdate");
            for(int i=0;i<50;i++){Time.frameCount++;tick();}
            long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<1000;i++){Time.frameCount++;tick();}long used=GC.GetAllocatedBytesForCurrentThread()-before;
            Step(200);found=UnityEngine.Object.Searches-found;lines=Debug.Lines.Count-lines;return used/1000;
        }
        Begin("idle",null,null);m=Create();m.Register();long bytes=Cost(out int f1,out int l1);Check(bytes==0 && f1==0 && l1==0,"game defaults: no allocation, no object search, no log line",$"{bytes} bytes per frame, {f1} searches, {l1} lines");Remove(m);
        Begin("busy",lights:"1|0|50|0|0|1|1|40|50|60|70|80");m=Create();m.Register();bytes=Cost(out f1,out l1);Check(bytes==0 && f1==0 && l1==0,"stored settings: the same",$"{bytes} bytes per frame, {f1} searches, {l1} lines");Remove(m);UnityBaseManager.instance.mRP=null;
    }
    sealed class OtherMod:FortressCraftMod{public override ModRegistrationData Register()=>null;}
}
