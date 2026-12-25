// A small stand-in for UI Toolkit: the elements, styles and flex layout that src/menu/Surface.cs uses. As in Unity, worldBound is the
// layout of the previous frame. Everything that would be a rebuild or a change on the screen is counted.
using System;
using System.Collections.Generic;
using System.Linq;
namespace UnityEngine
{
    public struct Rect{public float x,y,width,height;public Rect(float a,float b,float w,float h){x=a;y=b;width=w;height=h;} public float xMin=>x;public float yMin=>y;public float xMax=>x+width;public float yMax=>y+height;public Vector2 position=>new(x,y);public Vector2 center=>new(x+width/2,y+height/2);public bool Contains(Vector2 p)=>p.x>=x && p.x<xMax && p.y>=y && p.y<yMax;}
}
namespace UnityEngine.UIElements
{
    public enum DisplayStyle{Flex,None} public enum Position{Relative,Absolute} public enum Overflow{Visible,Hidden} public enum FlexDirection{Column,Row} public enum Align{Auto,FlexStart,Center,FlexEnd} public enum Justify{FlexStart,Center} public enum WhiteSpace{Normal,NoWrap} public enum PickingMode{Position,Ignore} public enum PanelScaleMode{ConstantPixelSize}
    public struct Length{public float v;public bool percent;public static Length Percent(float p)=>new(){v=p,percent=true};public static implicit operator Length(float p)=>new(){v=p};}
    public class Style
    {
        public Length width,height; public float left,top,marginTop,marginBottom,marginLeft,marginRight,paddingLeft,paddingRight,flexGrow,flexShrink,fontSize,opacity=1;
        public float borderBottomLeftRadius,borderBottomRightRadius,borderTopLeftRadius,borderTopRightRadius,borderBottomWidth; public Color backgroundColor,color,borderBottomColor;
        public Position position;public Overflow overflow;public FlexDirection flexDirection;public Align alignItems;public Justify justifyContent;public WhiteSpace whiteSpace;public TextAnchor unityTextAlign;public FontStyle unityFontStyleAndWeight;
        DisplayStyle d;public int Flips;public DisplayStyle display{get=>d;set{if(d!=value)Flips++;d=value;}}
    }
    public class MeshGenerationContext{public Painter2D painter2D;} public class Painter2D{public Color strokeColor;public float lineWidth;public void BeginPath(){}public void MoveTo(Vector2 v){}public void LineTo(Vector2 v){}public void BezierCurveTo(Vector2 a,Vector2 b,Vector2 c){}public void Stroke(){}}
    public class VisualElement
    {
        public static int Made,Cleared; public readonly Style style=new(); public readonly List<VisualElement> Kids=new(); public VisualElement Parent; public PickingMode pickingMode; public Action<MeshGenerationContext> generateVisualContent; public object panel; public Rect worldBound;
        public VisualElement()=>Made++; public void Add(VisualElement v){v.Parent=this;Kids.Add(v);} public void Clear(){Cleared++;Kids.Clear();}
        public IEnumerable<VisualElement> All()=>new[]{this}.Concat(Kids.SelectMany(k=>k.All()));
        public bool Shown=>style.display==DisplayStyle.Flex && (Parent==null || Parent.Shown);
        public void Arrange(float x,float y,float w,float h)
        {
            worldBound=new Rect(x,y,w,h);bool row=style.flexDirection==FlexDirection.Row;var s=style;var flow=Kids.Where(k=>k.style.display==DisplayStyle.Flex && k.style.position==Position.Relative).ToList();
            float inner=w-s.paddingLeft-s.paddingRight;float W(VisualElement k)=>k.style.width.percent?inner*k.style.width.v/100:k.style.width.v;
            float used=flow.Sum(k=>row?W(k)+k.style.marginLeft+k.style.marginRight:k.style.height.v+k.style.marginTop+k.style.marginBottom),spare=Math.Max(0,(row?inner:h)-used),grow=flow.Sum(k=>k.style.flexGrow);
            float at=row?x+s.paddingLeft:y+(s.justifyContent==Justify.Center?spare/2:0);
            foreach(var k in flow)
            {
                float extra=grow>0?spare*k.style.flexGrow/grow:0,kw=W(k),kh=k.style.height.v;
                if(row){at+=k.style.marginLeft;float ky=s.alignItems==Align.Center?y+(h-kh)/2:s.alignItems==Align.FlexEnd?y+h-kh:y;k.Arrange(at,ky,kw+extra,kh);at+=kw+extra+k.style.marginRight;}
                else{at+=k.style.marginTop;k.Arrange(x+s.paddingLeft+k.style.marginLeft,at,kw,kh+extra);at+=kh+extra+k.style.marginBottom;}
            }
            foreach(var k in Kids.Where(k=>k.style.display==DisplayStyle.Flex && k.style.position==Position.Absolute))k.Arrange(x+k.style.left,y+k.style.top,W(k),k.style.height.v);
        }
    }
    public class Label:VisualElement{public string text;public Label(string t){text=t;}}
    public class PanelSettings:Object{public Object targetTexture,themeStyleSheet;public int targetDisplay;public float sortingOrder,scale=1;public bool clearColor,clearDepthStencil;public PanelScaleMode scaleMode;}
    public class UIDocument:MonoBehaviour{public static UIDocument Last;PanelSettings p;public PanelSettings panelSettings{get=>p;set{p=value;Last=this;}} public VisualElement rootVisualElement=new(){panel=new object()};}
    public static class RuntimePanelUtils{public static Vector2 ScreenToPanel(object panel,Vector2 p)=>p*(1/UIDocument.Last.panelSettings.scale);}
}
