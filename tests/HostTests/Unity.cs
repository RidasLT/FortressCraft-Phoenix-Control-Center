// Test doubles of the parts of Unity, HDRP and the game that the menu host and the graphics bindings touch. No game file is loaded.
// Parameter ranges are those of HDRP 17.2, so a write outside a range is clamped as in the game.
using System;
using System.Collections.Generic;
using System.Linq;
namespace UnityEngine
{
    public class Object
    {
        static int ids=10; readonly int id=++ids; public bool Dead; public string name="object";
        public static implicit operator bool(Object o)=>o!=null && !o.Dead;
        public int GetInstanceID()=>id;
        public static Light[] Lights=Array.Empty<Light>();
        public static int Searches; public static T[] FindObjectsByType<T>(FindObjectsSortMode mode){Searches++;return typeof(T)==typeof(Light)?(T[])(object)Lights:Others.OfType<T>().ToArray();} public static readonly List<Object> Others=new(); public static T Instantiate<T>(T o) where T:Object=>(T)o.MemberwiseClone(); public HideFlags hideFlags;
        public static void Destroy(Object o){if(o!=null)o.Dead=true;}
    }
    public enum HideFlags{None,HideAndDontSave=61} public enum TextAnchor{MiddleLeft,MiddleCenter,MiddleRight} public enum FontStyle{Normal,Bold}
    public enum FindObjectsSortMode{None} public enum LightType{Spot,Directional,Point} public enum LightmapBakeType{Realtime,Baked} public enum LightShadows{None,Hard,Soft}
    public class GameObject:Object{public GameObject(){} public GameObject(string n){name=n;} public void SetActive(bool on){} public T AddComponent<T>() where T:Component,new()=>new T{gameObject=this}; public void GetComponentsInChildren<T>(bool inactive,List<T> l)=>l.Clear();}
    public class Component:Object
    {
        public GameObject gameObject=new(); internal readonly List<object> Parts=new();
        public bool TryGetComponent<T>(out T part){for(int i=0;i<Parts.Count;i++)if(Parts[i] is T t){part=t;return true;}part=default;return false;}
    }
    public class MonoBehaviour:Component{public bool isActiveAndEnabled=true;}
    public class Light:Component
    {
        public class Output{public LightmapBakeType lightmapBakeType;} public Output bakingOutput=new();
        public LightType type; public bool isActiveAndEnabled=true; public Color color=new(1,.95f,.8f,1); public float intensity=4; public LightShadows shadows=LightShadows.Soft;
    }
    public class Camera:Component{public static Camera main;public bool isActiveAndEnabled=true;public Object targetTexture;}
    public class Texture:Object{}
    public static class RenderSettings{public static Light sun;}
    public static class Time{public static int frameCount=1;public static float deltaTime=1/60f;public static double Now=1;public static double realtimeSinceStartupAsDouble=>Now;public static float unscaledTime=>(float)Now;}
    public static class Application{public static bool isBatchMode,isFocused=true;public static string persistentDataPath;}
    public static class Screen{public static int width=3840,height=2160;}
    public enum CursorLockMode{None,Locked} public static class Cursor{public static CursorLockMode lockState=CursorLockMode.Locked;public static bool visible;}
    public enum KeyCode{None,Escape=27,KeypadDivide=267,KeypadMultiply=268}
    public static class GUIUtility{public static string systemCopyBuffer="";}
    public static class Debug{public static readonly List<string> Lines=new();public static void Log(object o)=>Lines.Add(o.ToString());public static void LogException(Exception e)=>Lines.Add("EXCEPTION "+e);}
    public class HDROutputSettings{public static HDROutputSettings main=new();public bool active;}
    public static class Mathf
    {
        public static float Max(float a,float b)=>Math.Max(a,b); public static float Min(float a,float b)=>Math.Min(a,b); public static float Clamp01(float v)=>Math.Clamp(v,0,1); public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t); public static float InverseLerp(float a,float b,float v)=>a==b?0:Clamp01((v-a)/(b-a)); public static bool Approximately(float a,float b)=>Math.Abs(a-b)<1e-6f;
        public static int RoundToInt(float v)=>(int)MathF.Round(v); public static int Clamp(int v,int a,int b)=>Math.Clamp(v,a,b);
        public static float LinearToGammaSpace(float v)=>v<=0?0:v<=.0031308f?12.92f*v:v<1?1.055f*MathF.Pow(v,.4166667f)-.055f:v==1?1:MathF.Pow(v,.45454545f);
    }
    public struct Color
    {
        public float r,g,b,a; public Color(float x,float y,float z,float w=1){r=x;g=y;b=z;a=w;} public static Color clear=>new(0,0,0,0);
        public float this[int i]{get=>i==0?r:i==1?g:b;set{if(i==0)r=value;else if(i==1)g=value;else b=value;}}
        public override string ToString()=>FormattableString.Invariant($"({r:R},{g:R},{b:R},{a:R})");
    }
    public struct Vector2{public float x,y;public Vector2(float a,float b){x=a;y=b;} public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.x-b.x,a.y-b.y); public static Vector2 operator*(Vector2 a,float k)=>new(a.x*k,a.y*k); public static Vector2 Scale(Vector2 a,Vector2 b)=>new(a.x*b.x,a.y*b.y); public override string ToString()=>FormattableString.Invariant($"({x:R},{y:R})");}
    public struct Vector4{public float x,y,z,w;public Vector4(float a,float b,float c,float d){x=a;y=b;z=c;w=d;} public static bool operator==(Vector4 a,Vector4 b)=>a.Equals(b); public static bool operator!=(Vector4 a,Vector4 b)=>!a.Equals(b); public override bool Equals(object o)=>o is Vector4 v && x==v.x && y==v.y && z==v.z && w==v.w; public override int GetHashCode()=>x.GetHashCode(); public override string ToString()=>FormattableString.Invariant($"({x:R},{y:R},{z:R},{w:R})");}
    public struct Vector3{public float x,y,z;public Vector3(float a,float b,float c){x=a;y=b;z=c;}}
    // Phoenix Global Illumination 0.1.5 lowers the glow of plants. There are no plants here, so these only have to compile.
    public class Shader:Object{static readonly List<string> names=new();public static int PropertyToID(string n){int i=names.IndexOf(n);if(i<0){i=names.Count;names.Add(n);}return i;} public int GetPropertyCount()=>0;public int GetPropertyNameId(int i)=>-1;}
    public class Material:Object{public Shader shader=new();public bool HasProperty(int id)=>false;public float GetFloat(int id)=>0;public Vector4 GetVector(int id)=>default;}
    public class MaterialPropertyBlock{public bool isEmpty=>true;public bool HasProperty(int id)=>false;public float GetFloat(int id)=>0;public Vector4 GetVector(int id)=>default;public void SetFloat(int id,float v){}public void SetVector(int id,Vector4 v){}}
    public struct Bounds{public float SqrDistance(Vector3 p)=>0;}
    public class Renderer:Object{public Bounds bounds;public bool HasPropertyBlock()=>false;public void GetSharedMaterials(List<Material> l)=>l.Clear();public void GetPropertyBlock(MaterialPropertyBlock b){}public void GetPropertyBlock(MaterialPropertyBlock b,int i){}public void SetPropertyBlock(MaterialPropertyBlock b){}public void SetPropertyBlock(MaterialPropertyBlock b,int i){}}
    public class MeshRenderer:Renderer{} public class SkinnedMeshRenderer:Renderer{}
    public struct FrameTiming{public double gpuFrameTime,cpuMainThreadFrameTime,cpuMainThreadPresentWaitTime,cpuRenderThreadFrameTime;}
    public static class FrameTimingManager{public static bool IsFeatureEnabled()=>false;public static void CaptureFrameTimings(){}public static uint GetLatestTimings(uint n,FrameTiming[] t)=>0;}
    public struct Keyframe{public float time,value,inTangent,outTangent;public Keyframe(float t,float v,float i,float o){time=t;value=v;inTangent=i;outTangent=o;}}
    public class AnimationCurve
    {
        readonly Keyframe[] k; public AnimationCurve(params Keyframe[] keys){k=keys;}
        public static AnimationCurve Constant(float a,float b,float v)=>new(new Keyframe(a,v,0,0),new Keyframe(b,v,0,0));
        public float Evaluate(float t) // unweighted cubic Hermite segments
        {
            if(t<=k[0].time)return k[0].value; if(t>=k[^1].time)return k[^1].value;
            int i=1;while(k[i].time<t)i++;var a=k[i-1];var b=k[i];float d=b.time-a.time,s=(t-a.time)/d,s2=s*s,s3=s2*s;
            return (2*s3-3*s2+1)*a.value+(s3-2*s2+s)*d*a.outTangent+(-2*s3+3*s2)*b.value+(s3-s2)*d*b.inTangent;
        }
        public override string ToString()=>string.Join(",",k.Select(x=>FormattableString.Invariant($"{x.time:R}:{x.value:R}:{x.inTangent:R}:{x.outTangent:R}")));
    }
}
namespace UnityEngine.Rendering
{
    using UnityEngine.Rendering.HighDefinition;
    public interface IParameter{bool overrideState{get;set;}object Boxed{get;}}
    public class VolumeParameter<T>:IParameter
    {
        T v; readonly Func<T,T> limit; public VolumeParameter(T x,Func<T,T> limit=null){v=x;this.limit=limit;}
        public T value{get=>v;set=>v=limit==null?value:limit(value);} public bool overrideState{get;set;} public object Boxed=>v;
    }
    public class VolumeComponent:Object
    {
        public bool active=true;
        protected static VolumeParameter<float> Range(float v,float a,float b)=>new(v,x=>Math.Clamp(x,a,b)); protected static VolumeParameter<float> AtLeast(float v,float a)=>new(v,x=>Math.Max(x,a));
        public IEnumerable<(string name,IParameter p)> All()=>GetType().GetFields().Where(f=>typeof(IParameter).IsAssignableFrom(f.FieldType)).OrderBy(f=>f.Name,StringComparer.Ordinal).Select(f=>(GetType().Name+"."+f.Name,(IParameter)f.GetValue(this)));
        public bool AnyPropertiesIsOverridden()=>All().Any(x=>x.p.overrideState);
    }
    public class TextureCurve
    {
        readonly Keyframe[] keys; readonly float zero; public TextureCurve(Keyframe[] k,float zeroValue,bool loop,in Vector2 bounds){keys=k;zero=zeroValue;}
        public int MoveKey(int i,in Keyframe k){keys[i]=k;return i;} public void Release(){}
        public override string ToString()=>zero+"/"+new AnimationCurve(keys);
    }
    public static class CoreUtils{public static bool ArePostProcessesEnabled(Camera c)=>true;}
    public struct ScriptableRenderContext{}
    public class RenderPipeline{} public class RenderPipelineAsset:Object{}
    public static class GraphicsSettings{public static RenderPipelineAsset currentRenderPipeline=new HDRenderPipelineAsset();}
    public static class RenderPipelineManager
    {
        public static RenderPipeline currentPipeline=new HDRenderPipeline();
        public static event Action<ScriptableRenderContext,Camera> beginCameraRendering,endCameraRendering; public static event Action<ScriptableRenderContext,List<Camera>> beginContextRendering,endContextRendering;
        public static int Hooks=>new Delegate[]{beginCameraRendering,endCameraRendering,beginContextRendering,endContextRendering}.Sum(d=>d?.GetInvocationList().Length??0);
        // The order of HDRP 17.2: context, then the volume stack of each camera, then the camera callbacks around its rendering.
        public static void Render(Camera c,Action stack,Action image)
        {
            var list=new List<Camera>{c};beginContextRendering?.Invoke(default,list);stack?.Invoke();
            beginCameraRendering?.Invoke(default,c);image?.Invoke();endCameraRendering?.Invoke(default,c);endContextRendering?.Invoke(default,list);
        }
    }
}
namespace UnityEngine.Rendering.HighDefinition
{
    public enum FrameSettingsField{SSR,DirectSpecularLighting,Bloom,Postprocess,ExposureControl,ColorGrading,SSAO,ShadowMaps,RayTracing,ContactShadows,AtmosphericScattering,Volumetrics,FilmGrain,ChromaticAberration,DepthOfField,Tonemapping}
    public class Mask{readonly bool[] v=new bool[32];public bool this[uint i]{get=>v[i];set=>v[i]=value;}}
    public class Settings{public readonly Mask mask=new();public bool IsEnabled(FrameSettingsField f)=>mask[(uint)f];public void SetEnabled(FrameSettingsField f,bool v)=>mask[(uint)f]=v;}
    public class ColorAdjustments:VolumeComponent{public VolumeParameter<float> saturation=Range(12,-100,100),contrast=Range(-8.5f,-100,100),hueShift=Range(0,-180,180),postExposure=new(.25f);}
    public class WhiteBalance:VolumeComponent{public VolumeParameter<float> temperature=Range(3,-100,100),tint=Range(-2.25f,-100,100);}
    public class IndirectLightingController:VolumeComponent{public VolumeParameter<float> indirectDiffuseLightingMultiplier=AtLeast(1,0),reflectionLightingMultiplier=AtLeast(1,0);}
    public class ScreenSpaceAmbientOcclusion:VolumeComponent{public VolumeParameter<bool> rayTracing=new(false);public VolumeParameter<float> intensity=Range(.5f,0,4),radius=Range(2,.25f,5);}
    public class ContactShadows:VolumeComponent{public VolumeParameter<bool> enable=new(true);public VolumeParameter<float> length=Range(.15f,0,1),opacity=Range(1,0,1),maxDistance=AtLeast(50,0),minDistance=AtLeast(0,0);}
    public enum FogColorMode{ConstantColor,SkyColor}
    public class Fog:VolumeComponent{public VolumeParameter<bool> enabled=new(true),enableVolumetricFog=new(true);public VolumeParameter<float> meanFreePath=AtLeast(120,1);public VolumeParameter<FogColorMode> colorMode=new(FogColorMode.SkyColor);public VolumeParameter<Color> color=new(new Color(.4f,.5f,.6f,1)),tint=new(new Color(1,1,1.4f,1));}
    public class Bloom:VolumeComponent{public VolumeParameter<float> intensity=Range(.2f,0,1),threshold=AtLeast(0,0),scatter=Range(.7f,0,1);public bool IsActive()=>intensity.value>0;}
    public enum FilmGrainLookup{Thin1,Custom} public class FilmGrain:VolumeComponent{public VolumeParameter<FilmGrainLookup> type=new(FilmGrainLookup.Thin1);public VolumeParameter<Texture> texture=new(null);public VolumeParameter<float> intensity=Range(0,0,1),response=Range(.8f,0,1);}
    public class ChromaticAberration:VolumeComponent{public VolumeParameter<float> intensity=Range(0,0,1);}
    public enum DepthOfFieldMode{Off,UsePhysicalCamera,Manual} public enum FocusDistanceMode{Volume,Camera}
    public class DepthOfField:VolumeComponent{public VolumeParameter<DepthOfFieldMode> focusMode=new(DepthOfFieldMode.UsePhysicalCamera);public VolumeParameter<FocusDistanceMode> focusDistanceMode=new(FocusDistanceMode.Volume);public VolumeParameter<float> focusDistance=AtLeast(10,.1f);public bool IsActive()=>focusMode.value!=DepthOfFieldMode.Off;}
    public enum TonemappingMode{None,Neutral,ACES,Custom} public class Tonemapping:VolumeComponent{public VolumeParameter<TonemappingMode> mode=new(TonemappingMode.Neutral);}
    public class ScreenSpaceReflection:VolumeComponent{public VolumeParameter<bool> enabled=new(true);}
    public class ShadowsMidtonesHighlights:VolumeComponent
    {
        static readonly Vector4 Flat=new(1,1,1,0); public VolumeParameter<Vector4> shadows=new(Flat),midtones=new(Flat),highlights=new(Flat);public VolumeParameter<float> shadowsStart=AtLeast(0,0),shadowsEnd=AtLeast(.3f,0);
        public bool IsActive()=>!shadows.value.Equals(Flat);
    }
    public class LiftGammaGain:VolumeComponent{public VolumeParameter<Vector4> gamma=new(new Vector4(1,1,1,0)),gain=new(new Vector4(1,1,1,0));}
    public class ColorCurves:VolumeComponent
    {
        static VolumeParameter<TextureCurve> Line()=>new(new TextureCurve(new[]{new Keyframe(0,0,1,1),new Keyframe(1,1,1,1)},0,false,new Vector2(0,1))); static VolumeParameter<TextureCurve> Half()=>new(new TextureCurve(new Keyframe[]{new(0,.5f,0,0)},.5f,false,new Vector2(0,1)));
        public VolumeParameter<TextureCurve> master=Line(),lumVsSat=Half(),satVsSat=Half();
    }
    public enum ExposureMode{Fixed=0,Automatic=1,CurveMapping=2,UsePhysicalCamera=3,AutomaticHistogram=4} public enum AdaptationMode{Fixed,Progressive}
    public class Exposure:VolumeComponent // the values the game ships for the in-world volume
    {
        public VolumeParameter<ExposureMode> mode=new(ExposureMode.Automatic);public VolumeParameter<AdaptationMode> adaptationMode=new(AdaptationMode.Progressive);public VolumeParameter<bool> histogramUseCurveRemapping=new(false);
        public VolumeParameter<float> compensation=new(0),limitMin=new(-5),limitMax=new(0),adaptationSpeedLightToDark=AtLeast(.1f,.001f),adaptationSpeedDarkToLight=AtLeast(5,.001f);
        public VolumeParameter<AnimationCurve> curveMap=new(AnimationCurve.Constant(0,1,1)),limitMinCurveMap=new(AnimationCurve.Constant(0,1,2)),limitMaxCurveMap=new(AnimationCurve.Constant(0,1,3));public VolumeParameter<Vector2> histogramPercentages=new(new Vector2(40,90));
    }
    public enum ShadowUpdateMode{EveryFrame,OnEnable}
    public class HDAdditionalLightData:MonoBehaviour{public bool enabled=true,affectSpecular=true;public float lightDimmer=.9f,shadowDimmer=.8f,softnessScale=1,angularDiameter=.5f,shapeRadius=.025f;public ShadowUpdateMode shadowUpdateMode;}
    public class HDAdditionalCameraData:MonoBehaviour{public bool customRenderingSettings=true;public Settings renderingPathCustomFrameSettings=new(),renderingPathCustomFrameSettingsOverrideMask=new();}
    public struct ProbeSettings{public enum Mode{Realtime,Baked} public bool roughReflections;}
    public class PlanarReflectionProbe:MonoBehaviour{public float weight=.75f,multiplier=2;public ProbeSettings.Mode mode;public ProbeSettings settingsRaw;public ProbeSettings settings=>settingsRaw;public void RequestRenderNextUpdate(){}}
    public class VolumeStack
    {
        public readonly VolumeComponent[] Parts={new ColorAdjustments(),new WhiteBalance(),new IndirectLightingController(),new ScreenSpaceAmbientOcclusion(),new ContactShadows(),new Fog(),new Bloom(),new FilmGrain(),new ChromaticAberration(),new DepthOfField(),new Tonemapping(),new ScreenSpaceReflection(),new ShadowsMidtonesHighlights(),new ColorCurves(),new Exposure()};
        public T GetComponent<T>() where T:VolumeComponent=>Parts.OfType<T>().FirstOrDefault();
    }
    public class HDCamera{public static HDCamera Current=new();public static HDCamera GetOrCreate(Camera c)=>Current;public Camera camera;public VolumeStack volumeStack=new();public Settings frameSettings=new();public HDCamera(){foreach(FrameSettingsField f in Enum.GetValues<FrameSettingsField>())frameSettings.SetEnabled(f,f!=FrameSettingsField.RayTracing);}}
    public enum HDShadowFilteringQuality{Low,Medium,High} public struct HDShadowInitParameters{public HDShadowFilteringQuality directionalShadowFilteringQuality;} public struct RenderPipelineSettings{public HDShadowInitParameters hdShadowInitParams;}
    public class HDRenderPipelineAsset:RenderPipelineAsset{public RenderPipelineSettings currentPlatformRenderPipelineSettings=new(){hdShadowInitParams=new(){directionalShadowFilteringQuality=HDShadowFilteringQuality.High}};}
    public class HDRenderPipeline:RenderPipeline{ContactShadows m_ContactShadows;int m_ContactShadowIndex;public void Contacts(ContactShadows c,int n){m_ContactShadows=c;m_ContactShadowIndex=n;}public override string ToString()=>m_ContactShadows+""+m_ContactShadowIndex;}
}
