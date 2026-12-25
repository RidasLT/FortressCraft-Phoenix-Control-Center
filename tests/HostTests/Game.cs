// The game's side of the mod interface, as far as src/Mod.cs uses it.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
public class ModRegistrationData{}
public abstract class FortressCraftMod:MonoBehaviour{public abstract ModRegistrationData Register();}
public enum GameStateEnum{Menu,Loading,Playing}
[Flags] public enum UIRules{None=0,RestrictMovement=1,RestrictLooking=2,RestrictBuilding=4,RestrictInteracting=8}
public static class UIManager{public static bool GamePaused,CursorShown;public static readonly Dictionary<string,UIRules> Rules=new();public static void AddUIRules(string id,UIRules r)=>Rules.Add(id,r);public static void RemoveUIRules(string id)=>Rules.Remove(id);}
 public static class GameState{public static GameStateEnum State=GameStateEnum.Playing;public static bool PlayerSpawnedAndHadUpdates=true;}
public class WorldScript{public static WorldScript instance=new();public LocalPlayer localPlayerInstance=new();public class LocalPlayer{public Camera PlayerCamera;}}
public class UnityBaseManager{public static UnityBaseManager instance=new();public PlanarReflectionProbe mRP,IntroFloorProbe;}
public class RoomController{public static List<RoomController> mRoomControllers=new();readonly PlanarReflectionProbe mRP;public RoomController(PlanarReflectionProbe p){mRP=p;}public override string ToString()=>mRP.name;}
public static class PhoenixInput
{
    public class Binding{public string Id;} public class Snapshot{public string Get(string id,int slot)=>slot==0?Bound:null;}
    public static string Bound=""; public static Binding[] Bindings={new Binding{Id="Jump"}}; public static Snapshot CreateBindingSnapshot()=>new();
    public static object TextInputOwner; public static bool GameplayInputAllowed=>TextInputOwner==null && !UIManager.GamePaused; public static KeyCode Pressed; public static bool Mouse,Right,RightDown; public static Vector2 MousePosition,MouseScrollDelta; public static bool MouseDown;
    public static bool PhysicalMouseButton(int button,int phase)=>button==0?phase==1?MouseDown:Mouse:button==1 && (phase==1?RightDown:Right); public static bool PhysicalKey(KeyCode k,int phase)=>Pressed==k;
    public static bool GetKeyDown(KeyCode k)=>TextInputOwner==null && Pressed==k; public static bool TextKeyDown(KeyCode k,object owner)=>ReferenceEquals(owner,TextInputOwner) && Pressed==k;
    public static void BeginTextInput(object o)=>TextInputOwner=o; public static void EndTextInput(object o){if(ReferenceEquals(o,TextInputOwner))TextInputOwner=null;} public static bool OwnsTextInput(object o)=>ReferenceEquals(o,TextInputOwner);
}
