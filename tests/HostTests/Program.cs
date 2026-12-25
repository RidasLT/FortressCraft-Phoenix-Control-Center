using System;
using System.IO;
using System.Linq;
static partial class HostTests
{
    // HostTests sweep <baseline file>            compare every graphics setting with the recorded output of 0.3.17
    // HostTests record <file>                    write that output (used once with the 0.3.17 sources, see docs/ARCHITECTURE.md)
    // HostTests host                             lifecycle, menu, persistence, reset
    // HostTests coexist [<combined baseline>]    with the sources of Phoenix Global Illumination (-p:GiProject=...)
    static int Main(string[] a)
    {
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        string dir=Directory.CreateTempSubdirectory("host").FullName;
        try
        {
            if(a[0]=="record")File.WriteAllLines(a[1],Sweep.Run(dir));
#if !RECORD
            else if(a[0]=="sweep")
            {
                var want=File.ReadAllLines(a[1]);var got=Sweep.Run(dir);int bad=0;
                for(int i=0;i<Math.Max(want.Length,got.Count);i++){string x=i<want.Length?want[i]:"(nothing)",y=i<got.Count?got[i]:"(nothing)";if(x!=y && bad++<5)Console.WriteLine($"  0.3.17: {x}\n  now:    {y}");}
                Check(bad==0,"every graphics setting acts, shows and resets as in 0.3.17",$"{got.Count} frames compared, {bad} different");
                Check(!got.Any(l=>l.Contains("NOT RESTORED")),"every frame gives the native values back");
                Check(got.Count(l=>l.Contains('='))>500,"the comparison is not empty");
            }
            else if(a[0]=="host"){MenuRules(dir);Run(dir);}
#endif
#if COEXIST || RECORD
            else if(a[0]=="coexist")Coexist.Run(dir,a[1]);
#endif
            else throw new ArgumentException(a[0]);
        }
        finally{Directory.Delete(dir,true);}
#if !RECORD
        Console.WriteLine($"TOTAL pass={pass} fail={fail}");return fail==0?0:1;
#else
        return 0;
#endif
    }
}
