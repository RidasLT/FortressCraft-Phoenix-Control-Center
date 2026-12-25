// The parts of the menu without an engine call: its lifetime, its memory, its dimensions, the "Mod Enabled" file and the bounded retry.
using System;
using System.IO;
using PhoenixControlCenter;
using Do=PhoenixControlCenter.MenuLife.Do;
static partial class HostTests
{
    static void MenuRules(string dir)
    {
        Console.WriteLine("--- 0. menu rules");
        var m=new MenuLife();m.Opened();double t=0;bool ok=true;
        void Must(bool b){ok&=b;} void Done(string name){Check(ok,name);ok=true;}
        Do N(bool focused,bool paused,bool owner,bool free,bool gameplay,bool held=false,bool right=false,bool left=false)=>m.Next(focused,paused,owner,free,gameplay,held,t+=1/60.0,right,left);
        Do Mine(bool held=false,bool right=false,bool left=false)=>N(true,false,true,false,false,held,right,left);
        Do Free(bool held=false,bool right=false)=>N(true,false,false,true,true,held,right);
        for(int k=0;k<100;k++)
        {
            Must(Mine()==Do.Run);for(int i=0;i<30;i++)Must(N(false,false,true,false,false)==Do.Idle);
            Must(N(false,true,true,false,false)==Do.Suspend && m.Suspended);t+=60;
            for(int i=0;i<60;i++)Must(N(true,true,false,true,false)==Do.Idle);
            Must(N(true,false,false,true,false,true)==Do.Idle && Free(true)==Do.Resume && Mine(true)==Do.Idle && Mine()==Do.Idle);
        }
        Done("Alt+Tab and the pause screen set the menu aside, 100 times over; the click that comes back presses nothing");
        m.Opened();bool closed=false;for(int i=0;i<60 && !closed;i++){var d=N(true,false,false,false,false);if(d==Do.Close)closed=true;else Free();}
        Must(closed);Done("something that takes the input again and again ends the menu");
        m.Opened();Must(Mine(true,true)==Do.Idle && Mine(true)==Do.Idle && !m.Walking && Mine()==Do.Walk && m.Walking);
        for(int i=0;i<600;i++)Must(Free(i%7==0)==Do.Walk);
        Must(Free(true,true)==Do.Walk && Free()==Do.Back && Mine()==Do.Run);Done("a right click starts and ends walking");
        Must(Mine(true,false,true)==Do.Run && Mine(true,true,true)==Do.Run && Mine()==Do.Run && !m.Walking);Done("not while a slider is dragged");
        foreach(int why in new[]{0,1,2})
        {
            Must(Mine(true,true)==Do.Idle && Mine()==Do.Walk && N(why!=0,why==1,false,why!=2,why==0)==Do.Suspend && m.Suspended && !m.Walking);
            Must(Free()==Do.Resume && Mine()==Do.Idle && Mine()==Do.Run);
        }
        Done("walking ends when the window, the pause screen or another menu needs the input");

        ISection[] Pages(params string[] names)=>Array.ConvertAll(names,n=>(ISection)new Named{Title=n});
        string own=Path.Combine(dir,"state","PhoenixControlCenter"),file=Path.Combine(own,"menu-v1.cfg");var log=new System.Collections.Generic.List<string>();
        MenuState.Load(own,log.Add);Must(MenuState.Category(Pages("A","B","C"))==0);MenuState.Save(log.Add);Must(!Directory.Exists(own));
        MenuState.Choose("C");MenuState.Save(log.Add);Must(File.ReadAllText(file)=="1|C" && !File.Exists(file+".tmp"));
        MenuState.Load(own,log.Add);Must(MenuState.Category(Pages("A","B","C"))==2 && MenuState.Category(Pages("C","A"))==0 && MenuState.Category(Pages("A","B"))==0);
        Done("the category is kept by its name; an unknown one gives the first");
        foreach(string bad in new[]{"","1|","2|C","garbage\n1|C",new string('x',5000)}){File.WriteAllText(file,bad);MenuState.Load(own,log.Add);Must(MenuState.Category(Pages("A","B","C"))==0);}
        File.WriteAllText(file,"1|A");MenuState.Load(own,log.Add);MenuState.Choose("B");
        using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read))MenuState.Save(log.Add);
        Must(log.Count==1 && MenuState.Category(Pages("A","B"))==1);Done("a damaged or locked file does no harm");
        MenuState.Keep("A",4);MenuState.Keep("B",1);Must(MenuState.Scroll("A")==4 && MenuState.Scroll("B")==1 && MenuState.Scroll("C")==0);MenuState.Keep("A",0);MenuState.Keep("B",0);
        Done("every category has its own scroll position");

        own=Path.Combine(dir,"switch");file=Path.Combine(own,"mod-v1.cfg");log.Clear();
        var s=new MasterSwitch(own,log.Add);Must(s.On && !Directory.Exists(own));s.Set(false);Must(!s.On && !new MasterSwitch(own,log.Add).On);s.Set(true);Must(new MasterSwitch(own,log.Add).On);
        foreach(string bad in new[]{"","garbage","1|2",new string('x',5000)}){File.WriteAllText(file,bad);Must(new MasterSwitch(own,log.Add).On);}
        Must(log.Count==0);File.WriteAllText(file,"1|0");using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read)){s=new MasterSwitch(own,log.Add);s.Set(true);Must(s.On && log.Count==1);}
        Done("Mod Enabled is kept in its own file; missing or damaged means ON");

        var r=new Retry();int tries=0;for(int i=0;i<3600;i++)if(r.Due(true,1+i/60f))tries++;Must(tries==Retry.Limit);
        r=default;Must(!r.Due(true,1) && !r.Due(false,2) && !r.Due(true,3.5f) && !r.Due(true,5) && r.Due(true,5.6f));Done("a stopped effect is tried again three times, two seconds apart");

        foreach(var (w,h) in new[]{(1920,1080),(2560,1440),(3840,2160),(3440,1440),(5120,1440),(1920,1200)})
        {
            float z=Layout.Zoom(w,h);Must(z*Layout.Width<=w-15.9f && z*Layout.Height<=h-15.9f && z*Layout.Small>=10.5f && z*Layout.Main>=12);
            Console.WriteLine(FormattableString.Invariant($"     {w}x{h}: scale {z:0.000}, window {z*Layout.Width:0} x {z*Layout.Height:0} px, text {z*Layout.Main:0.0} / {z*Layout.Small:0.0} px"));
        }
        foreach(var (w,h) in new[]{(1280,720),(1024,768),(800,600)}){float z=Layout.Zoom(w,h);Must(z>.3f && z*Layout.Width<=w && z*Layout.Height<=h);}
        Done("the window fits every screen and its text stays readable");
        int inner=Layout.RowWidth-Layout.Indent-Layout.Edge;
        Must(Layout.Name+Layout.Track+Layout.Value+6+Layout.Undo<=inner);Must(Layout.Name+Layout.SwitchApplied+Layout.Value+6+Layout.Undo<=inner);Must(Layout.Name+Layout.CycleApplied+Layout.Cycle+6+Layout.Undo<=inner);
        Must(Layout.Name+Layout.Info<=inner && Layout.Heading<=inner && Layout.WideName+Layout.WideApplied<=inner && Layout.ButtonName+Layout.ButtonApplied+Layout.Button<=inner);
        Must(Layout.Grip+Layout.Brand+Layout.Product+Layout.Version+Layout.ModName+Layout.ModChip+10+Layout.Close<=Layout.Body);
        Must(Layout.TabsInRow*Layout.Tab+(Layout.TabsInRow-1)*Layout.TabGap<=Layout.Body && Layout.TabsInRow*Layout.TabRows==8 && Layout.Share+12+Layout.Key+Layout.Defaults<=Layout.Body);
        Must(Layout.RowWidth+Layout.RailGap+Layout.Rail==Layout.Body && Layout.Row*Layout.Rows+Layout.Fixed==Layout.Height);
        Done("no column, tab or button overlaps the next one");
    }
    sealed class Named:ISection{public string Title{get;set;}public string Status=>"";public System.Collections.Generic.IReadOnlyList<Parameter> Parameters=>Array.Empty<Parameter>();public void RestoreDefaults(){}}
}
