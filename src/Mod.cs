using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace PhoenixControlCenter
{
    // Entry point for the native loader, camera hooks and menu lifecycle. The only FortressCraftMod in this assembly.
    public sealed class PhoenixControlCenterMod : FortressCraftMod
    {
        static PhoenixControlCenterMod owner;
        readonly Controls controls = new Controls();
        // NumPad /. Phoenix Global Illumination uses NumPad *.
        const KeyCode Key = KeyCode.KeypadDivide;
        bool registered, running, open, activated, closing, failed, visible, walking, yielded;
        int panelRetries, arrivals;
        CursorLockMode previous;
        float next;
        Camera target;
        Preferences preferences;
        SoftnessPass softnessPass;
        Reflections section;
        Surface surface;
        GraphicsPanel graphics;
        SettingsShare share;
        MasterSwitch master;
        Parameter modEnabled;
        Retry lightRetry, passRetry;
        readonly MenuLife life = new MenuLife();
        // The loader creates every plugin component first and calls Register() on them afterwards. Phoenix Global Illumination
        // hooks the camera in Register(), so a hook made here always runs before it, whatever the mod order: its Eye Adaptation
        // then reads the Exposure comp. of this menu, as it did in the combined 0.3.17. Does nothing until registered.
        void Awake() => RenderPipelineManager.beginCameraRendering += BeginGraphics;
        public override ModRegistrationData Register()
        {
            registered = !Application.isBatchMode;
            OnEnable();
            return new ModRegistrationData();
        }
        void OnEnable()
        {
            if (!registered || failed || running || owner || !isActiveAndEnabled) return;
            var folder = Path.Combine(Application.persistentDataPath, "PhoenixControlCenter");
            preferences=new Preferences(Path.Combine(folder,"lights-v1.cfg"),ModLog.Write);
            section = new Reflections(controls, preferences);
            graphics=new GraphicsPanel(folder);
            share=ConnectShare(folder);
            MenuState.Load(folder,ModLog.Write);
            master=new MasterSwitch(folder,ModLog.Write);
            modEnabled=new Parameter("Mod Enabled",()=>new Reading(true,true,master.On?1:0,""),v=>SetMaster(v==1));
            graphics.Parked=section.Parked=!master.On;
            owner = this; running = true;
            RenderPipelineManager.endCameraRendering += Rendered;
            RenderPipelineManager.beginContextRendering += BeginLights;
            RenderPipelineManager.endContextRendering += EndLights;
            ModLog.Write("Phoenix Control Center "+Release.Version+" "+Release.Edition+" registered / NumPad / / mod enabled="+(master.On?"ON":"OFF"));
        }
        // OFF gives every value of this mod back to the game and stops the work. The settings, the menu and other mods stay
        // as they are. ON applies the stored settings again, without a restart.
        void SetMaster(bool on)
        {
            if(master.On==on)return;
            if(!on){ReleaseGraphics();activated=false;}
            graphics.Parked=section.Parked=!on;
            lightRetry=passRetry=default;yielded=false;next=0;
            master.Set(on);
            ModLog.Write($"mod enabled={(on?"ON":"OFF")} frame={Time.frameCount} {graphics.Timing}");
        }
        // The list and its order are part of the settings schema: see ShareCode.
        SettingsShare ConnectShare(string folder)
        {
            try
            {
                var items=new List<ShareItem>();
                items.AddRange(section.ShareItems());
                items.AddRange(graphics.ShareItems());
                bool Save()
                {
                    if(preferences.Dirty)preferences.Flush();
                    bool stored=!preferences.Dirty;
                    return graphics.SaveNow() && stored;
                }
                return new SettingsShare(items,folder,()=>GUIUtility.systemCopyBuffer,text=>GUIUtility.systemCopyBuffer=text,Save,ModLog.Write);
            }
            catch(Exception e){ModLog.Write("share settings unavailable "+e);return null;}
        }
        void BeginGraphics(ScriptableRenderContext context,Camera cam)
        {
            if(!running || !(activated || open) || !target || cam!=target || cam!=Camera.main || cam.targetTexture || GameState.State!=GameStateEnum.Playing)return;
            graphics.Begin(cam,open && !life.Suspended);
        }
        void BeginLights(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!running || !activated || preferences.Spot || !target || !cameras.Contains(target)
                || GameState.State != GameStateEnum.Playing) return;
            try { section.Highlights.Begin(); } catch (Exception e) { Fail(e); }
        }
        void EndLights(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!running || !target || !cameras.Contains(target)) return;
            graphics.End();
            try { section.Highlights.End(); } catch (Exception e) { Fail(e); }
        }
        void Rendered(ScriptableRenderContext context, Camera cam)
        {
            if(running && cam==target)graphics.End();
            if (!running || !activated || !target || cam != target || (!open && softnessPass==null && !section.Pending && controls.Ssr && controls.Spec)) return;
            try { controls.Sample(cam); } catch (Exception e) { Fail(e); }
        }
        void Fail(Exception e) { failed = true; Debug.LogException(e); OnDisable(); }
        void OnDisable()
        {
            if (!running) return;
            running = false;
            RenderPipelineManager.endCameraRendering -= Rendered;
            RenderPipelineManager.beginContextRendering -= BeginLights;
            RenderPipelineManager.endContextRendering -= EndLights;
            owner = null;
            try { Close(); } finally { preferences.Flush(); ReleaseGraphics(); target = null; activated = false; }
        }
        void ReleaseGraphics()
        {
            graphics.Release();
            try { try { softnessPass?.Dispose(); } finally { softnessPass=null; section.Highlights.Release(); } }
            finally { controls.Release(); }
        }
        void OnDestroy()
        {
            RenderPipelineManager.beginCameraRendering -= BeginGraphics;
            OnDisable();
        }
        static bool Busy()
        {
            var snapshot = PhoenixInput.CreateBindingSnapshot();
            foreach (var binding in PhoenixInput.Bindings)
                for (int i = 0; i < 2; i++)
                {
                    var path = snapshot.Get(binding.Id, i) ?? "";
                    if (path.IndexOf("numpadDivide", StringComparison.OrdinalIgnoreCase) >= 0 ||
                       path.IndexOf("KeypadDivide", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                }
            return false;
        }
        static bool Held() => PhoenixInput.PhysicalMouseButton(0, 0) ||
            PhoenixInput.PhysicalMouseButton(1, 0) || PhoenixInput.PhysicalMouseButton(2, 0);
        void Close(string reason = "shutdown")
        {
            if (!open) return;
            open = closing = false;
            panelRetries = 0;
            Walk(false);
            if (ReferenceEquals(PhoenixInput.TextInputOwner, this))
            {
                PhoenixInput.EndTextInput(this);
                Cursor.lockState = previous; Cursor.visible = visible;
            }
            surface?.Dispose(); surface = null;
            preferences.Flush(); graphics.Save(); MenuState.Save(ModLog.Write);
            ModLog.Write($"menu closed reason={reason} frame={Time.frameCount}");
        }
        void LateUpdate()
        {
            if (!running) return;
            try { Tick(); } catch (Exception e) { Fail(e); }
        }
        bool Show()
        {
            surface?.Dispose();
            surface = new Surface(graphics.Pages(section.Pages()),share,()=>graphics.Timing,RestoreDefaults,modEnabled);
            if (surface.Open()) return true;
            surface.Dispose(); surface = null; return false;
        }
        // The game's pause screen or another window needs the input: hide the menu and give everything back.
        void Aside()
        {
            closing = false;
            surface?.Visible(false);
            Walk(false);
            preferences.Flush(); graphics.Save(); MenuState.Save(ModLog.Write);
            ModLog.Write($"menu set aside frame={Time.frameCount}");
            if (!ReferenceEquals(PhoenixInput.TextInputOwner, this)) return;
            PhoenixInput.EndTextInput(this);
            if (!UIManager.GamePaused) { Cursor.lockState = previous; Cursor.visible = visible; }
        }
        // Walking with the menu open. The game's own rule list keeps building, digging, tools and machines off, so a click or
        // a key cannot change the world. Walking, jumping and looking are the game's own.
        const string WalkRules = "PhoenixControlCenter.Walk";
        void Walk(bool on)
        {
            if (walking == on) return;
            walking = on;
            if (on) UIManager.AddUIRules(WalkRules, UIRules.RestrictBuilding | UIRules.RestrictInteracting);
            else UIManager.RemoveUIRules(WalkRules);
            if (surface != null) surface.Walking = on;
        }
        // One step of the open menu. False: it has been closed or takes no input in this frame.
        bool Menu()
        {
            bool held = Held();
            // Two mods that both wait for the free input would open in turn for ever, so the later one wins.
            if ((life.Walking || life.Suspended) && PhoenixInput.TextInputOwner is FortressCraftMod other && !ReferenceEquals(other, this))
            { Close("menu of another mod"); return false; }
            var step = life.Next(Application.isFocused, UIManager.GamePaused || (life.Walking || life.Suspended) && UIManager.CursorShown,
                ReferenceEquals(PhoenixInput.TextInputOwner, this), PhoenixInput.TextInputOwner == null, PhoenixInput.GameplayInputAllowed,
                held, Time.realtimeSinceStartupAsDouble, PhoenixInput.PhysicalMouseButton(1, 1), PhoenixInput.PhysicalMouseButton(0, 0));
            if (step == MenuLife.Do.Close) { Close("input ownership"); return false; }
            if (step == MenuLife.Do.Suspend) { Aside(); return false; }
            if (step == MenuLife.Do.Walk && !walking)
            {
                preferences.Flush(); graphics.Save();
                PhoenixInput.EndTextInput(this);
                Cursor.lockState = previous; Cursor.visible = visible;
                Walk(true);
            }
            if (step == MenuLife.Do.Back) { Walk(false); PhoenixInput.BeginTextInput(this); }
            if (step == MenuLife.Do.Resume)
            {
                PhoenixInput.BeginTextInput(this);
                surface?.Visible(true);
                ModLog.Write($"menu back frame={Time.frameCount}");
            }
            if (life.Suspended) return false;
            // The game may rebuild its display panel, for example after a resolution change.
            if ((surface == null || !surface.Alive) && !Show() && ++panelRetries > 120) { Close("panel detached"); return false; }
            if (surface == null) return false;
            surface.Walking = walking; // also after the panel was made again
            panelRetries = 0;
            if (closing && !held) { Close("user"); return false; }
            if (Application.isFocused && !walking) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            if (step == MenuLife.Do.Run) return true;
            surface.Update(new Vector2(-1, -1), false, false); // values stay current, nothing can be pressed
            return false;
        }
        // Only what this mod changed. Properties of other mods are never written here.
        void RestoreDefaults()
        {
            section.RestoreDefaults();
            graphics.Reset();
        }
        void Tick()
        {
            graphics.Check();
            section.Highlights.Finish();
            var world = WorldScript.instance;
            var player = world == null ? null : world.localPlayerInstance;
            var cam = player == null ? null : player.PlayerCamera;
            if (GameState.State != GameStateEnum.Playing || !GameState.PlayerSpawnedAndHadUpdates ||
                !cam || !cam.isActiveAndEnabled || cam != Camera.main || cam.targetTexture ||
                !(GraphicsSettings.currentRenderPipeline is HDRenderPipelineAsset) ||
                !cam.TryGetComponent<HDAdditionalCameraData>(out var hd))
            {
                bool playing = GameState.State == GameStateEnum.Playing && GameState.PlayerSpawnedAndHadUpdates;
                if (!ReferenceEquals(target, null)) { ReleaseGraphics(); target = null; }
                if (!playing) activated = false;
                // Leaving the world closes the menu. A camera that is missing for a moment only sets it aside.
                if (!playing) Close("game/camera gate");
                else if (open && !life.Suspended) { life.Aside(); Aside(); }
                return;
            }
            if (target != cam)
            {
                ReleaseGraphics(); target = cam; next = 0;
                lightRetry = passRetry = default; yielded = false;
                if (activated) section.Begin();
            }
            if (!open && Application.isFocused && Cursor.lockState == CursorLockMode.Locked &&
                PhoenixInput.GameplayInputAllowed && PhoenixInput.TextInputOwner == null &&
                PhoenixInput.GetKeyDown(Key) && !Held())
            {
                if (Busy()) ModLog.Write("key already bound; blocked");
                else if (!Show()) ModLog.Write("No active display panel with theme");
                else
                {
                    previous = Cursor.lockState; visible = Cursor.visible;
                    open = true; next = 0; controls.Sampled = false;
                    life.Opened();
                    PhoenixInput.BeginTextInput(this);
                    ModLog.Write($"menu open frame={Time.frameCount}");
                }
            }
            else if (open && (PhoenixInput.TextKeyDown(Key, this) || PhoenixInput.TextKeyDown(KeyCode.Escape, this) ||
                walking && Application.isFocused && PhoenixInput.PhysicalKey(Key, 1)))
                closing = true;
            bool input = open && Menu();
            // Stored settings start with the world. Up to 0.1.0 they waited for the first opening of the menu.
            if (master.On && !activated && (open || preferences.Wanted || graphics.Wanted)) { activated = true; section.Begin(); }
            if (activated) RunLights(hd);
            if (!input) return;
            var mouse = PhoenixInput.MousePosition;
            bool held = PhoenixInput.PhysicalMouseButton(0, 0);
            if (!closing && !surface.Update(new Vector2(mouse.x, Screen.height - mouse.y),
                PhoenixInput.PhysicalMouseButton(0, 1), held)) closing = true;
            if(!held)graphics.Save();
            if (!held && preferences.Dirty && !preferences.Failed) preferences.Flush();
        }
        void RunLights(HDAdditionalCameraData hd)
        {
            float now = Time.unscaledTime;
            if (passRetry.Due(softnessPass != null && softnessPass.Retry, now)) { softnessPass.Dispose(); softnessPass = null; ModLog.Write("light pass starts again"); }
            if (open || preferences.LightRecords)
            {
                softnessPass ??= new SoftnessPass(section,target);
                softnessPass.Check();
            }
            else if(softnessPass!=null) { softnessPass.Dispose();softnessPass=null; }
            if (lightRetry.Due(yielded, now)) { yielded = false; section.Begin(); ModLog.Write("light settings applied again"); }
            if ((open || preferences.Capture<100 || section.Pending || section.Highlights.Active || yielded || !controls.Ground || controls.Percent != 100 || !controls.Spec || !controls.Ssr)
                && now >= next)
            {
                controls.Sync(hd); next = now + 0.15f;
                if (controls.Yielded) { controls.Yielded = false; yielded = true; }
                // Another floor: values that the game took back at the previous one get their three attempts again.
                if (arrivals != controls.Arrivals) { arrivals = controls.Arrivals; lightRetry = default; }
                section.ApplyPending();
                section.Highlights.Sync(now, open);
            }
        }
    }
}
