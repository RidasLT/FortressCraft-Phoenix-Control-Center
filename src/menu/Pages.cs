using System;
using System.Collections.Generic;

namespace PhoenixControlCenter
{
    internal sealed partial class Reflections
    {
        internal int PointCount, CaptureCount;
        internal bool CaptureFailed {get;set;} // the light pass has stopped, for example after a game update
        int dark; // frames with a floor but without a capture that has lights
        // Once per frame, from the light pass.
        internal void Captures(int lights,bool failed)
        {
            CaptureCount=lights;CaptureFailed=failed;
            dark=lights>0 || c.Count==0?0:Math.Min(dark+1,CaptureTrack.Hold+1);
        }
        internal Preferences Settings=>prefs;
        internal Controls Targets=>c;
        internal static bool PointFloor(in SpotRecord row,int value,out float result)
        {
            result=row.minRoughness;
            if(row.lightType!=1)return false;
            // Reuse the native punctual light radius check on a local value only.
            var equivalent=row;
            equivalent.lightType=2;
            if(!Softness.Eligible(equivalent))return false;
            result=Softness.Adjust(equivalent,value);
            return true;
        }
        internal static bool ScaleCapture(ref SpotRecord row,int percent)
        {
            if((row.lightType!=1 && row.lightType!=2) || !(row.specularDimmer>0 && row.specularDimmer<=float.MaxValue))return false;
            row.specularDimmer*=Math.Max(0,Math.Min(100,percent))/100f;
            return true;
        }
        internal sealed class Page:ISection
        {
            readonly Reflections owner;
            public string Title{get;}
            readonly Func<string> help; // explains rows whose value does not act at the moment
            public string Status=>(owner.prefs.Failed || owner.prefs.Dirty?null:help?.Invoke())??owner.Status;
            public IReadOnlyList<Parameter> Parameters{get;}
            internal Page(Reflections owner,string title,Func<string> help,params Parameter[] parameters)
            {this.owner=owner;Title=title;this.help=help;Parameters=parameters;}
            public void RestoreDefaults()=>owner.RestoreDefaults();
        }
        internal ISection[] Pages()
        {
            var p=Parameters;
            return new ISection[]{
                new Page(this,"Reflections",()=>Help,p[0],p[1],p[3],p[5],p[10]),
                new Page(this,"Spot Lights",null,p[4],p[8],p[6]),
                new Page(this,"Point Lights",null,p[7],p[9]),
                new Page(this,"Surface Lighting",null,p[2])
            };
        }
    }
}
