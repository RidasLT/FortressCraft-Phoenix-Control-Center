using System;
using System.Collections.Generic;
using System.IO;

namespace PhoenixControlCenter
{
    // Share Settings: export and import of settings codes through the clipboard. No network, no account.
    // The clipboard is read only when the player presses Paste, and its text is never logged.
    // Only the settings in the item list can be read or changed: the ones this mod owns.
    internal sealed class SettingsShare:ISection
    {
        readonly List<ShareItem> all;
        readonly string undoFile;
        readonly Func<string> read;
        readonly Action<string> write,log;
        readonly Func<bool> save;
        string pasted;
        ShareCode ready,undo;
        string from="none";
        bool preview;
        internal bool Warning{get;private set;}
        internal string Message{get;private set;}="Settings codes work offline. Nothing is sent anywhere.";
        public string Title=>"Share Settings";
        public string Status=>Warning?"!   "+Message:Message;
        public IReadOnlyList<Parameter> Parameters{get;}
        public void RestoreDefaults(){}

        // save: writes every settings file, false when one failed.
        internal SettingsShare(List<ShareItem> items,string folder,Func<string> read,Action<string> write,Func<bool> save,Action<string> log)
        {
            all=items;this.read=read;this.write=write;this.save=save;this.log=log;
            undoFile=Path.Combine(folder,"share-undo.cfg");
            undo=ReadUndo();
            Parameter Button(string name,string label,Func<bool> enabled,Func<string> text,Action run)=>new Parameter(name,
                ()=>new Reading(true,enabled(),0,text()),_=>Guarded(name,run)){Button=label};
            Parameter Heading(string name)=>new Parameter(name,()=>new Reading(true,false,0,""),_=>{}){ReadOnly=true,Heading=true};
            var rows=new List<Parameter>{
                Heading("Export (copies a code)"),
                Button("All graphics settings","Copy",()=>true,()=>all.Count+" settings",Export),
                Heading("Import"),
                Button("Paste settings code","Paste",()=>true,()=>pasted==null?"":pasted.Length+" characters",Paste),
                Button("Validate code","Validate",()=>pasted!=null,()=>ready!=null?"Valid":Warning && pasted!=null?"Not valid":"",Validate),
                new Parameter("Mod version",()=>new Reading(true,false,0,"this "+Release.Version+"   /   code "+from),_=>{}){ReadOnly=true},
                Button("Preview Changes","Preview",()=>ready!=null,()=>ready==null?"":Changes()+" changes",Preview),
                Button("Apply Settings","Apply",()=>ready!=null,()=>"",Apply),
                Button("Undo Last Import","Undo",()=>undo!=null,()=>undo==null?"Nothing to undo":all.Count+" settings",Undo)
            };
            for(int i=0;i<all.Count;i++)
            {
                int at=i;var item=all[i];
                rows.Add(new Parameter(item.Label,()=>{
                    if(!preview || ready==null)return new Reading(false,false,0,"");
                    int? now=item.Get(),next=ready.Values[at];
                    return new Reading(now!=next,false,0,item.Text(now)+"   >   "+item.Text(next));
                },_=>{}){ReadOnly=true,Wide=true});
            }
            Parameters=rows;
        }
        void Say(string text,bool warning=false){Message=text;Warning=warning;log("share "+(warning?"refused: ":"")+text);}
        void Guarded(string name,Action run)
        {
            try{run();}
            catch(Exception e){ready=null;preview=false;Say(name+" failed: "+e.GetType().Name+". No setting was changed.",true);}
        }
        List<int?> Now(){var v=new List<int?>();foreach(var i in all)v.Add(i.Get());return v;}
        int Changes()
        {
            int n=0;
            for(int i=0;i<all.Count;i++)if(all[i].Get()!=ready.Values[i])n++;
            return n;
        }
        internal void Export()
        {
            var values=Now();
            for(int i=0;i<all.Count;i++)if(!all[i].Valid(values[i])){Say("Not exported: "+all[i].Label+" has a value outside its range.",true);return;}
            string code=ShareCode.Encode(all,values);
            write(code);
            if(read()!=code)Say("The code could not be placed on the clipboard.",true);
            else Say($"Copied: {all.Count} settings, {code.Length} characters.");
        }
        internal void Paste()
        {
            ready=null;preview=false;from="none";pasted=null;
            string text=read();
            if(string.IsNullOrWhiteSpace(text)){Say("The clipboard has no text.",true);return;}
            pasted=text.Length>ShareCode.MaxText?text.Substring(0,ShareCode.MaxText+1):text;
            Say("Code pasted. Press Validate.");
        }
        internal void Validate()
        {
            ready=null;preview=false;from="none";
            var code=ShareCode.Decode(pasted,all,out string why);
            if(code==null){Say(why+" Nothing was changed.",true);return;}
            ready=code;from=code.Version;
            Say($"Valid code: {Changes()} settings differ."+(code.Version==Release.Version?"":$" Mod {code.Version} uses the same settings schema."));
        }
        internal void Preview()
        {
            if(ready==null)return;
            preview=true;int n=Changes();
            Say(n==0?"This code equals your current settings.":$"{n} changes are listed below. Nothing has been changed yet.");
        }
        internal void Apply()
        {
            if(ready==null)return;
            var code=ready;
            var before=Now();
            for(int i=0;i<all.Count;i++)if(!all[i].Valid(before[i])){Say("A current setting could not be read. Nothing was changed.",true);return;}
            // The undo copy is on disk before the first change, so even a crash during the import can be undone.
            string old=File.Exists(undoFile)?File.ReadAllText(undoFile):null;
            if(!WriteUndo(ShareCode.Encode(all,before))){Say("The undo copy could not be saved. Nothing was changed.",true);return;}
            string why=Transact(code.Values,before);
            if(why!=null){WriteUndo(old);Say("Import failed ("+why,true);ready=null;preview=false;return;}
            undo=new ShareCode{Version=Release.Version,Values=before.ToArray()};
            ready=null;preview=false;
            Say("Settings imported. Undo Last Import brings the previous ones back.");
        }
        internal void Undo()
        {
            if(undo==null)return;
            string why=Transact(undo.Values,Now());
            if(why!=null){Say("Undo failed ("+why,true);return;}
            undo=null;ready=null;preview=false;WriteUndo(null);
            Say("The settings from before the import are back.");
        }
        // All or nothing: set, read back, save. Any problem restores every value and saves again.
        string Transact(IReadOnlyList<int?> values,IReadOnlyList<int?> before)
        {
            string why;
            try
            {
                for(int i=0;i<all.Count;i++)if(all[i].Get()!=values[i])all[i].Set(values[i]);
                why=null;
                for(int i=0;i<all.Count && why==null;i++)if(all[i].Get()!=values[i])why=all[i].Label+" was not accepted";
                if(why==null && !save())why="a settings file could not be written";
            }
            catch(Exception e){why=e.GetType().Name;log("share "+e);}
            if(why==null)return null;
            int left=0;
            for(int i=0;i<all.Count;i++)
                try{if(all[i].Get()!=before[i])all[i].Set(before[i]);if(all[i].Get()!=before[i])left++;}
                catch(Exception e){left++;log("share restore "+all[i].Key+" "+e.Message);}
            bool stored=false;
            try{stored=save();}catch(Exception e){log("share restore save "+e.Message);}
            return why+"). "+(left>0?left+" settings could not be restored.":"All previous settings are restored."+(stored?"":" Saving them failed; check the disk."));
        }
        ShareCode ReadUndo()
        {
            try
            {
                if(!File.Exists(undoFile) || new FileInfo(undoFile).Length>ShareCode.MaxText)return null;
                var code=ShareCode.Decode(File.ReadAllText(undoFile),all,out string why);
                if(code==null)log("share undo copy ignored: "+why);
                return code;
            }
            catch(Exception e){log("share undo copy unreadable "+e.GetType().Name);return null;}
        }
        bool WriteUndo(string text)
        {
            string tmp=undoFile+".tmp";
            try
            {
                if(text==null){File.Delete(undoFile);return true;}
                Directory.CreateDirectory(Path.GetDirectoryName(undoFile));
                File.WriteAllText(tmp,text);
                if(File.Exists(undoFile))File.Replace(tmp,undoFile,null);else File.Move(tmp,undoFile);
                return true;
            }
            catch(Exception e){log("share undo copy "+e.GetType().Name);return false;}
        }
    }
}
