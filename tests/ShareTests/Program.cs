using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using PhoenixControlCenter;

// Share Settings with the real light, reflection and graphics backends.
// ShareTests [<file for Layout.ps1> [<built plugin DLL>]]     ShareTests code <settings folder>: the code for stored settings
static partial class ShareTests
{
    static int pass,fail;
    static void Check(bool ok,string name,string detail=""){if(ok)pass++;else fail++;System.Console.WriteLine((ok?"PASS ":"FAIL ")+name+(detail==""?"":"  "+detail));}
    static string Meta(string key)=>typeof(ShareTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a=>a.Key==key).Value;
    static int Main(string[] args)
    {
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;string managed=Meta("Managed");
        AssemblyLoadContext.Default.Resolving+=(c,n)=>{string f=Path.Combine(managed,n.Name+".dll");return File.Exists(f)?c.LoadFromAssemblyPath(f):null;};
        string dir=Directory.CreateTempSubdirectory("share").FullName;
        try{if(args.Length==2 && args[0]=="code"){Code(dir,args[1]);return 0;}Run(dir);Loader(dir,args.Length>1?args[1]:null);if(args.Length>0)Texts(dir,args[0]);}finally{Directory.Delete(dir,true);}
        System.Console.WriteLine($"TOTAL pass={pass} fail={fail}");return fail==0?0:1;
    }
    sealed class Sink:UnityEngine.ILogHandler
    {
        internal static readonly List<string> Lines=new();
        public void LogFormat(UnityEngine.LogType t,UnityEngine.Object o,string f,params object[] a)=>Lines.Add(string.Format(f,a));
        public void LogException(Exception e,UnityEngine.Object o)=>Lines.Add(e.ToString());
    }
    sealed class World
    {
        internal readonly List<ShareItem> Items=new();internal readonly Preferences Prefs;internal readonly GraphicsPanel Graphics;internal readonly Reflections Section;
        internal string Clipboard;internal bool SaveFails;internal readonly SettingsShare Share;internal readonly string Dir;
        internal World(string dir)
        {
            Dir=dir;Directory.CreateDirectory(dir);
            Prefs=new Preferences(Path.Combine(dir,"lights-v1.cfg"),_=>{});Graphics=new GraphicsPanel(dir);Section=new Reflections(new PhoenixControlCenter.Controls(),Prefs);
            Items.AddRange(Section.ShareItems());Items.AddRange(Graphics.ShareItems());
            Share=new SettingsShare(Items,dir,()=>Clipboard,t=>Clipboard=t,()=>{Prefs.Flush();return Graphics.SaveNow() & !Prefs.Dirty & !SaveFails;},Sink.Lines.Add);
        }
        internal int?[] All()=>Items.Select(i=>i.Get()).ToArray();
        internal void Load(int?[] v){for(int i=0;i<v.Length;i++)if(Items[i].Get()!=v[i])Items[i].Set(v[i]);}
        internal Parameter Row(string n)=>Share.Parameters.First(p=>p.Name==n);
        internal string Press(string n){Row(n).Set(1);return Share.Message;}
        internal string Import(string code){Clipboard=code;Press("Paste settings code");return Press("Validate code");}
        internal Dictionary<string,string> Files()=>Directory.GetFiles(Dir,"*.cfg").Where(f=>!f.EndsWith("share-undo.cfg")).ToDictionary(Path.GetFileName,File.ReadAllText);
        internal void Store(){Prefs.Dirty=true;Prefs.Flush();Graphics.Save();}
        internal ISection[] Pages()=>Graphics.Pages(Section.Pages());
    }
    static int?[] Random(World w,int seed){var r=new System.Random(seed);return w.Items.Select(i=>i.Optional && r.Next(3)==0?(int?)null:r.Next(i.Min,i.Max+1)).ToArray();}
    static bool Same(IEnumerable<int?> a,IEnumerable<int?> b)=>a.SequenceEqual(b);
    const string Export="All graphics settings";
    static List<byte> Bytes(string code)
    {
        const string L="ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";var d=new List<byte>();int bits=0,n=0;
        foreach(char c in code.Substring(code.LastIndexOf('-')+1)){bits=bits<<5|L.IndexOf(c);n+=5;if(n>=8){n-=8;d.Add((byte)(bits>>n));bits&=(1<<n)-1;}}
        d.RemoveRange(d.Count-ShareCode.Sum,ShareCode.Sum);return d;
    }
    // A code whose checksum is right although its content was altered: a hostile or foreign code, not a damaged one.
    static string Forge(string code,Action<List<byte>> change,int schema=1){var d=Bytes(code);change(d);return ShareCode.Write(schema,d);}

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Code(string dir,string folder)
    {
        UnityEngine.Debug.unityLogger.logHandler=new Sink();foreach(string f in new[]{"lights-v1.cfg","graphics-v1.cfg"})File.Copy(Path.Combine(folder,f),Path.Combine(dir,f));
        var w=new World(dir);var want=w.All();w.Press(Export);string code=w.Clipboard;var other=new World(Path.Combine(dir,"x"));other.Import(code);other.Press("Preview Changes");
        foreach(var p in other.Share.Parameters.Where(p=>p.Wide && p.Read().Supported))System.Console.WriteLine($"{p.Name}: {p.Read().Applied}");
        other.Press("Apply Settings");System.Console.WriteLine($"round trip {(Same(want,other.All()) && !other.Share.Warning && !w.Prefs.Failed?"OK":"FAILED")}\n{code}");
    }

    // Every text of the menu with the space it gets in Surface.cs: width|size|bold|lines|text (measured by Layout.ps1).
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Texts(string dir,string file)
    {
        var w=new World(Path.Combine(dir,"t"));var o=new List<string>();void Add(int width,int size,bool bold,int lines,string t){string l=$"{width}|{size}|{(bold?1:0)}|{lines}|{t}";if(t!="" && !o.Contains(l))o.Add(l);}
        void Page(){foreach(var p in w.Share.Parameters){var r=p.Read();if(!r.Supported)continue;Add(p.Heading?Layout.Heading:p.Button!=null?Layout.ButtonName:p.Wide?Layout.WideName:Layout.Name,p.Heading || p.Wide?Layout.Chip:Layout.Main,!p.Heading && !p.Wide,1,p.Name);Add(p.Wide?Layout.WideApplied:p.ReadOnly?Layout.Info:Layout.ButtonApplied,Layout.Small,false,1,r.Applied);if(p.Button!=null)Add(Layout.Button,Layout.Chip,true,1,p.Button);}}
        Page();
        foreach(bool top in new[]{false,true}){var v=w.Items.Select(i=>(int?)(top?i.Max:i.Min)).ToArray();w.Load(w.Items.Select(i=>(int?)(top?i.Min:i.Max)).ToArray());w.Import(ShareCode.Encode(w.Items,v,"100.100.100"));w.Press("Preview Changes");Page();w.Press("Apply Settings");Page();}
        w.Load(w.Items.Select(i=>i.Optional?null:(int?)i.Min).ToArray());w.Import(ShareCode.Encode(w.Items,w.Items.Select(i=>(int?)i.Min).ToArray()));w.Press("Preview Changes");Page();
        foreach(string l in Sink.Lines.Where(l=>l.StartsWith("share ") && !l.StartsWith("share restore") && !l.StartsWith("share undo") && !l.Contains("Exception")))Add(Layout.Body,Layout.Small,false,2,l.StartsWith("share refused: ")?"!   "+l.Substring(15):l.Substring(6));
        const string gpu="Recent GPU 100.00 ms";
        foreach(string l in new[]{Surface.WalkStatus,Surface.NothingHere,Surface.ModOff+gpu,"Arrow resets one slider     /     "+gpu,"Arrow resets one slider",Reflections.NoFloorHelp,Reflections.HeldHelp,Reflections.GroundOffHelp,Reflections.ZeroHelp,Reflections.UnlitHelp,Reflections.BrokenHelp,"Light settings file error","Graphics settings file error"})Add(Layout.Body,Layout.Small,false,2,l);
        Add(Layout.Brand,Layout.Title,true,1,"PHOENIX");Add(Layout.Product,Layout.Title,true,1,"CONTROL CENTER");Add(Layout.Version,Layout.Small,false,1,Surface.VersionText);Add(Layout.ModName,Layout.Small,false,1,"Mod Enabled");Add(Layout.ModChip,Layout.Chip,true,1,"OFF");
        Add(Layout.Share,Layout.Chip,true,1,"Share Settings");Add(Layout.Defaults,Layout.Chip,true,1,"Restore Game Defaults");Add(Layout.Key,Layout.Small,false,1,Surface.KeysMenu);Add(Layout.Key,Layout.Small,false,1,Surface.KeysWalk);
        foreach(string state in new[]{"No active floor probe","Floor probes","Camera off","Reading…","No active spots","All views · 1000","Planar · 100","No target","Override",Reflections.NoFloor,Reflections.Held,Reflections.GroundOff,Reflections.Zero,Reflections.SsrOff,Reflections.FilterOn,Reflections.NoFilter})Add(Layout.CycleApplied,Layout.Small,false,1,state);
        foreach(var page in w.Pages())
        {
            Add(Layout.Tab,Layout.Chip,true,1,page.Title);
            foreach(var p in page.Parameters)
            {
                Add(Layout.Name,Layout.Main,true,1,p.Name);
                if(p.Cycle)for(int v=p.Min;v<=p.Max;v++)Add(Layout.Cycle,Layout.Chip,true,1,p.Format(v)+" >");
                else if(!p.IsSwitch)foreach(int v in new[]{p.Min,p.Min+1,p.Max-1,p.Max})Add(Layout.Value,Layout.Main,true,1,p.Display(v));
                if(p.ResetOne!=null)Add(Layout.Body,Layout.Small,false,2,p.Name+"    /    Game: "+(p.NativeLabel?.Invoke()??p.Display(p.Native()))+"    /    Reset one");
                if(p.ResetOne!=null && page.Title=="Reflections")foreach(string n in new[]{Reflections.NoFloor,Reflections.Held,Reflections.GroundOff,Reflections.Zero,Reflections.Unlit,Reflections.Broken})Add(Layout.Body,Layout.Small,false,2,p.Name+"    /    "+n+"    /    Game: "+p.NativeLabel()+"    /    Reset one");
            }
        }
        File.WriteAllLines(file,o);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run(string dir)
    {
        UnityEngine.Debug.unityLogger.logHandler=new Sink();
        System.Console.WriteLine("--- 1. the shared list");
        var w=new World(Path.Combine(dir,"a"));var items=w.Items;
        foreach(var i in items)System.Console.WriteLine($"     {i.Key}|{i.Min}|{i.Max}|{i.Optional}");
        Check(items.Select(i=>i.Key).Distinct().Count()==items.Count && items.Count==48 && items.All(i=>i.Min>short.MinValue && i.Max<=short.MaxValue && i.Min<i.Max),"unique keys, values fit the code",items.Count+" settings");
        Check(!items.Any(i=>Regex.IsMatch(i.Key,"^GI/|^Eye Adaptation|vision|live|view|diagnos|debug|path|folder|name|user",RegexOptions.IgnoreCase)),"no GI, Eye Adaptation, Natural Vision, diagnostics, paths or names in the list");
        Check(w.Graphics.Pages(Array.Empty<ISection>()).SelectMany(t=>t.Parameters).Select(p=>p.Name).OrderBy(x=>x).SequenceEqual(w.Graphics.ShareItems().Select(i=>i.Label).OrderBy(x=>x)) && w.Section.Parameters.Count==w.Section.ShareItems().Count(),"every row of the eight categories is in it");
        string print=$"{ShareCode.Fingerprint(items):X8}";
        Check(print==File.ReadAllText(Path.Combine(Meta("Root"),"tests/ShareTests/schema-1.txt")).Trim(),"the list is the one recorded for schema 1 (a changed list needs a new schema number)",print);

        foreach(string l in File.ReadAllLines(Path.Combine(Meta("Root"),"tests/ShareTests/released-codes.txt")).Where(l=>!l.StartsWith("#")))
        {
            var x=l.Split(' ',3);var r=new World(Path.Combine(dir,"r"+x[1].GetHashCode()));r.Load(Random(r,9));r.Import(x[1]);r.Press("Apply Settings");r.Store();var f=r.Files();
            string got=string.Join(";",new[]{f["lights-v1.cfg"].Trim()}.Concat(f["graphics-v1.cfg"].Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(t=>t.Trim()).OrderBy(t=>t,StringComparer.Ordinal)));
            Check(!r.Share.Warning && got==x[2],"a code of the released "+x[0]+" gives the same settings",got==x[2]?"":got);
        }

        System.Console.WriteLine("--- 2. round trip");
        bool ok=true;int longest=0;
        for(int n=0;n<200;n++)
        {
            var want=Random(w,n);w.Load(want);w.Press(Export);string code=w.Clipboard;longest=Math.Max(longest,code.Length);
            w.Load(Random(w,n+1000));w.Import(code);var got=w.Press("Apply Settings");if(!Same(want,w.All()) || w.Share.Warning){ok=false;System.Console.WriteLine(got);break;}
        }
        Check(ok,"200 random configurations: export, import, equal in every setting",longest+" characters at most");
        w.Load(Random(w,1));var before=w.All();w.Store();Check(Same(new World(w.Dir).All(),before),"imported values are the saved ones after a restart");
        w.Press(Export);string good=w.Clipboard;
        Check(Regex.IsMatch(good,"^PCC1-[A-Z2-7]+$"),"own identifier PCC1, only letters, digits and one dash",good);
        w.Load(Random(w,3));w.Import("  `"+string.Join("\r\n",Enumerable.Range(0,good.Length/40+1).Select(i=>good.Substring(i*40,Math.Min(40,good.Length-i*40))))+"` \n");Check(!w.Share.Warning,"line breaks, spaces and code marks from a chat are accepted");
        w.Import(good.ToLowerInvariant());Check(!w.Share.Warning,"lower case is accepted");

        System.Console.WriteLine("--- 3. versions and other products");
        var target=Random(w,5);
        foreach(string v in new[]{"0.1.1","0.4.0","1.12.255"}){string m=w.Import(ShareCode.Encode(items,target,v));string row=w.Row("Mod version").Read().Applied;Check(!w.Share.Warning && m.Contains(v) && row.Contains("this "+Release.Version) && row.Contains("code "+v),"other mod version, same verified schema: accepted and shown "+v,m);}
        void Refused(string what,string code,string expect)
        {
            var was=w.All();var files=w.Files();string m=w.Import(code);bool apply=w.Row("Apply Settings").Read().Enabled,preview=w.Row("Preview Changes").Read().Enabled;w.Press("Apply Settings");
            Check(w.Share.Warning && !apply && !preview && m.Contains(expect) && Same(was,w.All()) && files.SequenceEqual(w.Files()),"refused: "+what,m);
        }
        w.Store();
        Refused("newer schema",Forge(good,d=>d[0]=2,2),"schema 2");Refused("schema 0",Forge(good,d=>d[0]=0,0),"schema 0");
        Refused("same schema number but another list",Forge(good,d=>d[6]^=1),"different list");
        Refused("a schema number in the prefix that is not the one inside","PCC2-"+good.Substring(5),"type");
        Refused("a code of the combined mod","PUG1-ALL-"+good.Substring(5),"not a Phoenix Control Center");
        Refused("a code of Phoenix Global Illumination","PGI1-ALL-"+good.Substring(5),"not a Phoenix Control Center");
        Refused("a GI code under this mod's prefix","PCC1-ALL-"+good.Substring(5),"character");

        System.Console.WriteLine("--- 4. damaged, malformed and out of range");
        foreach(var (n,c,e) in new[]{("empty",""," no text"),("blank"," \r\n\t","no text"),("ordinary text","hello world","not a Phoenix"),("only the prefix","PCC1-","incomplete"),("cut in the middle",good.Substring(0,good.Length/2),"damaged"),("one character missing",good.Remove(60,1),"damaged"),("one character too many",good+"A","damaged"),("one character changed",good.Substring(0,60)+(good[60]=='A'?'B':'A')+good.Substring(61),"damaged"),("a character that cannot occur",good.Substring(0,60)+"!"+good.Substring(61),"character"),("very long text",new string('A',100000),"Too long"),("two codes",good+good,"damaged")})Refused(n,c,e);
        int caught=0,all=0;var chars=good.ToCharArray();
        for(int i=5;i<good.Length;i++)foreach(char x in "A7"){if(good[i]==x)continue;chars[i]=x;all++;if(ShareCode.Decode(new string(chars),items,out _)==null)caught++;chars[i]=good[i];}
        Check(caught==all && all>200,"every single wrong character is found",$"{caught} of {all}");
        var rnd=new System.Random(9);bool thrown=false;for(int i=0;i<20000;i++){string x=(i%2==0?"PCC1-":"")+new string(Enumerable.Range(0,rnd.Next(0,400)).Select(_=>i%3==0?(char)rnd.Next(1,65535):"ABCDEFGHIJKLMNOPQRSTUVWXYZ234567-"[rnd.Next(33)]).ToArray());try{if(ShareCode.Decode(x,items,out string why)!=null || why==null)thrown=true;}catch{thrown=true;}}
        Check(!thrown,"20000 random texts: always a reason, never an exception");
        int bad=0,tried=0;
        for(int i=0;i<items.Count;i++)foreach(int v in new[]{items[i].Min-1,items[i].Max+1,short.MaxValue,short.MinValue+1,int.MinValue})
        {
            if(v==int.MinValue && items[i].Optional)continue;int at=ShareCode.Header+2*i;short s=v==int.MinValue?short.MinValue:(short)v;tried++;
            string c=Forge(good,d=>{d[at]=(byte)(s>>8);d[at+1]=(byte)s;});if(ShareCode.Decode(c,items,out string why)==null && why.Contains(items[i].Label))bad++;
        }
        Check(bad==tried,"every setting refuses values outside its range, or a missing value where none is allowed",$"{bad} of {tried}");
        Refused("a value out of range",Forge(good,d=>{d[ShareCode.Header+2]=0;d[ShareCode.Header+3]=101;}),"Floor intensity = 101");
        Refused("a wrong number of settings",Forge(good,d=>d[8]--),"wrong length");Refused("an extra setting",Forge(good,d=>{d.Add(0);d.Add(1);}),"wrong length");

        System.Console.WriteLine("--- 5. preview, atomic import, undo");
        w.Load(Random(w,20));w.Store();var start=w.All();var disk=w.Files();target=Random(w,21);string next=ShareCode.Encode(items,target);int differ=start.Zip(target).Count(p=>p.First!=p.Second);
        Check(!new World(Path.Combine(dir,"b")).Row("Undo Last Import").Read().Enabled,"nothing to undo at first");
        w.Import(next);string msg=w.Press("Preview Changes");var shown=w.Share.Parameters.Where(p=>p.Wide && p.Read().Supported).ToList();
        Check(shown.Count==differ && msg.StartsWith(differ+" changes") && Same(start,w.All()) && disk.SequenceEqual(w.Files()),"preview lists every difference and changes nothing",$"{differ} changes, for example {shown[0].Name}: {shown[0].Read().Applied}");
        w.Press("Apply Settings");Check(Same(target,w.All()) && !w.Row("Apply Settings").Read().Enabled && w.Row("Undo Last Import").Read().Enabled,"applied; Apply needs a new validation",w.Share.Message);
        w.Load(Random(w,22));w.Press("Undo Last Import");Check(Same(start,w.All()) && !w.Row("Undo Last Import").Read().Enabled && !File.Exists(Path.Combine(w.Dir,"share-undo.cfg")),"Undo Last Import restores the complete previous configuration",w.Share.Message);
        w.Import(next);w.Press("Apply Settings");w=new World(w.Dir);items=w.Items;Check(w.Row("Undo Last Import").Read().Enabled && Same(target,w.All()),"undo is still there after a restart");
        w.Press("Undo Last Import");Check(Same(start,w.All()),"and works");
        w.Load(start);w.Store();disk=w.Files();int broken=0,cases=0;
        for(int k=0;k<items.Count;k++)
        {
            if(start[k]==target[k])continue;
            foreach(bool throws in new[]{true,false})
            {
                var item=items[k];var set=item.Set;int calls=0;cases++;
                item.Set=v=>{if(++calls==1 && throws)throw new InvalidOperationException("x");if(calls>1)set(v);};
                w.Import(next);w.Press("Apply Settings");item.Set=set;
                if(!Same(start,w.All()) || !w.Share.Warning || !w.Share.Message.Contains("All previous settings are restored") || w.Row("Undo Last Import").Read().Enabled || File.Exists(Path.Combine(w.Dir,"share-undo.cfg")))broken++;
            }
        }
        Check(broken==0 && disk.SequenceEqual(w.Files()),"a setting that throws or ignores its value: complete rollback, in memory and on disk",$"{cases} failure points");
        w.SaveFails=true;w.Import(next);msg=w.Press("Apply Settings");Check(Same(start,w.All()) && w.Share.Warning && msg.Contains("could not be written") && disk.SequenceEqual(w.Files()),"a settings file that cannot be written: complete rollback",msg);w.SaveFails=false;
        foreach(string file in new[]{"graphics-v1.cfg","lights-v1.cfg"})
        {
            using(var hold=new FileStream(Path.Combine(w.Dir,file),FileMode.Open,FileAccess.Read,FileShare.Read)){w.Import(next);msg=w.Press("Apply Settings");}
            bool mem=Same(start,w.All()) && w.Share.Warning;w.Store();Check(mem && disk.SequenceEqual(w.Files()),"locked file "+file+": previous settings stay",msg);
        }
        {
            var f=w.Graphics.ShareItems().First(i=>i.Key=="Lighting/AO intensity");f.Set(123);bool first,second;string path=Path.Combine(w.Dir,"graphics-v1.cfg");
            using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){first=w.Graphics.SaveNow();second=w.Graphics.SaveNow();}
            Check(!first && !second && w.Graphics.SaveNow() && File.ReadAllText(path).Contains("Lighting/AO intensity=123"),"a failed write is tried again, never reported as saved");w.Load(start);w.Store();
        }
        Directory.CreateDirectory(Path.Combine(w.Dir,"share-undo.cfg.tmp"));w.Import(next);msg=w.Press("Apply Settings");Check(Same(start,w.All()) && w.Share.Warning,"no undo copy, no import",msg);Directory.Delete(Path.Combine(w.Dir,"share-undo.cfg.tmp"));
        w.Import(ShareCode.Encode(items,start));Check(w.Press("Preview Changes").Contains("equals"),"a code with the current settings",w.Share.Message);
        Directory.CreateDirectory(Path.Combine(dir,"c"));File.WriteAllText(Path.Combine(dir,"c","share-undo.cfg"),"garbage");Check(!new World(Path.Combine(dir,"c")).Row("Undo Last Import").Read().Enabled,"a damaged undo copy is ignored");
        w.Clipboard=null;w.Press("Paste settings code");Check(w.Share.Warning && !w.Row("Validate code").Read().Enabled,"an empty clipboard",w.Share.Message);

        System.Console.WriteLine("--- 6. privacy and safety");
        int mark=Sink.Lines.Count;w.Import("my secret text 12345");w.Import(good);w.Press("Apply Settings");w.Press("Undo Last Import");
        Check(!Sink.Lines.Skip(mark).Any(l=>l.Contains("secret") || l.Contains(good.Substring(20,20))),"clipboard text never reaches the log",Sink.Lines.Count-mark+" log lines");
        var raw=System.Text.Encoding.ASCII.GetString(Bytes(good).ToArray());Check(!raw.Contains(Environment.UserName,StringComparison.OrdinalIgnoreCase) && Bytes(good).Count==ShareCode.Header+2*items.Count,"a code holds the header and one number per setting, nothing else",Bytes(good).Count+" bytes");
        string src=string.Concat(Directory.GetFiles(Path.Combine(Meta("Root"),"src"),"*.cs",SearchOption.AllDirectories).Select(File.ReadAllText));
        Check(!Regex.IsMatch(src,@"System\.Net|WebRequest|HttpClient|Socket|Process\.Start"),"no network and no process start anywhere in the mod");
        Check(w.Share.Parameters.Where(p=>p.Button!=null).All(p=>p.IsSwitch && p.Read().Value==0) && string.Join("|",w.Share.Parameters.Take(9).Select(p=>p.Name))=="Export (copies a code)|All graphics settings|Import|Paste settings code|Validate code|Mod version|Preview Changes|Apply Settings|Undo Last Import","menu order");
    }
}
