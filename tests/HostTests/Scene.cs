// A camera with a sun and a fresh volume stack, and a complete text of its state. Shared by the comparison with 0.3.17, the host and the coexistence tests.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
static class Scene
{
    internal static Camera Cam;internal static HDAdditionalLightData Sun;internal static readonly string[] Natives={"game","edges","off","fog color"};
    internal static VolumeStack Stack=>HDCamera.Current.volumeStack;
    internal static void New(string native="game")
    {
        Cam=new Camera();Cam.Parts.Add(new HDAdditionalCameraData{gameObject=Cam.gameObject});Camera.main=Cam;WorldScript.instance.localPlayerInstance.PlayerCamera=Cam;
        HDCamera.Current=new HDCamera{camera=Cam};var light=new Light{type=LightType.Directional};Sun=new HDAdditionalLightData();light.Parts.Add(Sun);RenderSettings.sun=light;
        ((HDRenderPipeline)RenderPipelineManager.currentPipeline).Contacts(Stack.GetComponent<ContactShadows>(),3);
        if(native=="edges")
        {
            Stack.GetComponent<ColorAdjustments>().contrast.value=-100;Stack.GetComponent<ColorAdjustments>().saturation.value=99.6f;Stack.GetComponent<Exposure>().compensation.value=1.234f;Stack.GetComponent<Bloom>().intensity.value=.004f;
            Stack.GetComponent<Bloom>().threshold.value=33;Stack.GetComponent<Fog>().meanFreePath.value=1;Stack.GetComponent<FilmGrain>().intensity.value=1;Stack.GetComponent<ContactShadows>().maxDistance.value=512;Stack.GetComponent<ContactShadows>().minDistance.value=30;
            Stack.GetComponent<DepthOfField>().focusDistance.value=250;Stack.GetComponent<Tonemapping>().mode.value=TonemappingMode.ACES;light.color=new Color(1.7f,.2f,0,1);Sun.softnessScale=3.3f;
        }
        if(native=="off")
        {
            Stack.GetComponent<Bloom>().intensity.value=0;Stack.GetComponent<Fog>().enabled.value=false;Stack.GetComponent<DepthOfField>().focusMode.value=DepthOfFieldMode.Off;Stack.GetComponent<ScreenSpaceAmbientOcclusion>().intensity.value=0;
            Stack.GetComponent<ContactShadows>().enable.value=false;Stack.GetComponent<Tonemapping>().mode.value=TonemappingMode.Custom;light.shadows=LightShadows.None;HDCamera.Current.frameSettings.SetEnabled(FrameSettingsField.ExposureControl,false);
        }
        if(native=="fog color"){Stack.GetComponent<Fog>().colorMode.value=FogColorMode.ConstantColor;Stack.GetComponent<Fog>().enableVolumetricFog.value=false;light.shadows=LightShadows.Hard;Stack.GetComponent<DepthOfField>().focusDistanceMode.value=FocusDistanceMode.Camera;}
    }
    static string Text(object o)=>o is float f?f.ToString("R",CultureInfo.InvariantCulture):o?.ToString()??"null";
    internal static Dictionary<string,string> State()
    {
        var d=new Dictionary<string,string>();
        foreach(var part in Stack.Parts)foreach(var (n,p) in part.All())d[n]=Text(p.Boxed)+(p.overrideState?"*":"");
        d["sun.color"]=Text(RenderSettings.sun.color);d["sun.lightDimmer"]=Text(Sun.lightDimmer);d["sun.shadowDimmer"]=Text(Sun.shadowDimmer);d["sun.softnessScale"]=Text(Sun.softnessScale);return d;
    }
    internal static bool Same(Dictionary<string,string> a,Dictionary<string,string> b)=>a.Count==b.Count && a.All(x=>b[x.Key]==x.Value);
    internal static string Changes(Dictionary<string,string> from,Dictionary<string,string> to)=>string.Join(" ",to.Where(x=>from[x.Key]!=x.Value).Select(x=>x.Key+"="+x.Value));
}
