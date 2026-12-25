using System;
using System.Collections.Generic;

namespace PhoenixControlCenter
{
    internal sealed partial class Reflections
    {
        internal int PointCount, CaptureCount;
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
            public string Status=>owner.Status;
            public IReadOnlyList<Parameter> Parameters{get;}
            internal Page(Reflections owner,string title,params Parameter[] parameters)
            {this.owner=owner;Title=title;Parameters=parameters;}
            public void RestoreDefaults()=>owner.RestoreDefaults();
        }
        internal ISection[] Pages()
        {
            var p=Parameters;
            return new ISection[]{
                new Page(this,"Reflections",p[0],p[1],p[3],p[5],p[10]),
                new Page(this,"Spot Lights",p[4],p[8],p[6]),
                new Page(this,"Point Lights",p[7],p[9]),
                new Page(this,"Surface Lighting",p[2])
            };
        }
    }
}
