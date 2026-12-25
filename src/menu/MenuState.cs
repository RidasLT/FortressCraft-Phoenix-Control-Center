using System;
using System.Collections.Generic;
using System.IO;

namespace PhoenixControlCenter
{
    // Where the player was in the menu. The category is kept in its own small file, by name, so that a later version with other
    // categories falls back to the first one. The scroll positions live as long as the game runs. Neither is shared or reset.
    internal static class MenuState
    {
        static readonly Dictionary<string,int> scroll=new Dictionary<string,int>();
        static string path,page="",stored="";
        internal static bool Sharing;
        internal static void Load(string folder,Action<string> log)
        {
            path=Path.Combine(folder,"menu-v1.cfg");page=stored="";
            try
            {
                if(!File.Exists(path) || new FileInfo(path).Length>128)return;
                string text=File.ReadAllText(path).Trim();
                if(text.StartsWith("1|",StringComparison.Ordinal))page=stored=text.Substring(2);
            }
            catch(Exception e){log("menu category not read "+e.GetType().Name);}
        }
        internal static void Save(Action<string> log)
        {
            if(path==null || page==stored)return;
            if(!SmallFile.Write(path,"1|"+page))log("menu category not saved");
            stored=page; // a failed write is not repeated every time the menu closes
        }
        internal static int Category(ISection[] sections)=>Math.Max(0,Array.FindIndex(sections,s=>s.Title==page));
        internal static void Choose(string title)=>page=title;
        internal static int Scroll(string title)=>scroll.TryGetValue(title,out int v)?v:0;
        internal static void Keep(string title,int first)=>scroll[title]=first;
    }

    // The menu is open until the player closes it. Losing the window, or the game's own pause screen (the game pauses 0.5 s
    // after the focus is lost), only sets it aside. No engine calls, so the rules are tested offline.
    // The same rules as in Phoenix Global Illumination 0.1.5, where they passed in the game.
    internal sealed class MenuLife
    {
        // Run: take input. Idle: visible, no input. Suspend: hide and give the input back. Resume: show and take it again.
        // Walk: visible, the player walks and looks around. Back: the menu takes the mouse again.
        internal enum Do { Run, Idle, Suspend, Resume, Close, Walk, Back }
        internal const int MaxLosses=10;
        internal const double LossSeconds=5;
        bool settle, turning; // turning: the right button is down, the change comes when every button is up
        int losses;
        double since;
        internal bool Suspended {get;private set;}
        internal bool Walking {get;private set;}
        internal void Opened(){Suspended=Walking=settle=turning=false;losses=0;since=0;}
        internal void Aside(){Suspended=true;Walking=turning=false;}

        // owner: the game's text input belongs to this menu; free: to nobody; gameplay: the player's keys reach the game;
        // held: a mouse button is down. right: the right button went down in this frame. left: the left button is down.
        internal Do Next(bool focused,bool paused,bool owner,bool free,bool gameplay,bool held,double now,bool right=false,bool left=false)
        {
            if(Suspended)
            {
                // gameplay is true only after all keys were released, so nothing that closed the pause screen acts here.
                if(!focused || paused || !free || !gameplay)return Do.Idle;
                Suspended=false;settle=true;return Do.Resume;
            }
            if(Walking)
            {
                // The game or another window needs the input: the same way back as from the menu itself.
                if(!focused || paused || !free){Aside();return Do.Suspend;}
                if(right)turning=true;
                if(turning && !held){turning=Walking=false;return Do.Back;}
                return Do.Walk;
            }
            if(!focused)
            {
                settle=true;turning=false;
                if(!paused && owner)return Do.Idle;
                Suspended=true;return Do.Suspend;
            }
            if(paused || !owner || gameplay)
            {
                // Something takes the input again and again: end it instead of fighting over it.
                if(now-since>LossSeconds){since=now;losses=0;}
                if(++losses>MaxLosses)return Do.Close;
                turning=false;Suspended=true;return Do.Suspend;
            }
            // The click that brings the window back must not press a control under the pointer.
            if(settle){if(!held)settle=false;return Do.Idle;}
            // Never while the left button drags a slider or the window.
            if(right && !left)turning=true;
            if(turning)
            {
                if(held)return Do.Idle;
                turning=false;Walking=true;return Do.Walk;
            }
            return Do.Run;
        }
    }
}
