using System;
using System.IO;

namespace PhoenixControlCenter
{
    // "Mod Enabled". Its own file, so that it is neither a setting of a category nor part of a Share code.
    // A missing or damaged file means ON.
    internal sealed class MasterSwitch
    {
        readonly string path;
        readonly Action<string> log;
        internal bool On {get;private set;}=true;
        internal MasterSwitch(string folder,Action<string> log)
        {
            path=Path.Combine(folder,"mod-v1.cfg");this.log=log;
            try{if(File.Exists(path) && new FileInfo(path).Length<=16)On=File.ReadAllText(path).Trim()!="1|0";}
            catch(Exception e){log("mod switch not read "+e.GetType().Name);}
        }
        internal void Set(bool on)
        {
            On=on;
            if(!SmallFile.Write(path,on?"1|1":"1|0"))log("mod switch not saved");
        }
    }

    // One line of text, replaced as a whole.
    internal static class SmallFile
    {
        internal static bool Write(string path,string text)
        {
            string tmp=path+".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(tmp,text);
                if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
                return true;
            }
            catch(Exception)
            {
                try{File.Delete(tmp);}catch(Exception){}
                return false;
            }
        }
    }
}
