using System;
using System.IO;
using System.Reflection;
// Runs one suite in a temporary folder. The suites keep state in static doubles, so each needs its own process.
static class Runner
{
    static int Main(string[] a)
    {
        string dir=Directory.CreateTempSubdirectory("suite").FullName,back=Environment.CurrentDirectory;Directory.CreateDirectory(Path.Combine(dir,"tests"));Environment.CurrentDirectory=dir;
        try{Type.GetType(a[0],true).GetMethod("Main",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);Console.WriteLine("SUITE PASS "+a[0]);return 0;}
        catch(TargetInvocationException e){Console.WriteLine("FAIL "+a[0]+" "+e.InnerException);return 1;}
        finally{Environment.CurrentDirectory=back;Directory.Delete(dir,true);}
    }
}
