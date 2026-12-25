// The game's floor reflection: UnityBaseManager enables one planar probe near the base and requests a capture every FloorInterval
// frames (1, 2 or 3, by PGDynamicResolution); RoomController does the same every 1, 2 or 4 frames in a room.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
static class Floor
{
    internal static PlanarReflectionProbe Probe;internal static bool Near=true,InView=true;internal static int Interval=1,Lights=40,Applied,Captures;static int next;
    internal static void New(){Near=InView=true;Interval=1;Lights=40;Applied=Captures=next=0;Probe=UnityBaseManager.instance.mRP=new PlanarReflectionProbe{weight=1,multiplier=1};Probe.settingsRaw.roughReflections=true;}
    internal static void Update()=>Probe.isActiveAndEnabled=Near;
    // After the player's camera: the capture that this frame asks for.
    internal static void Render(){if(!Near){next=0;return;}if(!InView || Time.frameCount<next)return;next=Time.frameCount+Interval;Captures++;if(PhoenixControlCenter.SoftnessPass.Current?.Capture(Probe,Lights)==true)Applied++;}
}
namespace PhoenixControlCenter
{
    // Capture.cs without the GPU: the same bookkeeping, fed by Floor.
    internal sealed class SoftnessPass:IDisposable
    {
        internal static SoftnessPass Current;internal static bool Broken;readonly Reflections section;internal bool Retry=>false;
#if OLD
        sealed class State{internal int Frame=-100,Count;internal bool Paired;} // ProbeState and its two conditions, as in 0.1.0 and 0.2.0
        readonly Dictionary<PlanarReflectionProbe,State> probes=new();
        internal void Check(){int n=0;foreach(var p in probes)if(p.Key && section.Targets.HasFloor(p.Key) && p.Value.Paired && Time.frameCount-p.Value.Frame<=2)n+=p.Value.Count;section.CaptureCount=n;}
        internal bool Capture(PlanarReflectionProbe p,int lights)
        {
            if(!section.Targets.HasFloor(p))return false;if(!probes.TryGetValue(p,out var s))probes[p]=s=new();
            bool paired=s.Paired && Time.frameCount-s.Frame<=2;s.Frame=Time.frameCount;s.Count=lights;s.Paired=true;return paired && section.Settings.Capture<100 && section.Targets.Ground && section.Targets.Percent>0;
        }
#else
        readonly Dictionary<PlanarReflectionProbe,CaptureTrack> probes=new();
        internal void Check(){int n=0;foreach(var p in probes)if(p.Key && section.Targets.HasFloor(p.Key))n+=p.Value.Live(Time.frameCount);section.Captures(n,Broken);}
        internal bool Capture(PlanarReflectionProbe p,int lights)
        {
            if(!section.Targets.HasFloor(p))return false;if(!probes.TryGetValue(p,out var s))probes[p]=s=new();
            bool proven=s.Begin(Time.frameCount);s.Count=lights;s.End(Time.frameCount);return proven && section.Settings.Capture<100 && section.Targets.Ground && section.Targets.Percent>0;
        }
#endif
        internal SoftnessPass(Reflections r,Camera c){section=r;Current=this;} public void Dispose(){section.CaptureCount=0;if(Current==this)Current=null;}
    }
}
