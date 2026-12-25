using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using PhoenixControlCenter;

// The Public Edition, checked in the built DLL itself: what must not be in it, and what it may touch.
static partial class ShareTests
{
    static void Public(Assembly a,MetadataReader md)
    {
        System.Console.WriteLine("--- 8. the Public Edition: the DLL itself");
        var texts=new List<string>();
        for(var h=MetadataTokens.UserStringHandle(1);!h.IsNil;h=md.GetNextHandle(h)){string s=md.GetUserString(h);if(s!="")texts.Add(s);}
        var names=md.TypeDefinitions.Select(h=>md.GetString(md.GetTypeDefinition(h).Name)).Concat(md.MethodDefinitions.Select(h=>md.GetString(md.GetMethodDefinition(h).Name)))
            .Concat(md.FieldDefinitions.Select(h=>md.GetString(md.GetFieldDefinition(h).Name))).Concat(md.PropertyDefinitions.Select(h=>md.GetString(md.GetPropertyDefinition(h).Name)))
            .Concat(md.TypeReferences.Select(h=>md.GetString(md.GetTypeReference(h).Name))).Concat(md.MemberReferences.Select(h=>md.GetString(md.GetMemberReference(h).Name))).Distinct().ToList();
        string Found(IEnumerable<string> where,string what)=>string.Join(" | ",where.Where(s=>Regex.IsMatch(s,what,RegexOptions.IgnoreCase)).Take(5));
        const string Parts="diagnos|LiveTuning|LiveSession|Agent|StayStill|Screenshot|ScreenCapture|Benchmark|CaptureStatus|Inspect|Referral|Claude|Codex|OpenAI|Anthropic";
        Check(Found(names,Parts)=="","no type, method, field or outside name of Diagnostics, Live Tuning, pictures or measurements",Found(names,Parts));
        const string Words=@"diagnos|\blive\b|tuning|stay still|command\.txt|answer|screenshot|\.png|\.jpg|claude|codex|anthropic|openai|referral|guest pass|gift|benchmark|https?:|www\.|[A-Z]:\\|/Users/|\\Users|AI-Projects|appdata|desktop|telemetry|token=|api.?key|password|@";
        Check(Found(texts,Words)=="",$"none of its {texts.Count} texts names diagnostics, an agent, a command file, a picture, an address, a local folder or a secret",Found(texts,Words));
        var files=texts.Where(t=>Regex.IsMatch(t,@"\.(cfg|txt|json|xml|csv|log|bundle|tmp|dll|exe|bat|ps1|cs)$",RegexOptions.IgnoreCase)).Select(t=>t.Trim()).Distinct().OrderBy(t=>t,StringComparer.Ordinal).ToArray();
        Check(files.SequenceEqual(new[]{".tmp","graphics-v1.cfg","lights-v1.cfg","menu-v1.cfg","mod-v1.cfg","share-undo.cfg"}),"files that it can name: its five settings files",string.Join(" ",files));
        string Whole(TypeReference r)=>md.GetString(r.Namespace)+"."+md.GetString(r.Name);
        string Calls(Type t)=>string.Join(" ",md.MemberReferences.Select(h=>md.GetMemberReference(h)).Where(m=>m.Parent.Kind==HandleKind.TypeReference && Whole(md.GetTypeReference((TypeReferenceHandle)m.Parent))==t.FullName).Select(m=>md.GetString(m.Name)).Distinct().OrderBy(n=>n,StringComparer.Ordinal));
        const string Outside=@"^System\.(Net|Threading\.(Tasks|Thread|Timer)|Web|Xml|Runtime\.(Loader|Remoting)|Diagnostics\.Process|Security\.(Principal|AccessControl))\b|^Microsoft\.|^UnityEngine\.(Networking|Windows|Cloud|Analytics)|FileSystemWatcher|^System\.(Timers|AppDomain|Activator)|Steam";
        var types=md.TypeReferences.Select(h=>Whole(md.GetTypeReference(h))).Distinct().ToArray();
        Check(Found(types,Outside)=="","it uses no network, thread, timer, process, registry, Steam or file watcher",Found(types,Outside));
        Check(md.MethodDefinitions.All(h=>(md.GetMethodDefinition(h).Attributes&MethodAttributes.PinvokeImpl)==0),"no native import");
        string folder=Calls(typeof(Directory)),machine=Calls(typeof(Environment)),application=Calls(typeof(UnityEngine.Application));
        Check(folder=="CreateDirectory" && machine=="get_CurrentManagedThreadId" && !Regex.IsMatch(application,"OpenURL|Quit"),"it lists no folder and asks nothing about the computer or the account",$"Directory: {folder}; Environment: {machine}; File: {Calls(typeof(File))}; Application: {application}");
        var steps=a.GetTypes().Where(t=>t.IsSubclassOf(typeof(UnityEngine.MonoBehaviour))).SelectMany(t=>t.GetMethods(BindingFlags.DeclaredOnly|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)).Select(m=>m.Name).Where(n=>Regex.IsMatch(n,"^(Update|LateUpdate|FixedUpdate|OnGUI)$")).ToArray();
        Check(steps.SequenceEqual(new[]{"LateUpdate"}) && Found(names,"StartCoroutine|InvokeRepeating|CreateDelegate")=="","one frame step",string.Join(", ",steps));
        var keys=Regex.Matches(File.ReadAllText(Path.Combine(Meta("Root"),"src/Mod.cs")),@"KeyCode\.(\w+)").Select(m=>m.Groups[1].Value).Distinct().OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        Check(keys.SequenceEqual(new[]{"Escape","KeypadDivide"}) && !Directory.GetFiles(Path.Combine(Meta("Root"),"src"),"*.cs",SearchOption.AllDirectories).Any(f=>!f.EndsWith("Mod.cs") && File.ReadAllText(f).Contains("KeyCode.")),"the only keys that it reads: NUM / and Escape",string.Join(" ",keys));
        // What the game sends to Steam when the owner submits the mod.
        var mc=(ModConfiguration)new System.Xml.Serialization.XmlSerializer(typeof(ModConfiguration)).Deserialize(new StringReader(File.ReadAllText(Path.Combine(Meta("Root"),"src/mod.config"))));
        string[] Tags(string p)=>Regex.Matches(mc.Description,p).Select(m=>m.Groups[1].Value).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        Check(System.Text.Encoding.UTF8.GetByteCount(mc.Description)<8000 && Tags(@"\[(h1|b|h2|list|olist)\]").SequenceEqual(Tags(@"\[/(h1|b|h2|list|olist)\]")) && Regex.Matches(mc.Description,@"\[h2\]").Count==11 && mc.Description.Contains("[b]Project author:[/b] Ridas\n") && !mc.Description.Contains("InferSSD")
            && Found(new[]{mc.Description.Replace("[url=https://steamcommunity.com/sharedfiles/filedetails/?id=3862933689]","").Replace("are not guaranteed","")},@"https?:|referral|guest pass|gift|claude|codex|\bfps\b|dlss|guarantee|\?\?|\uFFFD")=="","Workshop text: eleven sections, author, below Steam's limit, tags closed, no address but the GI mod, no advertising or promise",System.Text.Encoding.UTF8.GetByteCount(mc.Description)+" bytes");
        Check(mc.Tags.Split(',').All(t=>t.Length>=5 && Regex.IsMatch(t,"^[A-Za-z0-9 _]+$")) && mc.Visability=="Public" && mc.ChangeNode.Contains(Release.Version) && mc.Description.Contains("[b]Version:[/b] "+Release.Version+" ") && mc.Description.Contains(Release.Edition),"tags that the game keeps, a change note, and an update keeps the item public",mc.Tags);
    }
}
