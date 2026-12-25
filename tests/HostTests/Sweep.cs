// Every graphics setting at five values and "game value", plus random combinations, over four native states: what HDRP would read while the
// camera renders, what the menu row shows, and the state after the camera. Rows that are hidden in a state are listed once
// there. The recorded output of 0.3.17 is baseline-0.3.17.txt.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PhoenixControlCenter;
using UnityEngine;
static class Sweep
{
    internal static bool Mine(ShareItem i)=>!i.Key.StartsWith("Eye Adaptation/",StringComparison.Ordinal);
    internal static List<string> Run(string dir)
    {
        var o=new List<string>();
        foreach(string native in Scene.Natives)
        {
            Scene.New(native);string folder=Path.Combine(dir,native);Directory.CreateDirectory(folder);
            var panel=new GraphicsPanel(folder);var items=panel.ShareItems().Where(Mine).ToList();
            var rows=panel.Pages(Array.Empty<ISection>()).SelectMany(p=>p.Parameters).GroupBy(p=>p.Name).ToDictionary(g=>g.Key,g=>g.First());
            string Frame(bool all)
            {
                Time.frameCount++;Time.Now+=1/60.0;panel.Check();var before=Scene.State();panel.Begin(Scene.Cam);var inside=Scene.State();
                string shown=string.Join(" ",(all?items:items.Where(i=>i.Get().HasValue)).Select(i=>{var p=rows[i.Label];var r=p.Read();return $"{i.Label}:{(r.Supported?r.Enabled?"":"locked ":"hidden ")}{r.Value}/{p.Display(r.Value)}/{r.Applied}/{p.NativeLabel()}";}));
                panel.End();return Scene.Changes(before,inside)+" | "+shown+(Scene.Same(before,Scene.State())?"":" | NOT RESTORED "+Scene.Changes(before,Scene.State()));
            }
            Frame(false);o.Add($"{native} | game values | {Frame(true)}");
            foreach(var i in items.OrderBy(i=>i.Key,StringComparer.Ordinal))
            {
                foreach(int v in new[]{i.Min,i.Min+(i.Max-i.Min)/4,i.Min+(i.Max-i.Min)/2,i.Min+3*(i.Max-i.Min)/4,i.Max}.Distinct()){i.Set(v);string now=Frame(false);if(!now.StartsWith(" | "+i.Label+":hidden "))o.Add($"{native} | {i.Key}={v} | {now}");}
                i.Set(null);string back=Frame(false);if(back!=" | ")o.Add($"{native} | {i.Key} reset | {back}");
            }
            var random=new Random(317);
            for(int n=0;n<20;n++){foreach(var i in items.OrderBy(i=>i.Key,StringComparer.Ordinal)){int pick=random.Next(3),v=random.Next(i.Min,i.Max+1);i.Set(pick==0?null:v);}o.Add($"{native} | random {n} | {Frame(false)}");}
            foreach(var p in rows.Values.Where(p=>items.Any(i=>i.Label==p.Name)).OrderBy(p=>p.Name,StringComparer.Ordinal)){p.Set(p.Min);p.Set(p.Max);o.Add($"{native} | row {p.Name} to max | {Frame(false)}");p.ResetOne();o.Add($"{native} | row {p.Name} reset | {Frame(false)}");}
            panel.Reset();string end=Frame(false);o.Add($"{native} | Restore Game Defaults | {end}");panel.Release();
        }
        return o;
    }
}
