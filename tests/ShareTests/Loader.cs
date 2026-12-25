using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using PhoenixControlCenter;

// The native loader's view of the mod, the menu pages, and what the built plugin refers to.
static partial class ShareTests
{
    const string ModId="InferSSD.PhoenixControlCenter";
    // Category: rows with their ranges, as in 0.3.17. A switch has no range. The five shadow rows were a ninth tab there.
    static readonly string[] Menu={
        "Reflections: Ground reflections, Floor intensity 0..100, Screen space reflections, Floor roughness filter, Capture specular 0..100",
        "Spot Lights: Spotlight specular, Spot specular level 0..100, Spotlight highlight softness 0..100",
        "Point Lights: Point specular 0..100, Point softness 0..100",
        "Surface Lighting: Direct specular",
        "Diagnostics: Player light pass, Point / spot specular, Point / spot softness, Floor probes, Floor capture, SSR",
        "Colors: Saturation -100..100, Contrast -100..100, Temperature -100..100, Tint -100..100, Hue shift -180..180",
        "Lighting: Exposure comp. -50..50, Indirect diffuse 0..200, AO intensity 0..400, AO radius 25..500, Sun intensity 0..100, Sun color R 0..255, Sun color G 0..255, Sun color B 0..255, Sun shadows 0..100, Sun softness 25..200, Contact shadows, Contact intensity 0..100, Contact distance 1..200",
        "Atmosphere: Fog density 0..200, Volumetric fog, Fog color R 0..255, Fog color G 0..255, Fog color B 0..255, Sky fog tint R 0..255, Sky fog tint G 0..255, Sky fog tint B 0..255",
        "Post Processing: Bloom, Bloom intensity 0..100, Bloom threshold 0..200, Film grain, Grain intensity 0..100, Grain response 0..100, Chromatic aberration, Aberration 0..100, Depth of field, Focus distance 1..1000, Tonemapping 0..2"};
    // plugin: the built DLL, or null to check the test build only.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Loader(string dir,string plugin)
    {
        System.Console.WriteLine("--- 7. native loader, menu and independence");
        string src=Path.Combine(Meta("Root"),"src");
        using(var r=File.OpenText(Path.Combine(src,"mod.config")))
        {
            var c=(ModConfiguration)new XmlSerializer(typeof(ModConfiguration)).Deserialize(r); // the game's own class
            Check(c.Id==ModId && c.Name=="Phoenix Control Center" && c.Version==1 && c.IsLocalMod && !c.IsServerOnlyMod && c.Visability=="Private" && c.Description.Contains(Release.Version),"mod.config read by the game's own class",$"{c.Id} {c.Version} {c.Name}");
        }
        var messages=new[]{"Awake","OnEnable","Start","LateUpdate","OnDisable","OnDestroy","OnApplicationFocus"};
        var hidden=typeof(FortressCraftMod).GetMethods(BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly).Select(m=>m.Name).Intersect(messages).ToArray();
        Check(hidden.Length==0 && typeof(FortressCraftMod).BaseType==typeof(UnityEngine.MonoBehaviour),"the game's base class has no Unity message that this mod would hide",string.Join(", ",hidden));
        var w=new World(Path.Combine(dir,"m"));var pages=w.Pages();
        var got=pages.Select(p=>p.Title+": "+string.Join(", ",p.Parameters.Select(r=>r.Name+(r.IsSwitch?"":$" {r.Min}..{r.Max}")))).ToArray();
        Check(got.SequenceEqual(Menu),"menu: the eight categories and Diagnostics, every row and range",got.SequenceEqual(Menu)?pages.Sum(p=>p.Parameters.Count)+" rows":"\n"+string.Join("\n",got));
        var rows=pages.Where(p=>p.Title!="Diagnostics").SelectMany(p=>p.Parameters).ToArray();
        Check(rows.Length==48 && rows.Where(r=>!r.IsSwitch || w.Graphics.Pages(Array.Empty<ISection>()).Any(p=>p.Parameters.Contains(r))).All(r=>r.ResetOne!=null && r.Native!=null && r.NativeLabel!=null),"every slider and every graphics switch has its own reset and default marker");
        Check(pages.Single(p=>p.Title=="Diagnostics").Parameters.All(p=>!p.Read().Enabled),"Diagnostics is read-only");
        var files=Directory.GetFiles(src,"*.*",SearchOption.AllDirectories);
        Check(files.All(f=>!Regex.IsMatch(File.ReadAllText(f),@"Astra|Cave0|Phoenix-Ultra-GI|PhoenixUltraGI|PhoenixReflections|Phoenix-Global-Illumination|AI-Projects")),"no source names the old project or a path of another one",files.Length+" files");
        Check(files.Where(f=>f.EndsWith(".cs")).All(f=>!Regex.IsMatch(Regex.Replace(File.ReadAllText(f),"//.*",""),@"EyeAdaptation|NaturalVision|NativeObserver|ComputeShader|AssetBundle|ColorCurves|ShadowsMidtones|LiveSession|\bGI\b")),"no code of GI, Eye Adaptation, Natural Vision or Live Tuning");
        if(plugin==null)return;
        var a=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(plugin));
        var entry=a.GetTypes().Where(t=>t.IsSubclassOf(typeof(FortressCraftMod))).ToArray();
        Check(entry.Length==1 && !entry[0].IsAbstract && entry[0].GetMethod("Register").DeclaringType==entry[0] && a.GetName().Name==ModId && a.GetName().Version.ToString(3)==Release.Version,"built plugin: one FortressCraftMod with Register()",$"{entry[0]} {a.GetName().Version}");
        Check(a.GetManifestResourceNames().Length==0,"no embedded resources");
        var allowed=new[]{"Assembly-CSharp","netstandard","UnityEngine.CoreModule","UnityEngine.UIElementsModule","UnityEngine.TextRenderingModule","UnityEngine.IMGUIModule","Unity.RenderPipelines.Core.Runtime","Unity.RenderPipelines.HighDefinition.Runtime","Unity.RenderPipelines.HighDefinition.Config.Runtime"};
        var refs=a.GetReferencedAssemblies().Select(n=>n.Name).ToArray();Check(refs.All(allowed.Contains),"it references only the game's own assemblies",string.Join(", ",refs));
        using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(plugin));var md=pe.GetMetadataReader();
        var named=md.TypeReferences.Select(h=>md.GetString(md.GetTypeReference(h).Name)).ToHashSet();
        var used=new[]{"Bloom","ChromaticAberration","ColorAdjustments","ContactShadows","DepthOfField","Exposure","FilmGrain","Fog","IndirectLightingController","ScreenSpaceAmbientOcclusion","ScreenSpaceReflection","Tonemapping","WhiteBalance"};
        var volumes=typeof(UnityEngine.Rendering.HighDefinition.Exposure).Assembly.GetTypes().Where(t=>t.IsSubclassOf(typeof(UnityEngine.Rendering.VolumeComponent))).Select(t=>t.Name).Distinct().Where(named.Contains).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        Check(volumes.SequenceEqual(used),"of all HDRP volume components it uses only these (not ColorCurves or ShadowsMidtonesHighlights, which GI uses)",string.Join(", ",volumes));
        string Owner(MemberReference m)=>m.Parent.Kind==HandleKind.TypeReference?md.GetString(md.GetTypeReference((TypeReferenceHandle)m.Parent).Name):"";
        var exposure=md.MemberReferences.Select(h=>md.GetMemberReference(h)).Where(m=>Owner(m)=="Exposure").Select(m=>md.GetString(m.Name)).Distinct().ToArray();
        Check(exposure.SequenceEqual(new[]{"compensation"}),"of Exposure it touches only the compensation",string.Join(", ",exposure));
    }
}
