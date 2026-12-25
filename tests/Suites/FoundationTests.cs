using System;
using System.IO;
using System.Collections.Generic;
using PhoenixControlCenter;
using UnityEngine.Rendering.HighDefinition;
class FoundationTests
{
    static int count;
    static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        Console.WriteLine("OK " + label); count++;
    }
    static void Main()
    {
        string directory = Path.Combine(Directory.GetCurrentDirectory(), "tests", "session-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "prefs");
        var log = new List<string>();
        Preferences Load() => new Preferences(path, log.Add);
        var prefs = Load();
        Check(!File.Exists(path) && !prefs.Dirty && prefs.Percent == 100, "defaults without file writes");
        var controls = new Controls();
        var section = new Reflections(controls, prefs);
        var p = section.Parameters;
        var cam = new UnityEngine.Camera();
        var data = new HDAdditionalCameraData { gameObject = cam.gameObject };
        controls.Sync(data);
        Check(p[0].Read().Note == Reflections.NoFloor && p[1].Read().Note == Reflections.NoFloor && !p[2].Read().Supported, "floor rows stay and explain, unsupported camera row hidden");
        p[3].Set(0); Check(p[3].Read().Note == Reflections.SsrOff && !prefs.Dirty, "unsupported request ignored");
        p[1].Set(80); Check(prefs.Percent == 80 && prefs.Dirty, "floor request without a floor is stored"); p[1].Set(100); prefs.Flush(); prefs.Dirty = false;
        var floor = UnityBaseManager.instance.mRP = new PlanarReflectionProbe();
        HDCamera.current.frameSettings.mask = new[] { false, true };
        controls.Sync(data); controls.Sample(cam);
        Check(p[2].Read().Supported && !p[3].Read().Enabled && p[3].Read().Note == Reflections.SsrOff, "camera capability filtering");
        p[1].Set(-1); Check(floor.multiplier == 0, "slider clamp");
        p[1].Set(50); Check(floor.multiplier == 1 && prefs.Dirty, "slider backend and persistence");
        p[0].Set(0); p[1].Set(80);
        Check(floor.weight == 0 && prefs.Percent == 50, "ground off locks slider");
        p[2].Set(0);
        Check(!prefs.Spec && !controls.Spec, "direct specular off");
        prefs.Flush(); controls.Release();
        Check(floor.multiplier == 2 && floor.weight == .75f && !data.renderingPathCustomFrameSettingsOverrideMask.mask[1], "unload restores game state");
        prefs = Load(); Check(!prefs.Spec && !prefs.Ground && prefs.Percent == 50 && prefs.Ssr, "round trip");
        section = new Reflections(controls, prefs); section.Begin();
        controls.Sync(data); section.ApplyPending();
        Check(floor.multiplier == 1 && floor.weight == 0 && section.Pending, "pending camera sample");
        controls.Sample(cam); section.ApplyPending();
        Check(!controls.Spec && !section.Pending, "apply after sample");
        section.RestoreDefaults();
        Check(floor.weight == .75f && floor.multiplier == 2 && controls.Spec && !data.renderingPathCustomFrameSettingsOverrideMask.mask[1], "restore button");
        Check(File.ReadAllText(path) == "1|1|100|1|1|1|0|0|100|100|0|100" && !prefs.Dirty && !prefs.Failed, "restore persisted via replacement");
        prefs.Spec = prefs.Ssr = false; section.Begin();
        HDCamera.current.frameSettings.mask[0] = true; controls.Sample(cam); section.ApplyPending();
        Check(!controls.Spec && controls.Ssr && section.Pending, "serial camera gates");
        controls.Sample(cam); section.ApplyPending();
        Check(!controls.Ssr && !section.Pending, "SSR after fresh sample");
        section.RestoreDefaults(); controls.Release();
        foreach (var invalid in new[] { "1|0|101|1|1|1|0|0|100|100|0|100", "1|1|40|2|0|1|0|0|100|100|0|100", "1|1|40|0|X|1|0|0|100|100|0|100",
            "1|0|40|0|0", "2|0|40|0|0|0|1|50|50|50|50|50", "1|0|40|0|0|0|1|50|50|50|50|50|1", "1|0|40|0|0|0|1|50|50|50|-1|50", "1|0|40|0|0|0|1|50|50|50|50|101", "", new string('x', 129) })
        {
            File.WriteAllText(path, invalid); var f = Load();
            Check(f.Failed && f.Spec && f.Ssr && f.Percent == 100 && f.Ground && File.ReadAllText(path) == invalid, "reject malformed settings");
        }
        var blocked = new Preferences(Path.Combine(path, "invalid"), log.Add);
        blocked.Defaults(); Check(blocked.Failed && blocked.Dirty, "failed persistence reported");
        File.Delete(path); Directory.Delete(directory);
        Console.WriteLine("PASS assertions=" + count);
    }
}
