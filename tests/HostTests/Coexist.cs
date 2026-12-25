// This mod and the exposure part of Phoenix Global Illumination on one volume stack, each with its own camera callbacks, compared frame by
// frame with the combined 0.3.17, where one panel applied both in a fixed order. The GI sources are read from their own project, never copied.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
static class Feed
{
    // Stands in for the two asynchronous GPU readbacks: a scene that goes from light to dark and back, read two frames late.
    internal static Action<int,float> Exposed;internal static Action<float> Metered;static readonly Queue<(int frame,Action run)> due=new();
    internal static float Scene(int frame){int f=frame%1000;return f<8?-1:f<70?-8.5f:-.5f;}
    internal static void History(int frame){float ev=Math.Clamp(Scene(frame),-7,0);due.Enqueue((frame+2,()=>Exposed(frame,ev)));}
    internal static void Meter(int frame)=>due.Enqueue((frame+2,()=>Metered(Scene(frame))));
    internal static void Deliver(){while(due.Count>0 && due.Peek().frame<=Time.frameCount)due.Dequeue().run();}
    internal static void Clear()=>due.Clear();
}
#if RECORD
namespace PhoenixControlCenter
#else
namespace PhoenixGlobalIllumination
#endif
{
    internal sealed class ExposureHistory{internal ExposureHistory(Action<int,float> s){Feed.Exposed=s;} internal bool Reset(HDCamera c)=>Time.frameCount%1000==40; internal void Request(HDCamera c,int f)=>Feed.History(f);}
    internal sealed class SceneMeter{internal bool Broken=>false;internal SceneMeter(Action<float> s){Feed.Metered=s;} internal void Request()=>Feed.Meter(Time.frameCount);}
#if !RECORD
    internal static class PlantFinder{internal static void Find(Vector3 eye,float range,List<GameObject> into)=>into.Clear();}
#endif
}
static class Coexist
{
    const int Cases=60,Frames=110;
    // The same random settings for both programs, by key and in a fixed order.
    static Dictionary<string,int?> Settings(int n,IEnumerable<(string key,int min,int max)> items)
    {
        var r=new Random(1000+n);var d=new Dictionary<string,int?>();
        foreach(var (key,min,max) in items.OrderBy(i=>i.key,StringComparer.Ordinal)){int pick=r.Next(3),v=r.Next(min,max+1);d[key]=key.EndsWith("/Eye Adaptation") || key.EndsWith("/Natural Vision")?n%5==0?0:1:key=="Lighting/Exposure comp." && n%3==0?50:pick==0?null:v;}
        return d;
    }
    static void Clock(int n){Time.frameCount=1000*(n+1);Time.Now=100*(n+1);Feed.Clear();}
    // What HDRP's histogram pass makes of it: exposure target in EV100 for a metered image.
    internal static float Target(float average){var e=Scene.Stack.GetComponent<Exposure>();float t=e.curveMap.value.Evaluate(average)-e.compensation.value;return Math.Max(e.limitMinCurveMap.value.Evaluate(average),Math.Min(e.limitMaxCurveMap.value.Evaluate(average),t));}
    static string Line(int n,StringBuilder all,Dictionary<string,int?> set,float ev)
    {
        string hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(all.ToString())));
        return FormattableString.Invariant($"{n} {hash} comp={set["Lighting/Exposure comp."]?.ToString(CultureInfo.InvariantCulture)??"game"} eye={set["Eye Adaptation/Eye Adaptation"]} target={ev:R}");
    }
    static string Dump(Dictionary<string,string> s)=>string.Join("\n",s.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>x.Key+"="+x.Value))+"\n";
#if RECORD
    internal static void Run(string dir,string file)
    {
        var o=new List<string>();
        for(int n=0;n<Cases;n++)
        {
            Scene.New(n%4==1?"edges":"game");var p=new PhoenixControlCenter.GraphicsPanel(Path.Combine(dir,"r"+n));var items=p.ShareItems().ToList();var set=Settings(n,items.Select(i=>(i.Key,i.Min,i.Max)));
            foreach(var i in items)i.Set(set[i.Key]);
            Clock(n);var all=new StringBuilder();float ev=0;
            for(int f=0;f<Frames;f++)
            {
                Time.frameCount++;Time.Now+=1/60.0;Feed.Deliver();p.Check();p.Begin(Scene.Cam);all.Append(Dump(Scene.State()));if(f==60)ev=Target(-8.5f);p.End();
            }
            o.Add(Line(n,all,set,ev));p.Release();
        }
        File.WriteAllLines(file,o);
    }
#else
    // The camera callbacks of src/Mod.cs of Phoenix Global Illumination: subscribed in Register().
    sealed class Gi
    {
        internal readonly PhoenixGlobalIllumination.ExposurePanel Panel;internal Gi(string dir){Panel=new PhoenixGlobalIllumination.ExposurePanel(dir);}
        internal void Register(){RenderPipelineManager.beginCameraRendering+=Begin;RenderPipelineManager.endCameraRendering+=End;}
        internal void Remove(){RenderPipelineManager.beginCameraRendering-=Begin;RenderPipelineManager.endCameraRendering-=End;Panel.Release();}
        void Begin(ScriptableRenderContext c,Camera cam)=>Panel.Begin(cam); void End(ScriptableRenderContext c,Camera cam)=>Panel.End();
    }
    // Adaptive Light Glare came with GI 0.1.5. It writes no HDRP value, and the recorded 0.3.17 does not know it.
    static List<PhoenixGlobalIllumination.ShareItem> Theirs(Gi g)=>g.Panel.ShareItems().Where(i=>!System.Text.RegularExpressions.Regex.IsMatch(i.Key,"/(Adaptive Light Glare|Glare Reduction|Activation Distance)$")).ToList();
    static List<PhoenixControlCenter.ShareItem> Items(PhoenixControlCenter.PhoenixControlCenterMod m)=>
        ((PhoenixControlCenter.GraphicsPanel)m.GetType().GetField("graphics",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(m)).ShareItems().ToList();
    // order: 0 = this mod registered first, 1 = GI registered first, 2 = as 1 but with this mod's callback moved behind GI's (what would happen without Awake).
    static List<string> Pair(string dir,int order,HashSet<string> cc,HashSet<string> gi,out bool restored,out float worst)
    {
        var o=new List<string>();restored=true;worst=0;
        for(int n=0;n<Cases;n++)
        {
            Time.frameCount=1;Time.Now=1; // each configuration is a new game; its clock never runs backwards
            HostTests.NewGame(Path.Combine(dir,order+"-"+n));Scene.New(n%4==1?"edges":"game");
            var m=HostTests.Create();var g=new Gi(Path.Combine(dir,"g"+order+"-"+n));
            if(order==0){m.Register();g.Register();}else{g.Register();m.Register();}
            if(order==2)
            {
                var hook=(Action<ScriptableRenderContext,Camera>)Delegate.CreateDelegate(typeof(Action<ScriptableRenderContext,Camera>),m,m.GetType().GetMethod("BeginGraphics",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic));
                RenderPipelineManager.beginCameraRendering-=hook;RenderPipelineManager.beginCameraRendering+=hook;
            }
            HostTests.Press(m,KeyCode.KeypadDivide);HostTests.Press(m,KeyCode.KeypadDivide);
            var mine=Items(m);var theirs=Theirs(g);var set=Settings(n,mine.Select(i=>(i.Key,i.Min,i.Max)).Concat(theirs.Select(i=>(i.Key,i.Min,i.Max))));
            var native=Scene.State();
            if(order<2){foreach(var i in mine)i.Set(set[i.Key]);foreach(var c in HostTests.Frame(m).Where(x=>native[x.Key]!=x.Value))cc.Add(c.Key);foreach(var i in mine)i.Set(null);}
            foreach(var i in mine)i.Set(set[i.Key]);foreach(var i in theirs)i.Set(set[i.Key]);
            Clock(n);var all=new StringBuilder();float ev=0;
            for(int f=0;f<Frames;f++)
            {
                Time.frameCount++;Time.Now+=1/60.0;Feed.Deliver();HostTests.Call(m,"LateUpdate");g.Panel.Check();g.Panel.Glare(Scene.Cam,default,null,1/60f,Time.Now);
                RenderPipelineManager.Render(Scene.Cam,null,()=>{all.Append(Dump(Scene.State()));if(f==60)ev=Target(-8.5f);});restored&=Scene.Same(native,Scene.State());
            }
            o.Add(Line(n,all,set,ev));
            if(order<2){foreach(var i in mine)i.Set(null);foreach(var c in HostTests.Frame(m).Where(x=>native[x.Key]!=x.Value))gi.Add(c.Key);}
            HostTests.Remove(m);g.Remove();
        }
        return o;
    }
    static float Ev(string line)=>float.Parse(line.Substring(line.IndexOf("target=",StringComparison.Ordinal)+7),CultureInfo.InvariantCulture);
    internal static void Run(string dir,string baseline)
    {
        var want=File.ReadAllLines(baseline);var cc=new HashSet<string>();var gi=new HashSet<string>();
        Console.WriteLine("--- this mod and Phoenix Global Illumination in the same game");
        foreach(int order in new[]{0,1})
        {
            var got=Pair(dir,order,cc,gi,out bool restored,out _);int same=want.Zip(got).Count(p=>p.First==p.Second);
            HostTests.Check(got.Count==want.Length && same==want.Length,(order==0?"this mod":"GI")+" registered first: every HDRP value in every frame equals the combined 0.3.17",$"{same} of {want.Length} configurations, {Frames} frames each");
            if(same!=want.Length)Console.WriteLine("  "+want.Zip(got).First(p=>p.First!=p.Second));
            HostTests.Check(restored,"and every frame gives the native values back");
        }
        var late=Pair(dir,2,cc,gi,out _,out _);float off=want.Zip(late).Max(p=>Math.Abs(Ev(p.First)-Ev(p.Second)));
        HostTests.Check(off>1,"control: with the callback behind GI's the exposure in the dark would be wrong, so the test sees the order",FormattableString.Invariant($"{want.Zip(late).Count(p=>p.First!=p.Second)} configurations differ, up to {off:0.00} EV"));
        HostTests.Check(!cc.Overlaps(gi) && cc.Count>20 && gi.Count>10,"no HDRP value is written by both",$"\n     this mod: {string.Join(" ",cc.OrderBy(x=>x))}\n     GI: {string.Join(" ",gi.OrderBy(x=>x))}");
        // Restore Game Defaults of one mod with the other active.
        HostTests.NewGame(Path.Combine(dir,"reset"));var m=HostTests.Create();var g=new Gi(Path.Combine(dir,"reset-gi"));g.Register();m.Register();HostTests.Press(m,KeyCode.KeypadDivide);
        foreach(var i in Items(m))i.Set(i.Max);foreach(var i in g.Panel.ShareItems())i.Set(i.Max);var theirs=g.Panel.ShareItems().Select(i=>i.Get()).ToArray();for(int i=0;i<5;i++)HostTests.Frame(m);
        PhoenixControlCenter.Surface.Last.Defaults();var after=HostTests.Frame(m);
        HostTests.Check(theirs.SequenceEqual(g.Panel.ShareItems().Select(i=>i.Get())) && Items(m).All(i=>i.Get()==null) && after["Exposure.mode"]=="AutomaticHistogram" && after["Exposure.compensation"]=="0","Restore Game Defaults here leaves every GI, Eye Adaptation and Natural Vision setting");
        foreach(var i in Items(m))i.Set(i.Max);var kept=Items(m).Select(i=>i.Get()).ToArray();g.Panel.Reset();after=HostTests.Frame(m);
        HostTests.Check(kept.SequenceEqual(Items(m).Select(i=>i.Get())) && after["Exposure.compensation"]=="5" && after["Exposure.mode"]=="Automatic","Restore Game Defaults there leaves every setting of this mod");
        HostTests.Remove(m);g.Remove();
        string a=Path.Combine(dir,"reset","PhoenixControlCenter"),b=Path.Combine(dir,"reset-gi");HostTests.Check(Directory.Exists(a) && Directory.Exists(b),"separate settings folders",string.Join(", ",Directory.GetFiles(a).Concat(Directory.GetFiles(b)).Select(Path.GetFileName)));
    }
#endif
}
