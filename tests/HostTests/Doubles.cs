// The menu surface needs UI Toolkit and the light pass needs the GPU. Both are replaced here; ShareTests compiles the real menu contract.
using System;
using UnityEngine;
namespace PhoenixControlCenter
{
    internal sealed class Surface:IDisposable
    {
        internal static Surface Last;internal static int Shown;internal readonly ISection[] Sections;internal readonly SettingsShare Share;internal readonly Action Defaults;internal bool Alive{get;private set;}
        internal bool Walking,Hidden;internal readonly Parameter Master;internal static int Pressable;
        internal Surface(ISection[] modules,SettingsShare share,Func<string> timing,Action defaults,Parameter master){Sections=modules;Share=share;Defaults=defaults;Master=master;Last=this;} internal void Visible(bool on)=>Hidden=!on;
        internal bool Open(){Alive=true;Shown++;return true;} internal bool Update(Vector2 p,bool down,bool held){if(p.x>=0)Pressable++;return true;} public void Dispose()=>Alive=false;
    }
    internal sealed class SoftnessPass:IDisposable
    {
        internal static int Live,Made;internal static bool Broken;internal bool Retry=>Broken;internal SoftnessPass(Reflections r,Camera c){Live++;Made++;}internal void Check(){} public void Dispose()=>Live--;
    }
}
