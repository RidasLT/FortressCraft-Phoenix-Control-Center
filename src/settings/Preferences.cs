using System;
using System.IO;
using System.Globalization;

namespace PhoenixControlCenter
{
    // Only user intent crosses sessions. Runtime values and camera masks never enter this file.
    internal sealed class Preferences
    {
        internal bool Ground = true, Spec = true, Ssr = true;
        internal int Percent = 100, PointPower=100, SpotPower=100, PointSoft, Capture=100, Softness;
        internal bool Dirty, Failed;
        internal bool Spot = true, Filter;
        // True when any value differs from the game's own: reason enough to start without the menu.
        internal bool Wanted => LightRecords || !Ground || Percent!=100 || !Spec || !Ssr || Filter;
        // The values that need the private light buffer.
        internal bool LightRecords => !Spot || Softness>0 || PointPower<100 || SpotPower<100 || PointSoft>0 || Capture<100;
        readonly string file;
        readonly Action<string> log;
        // Format 1: version|ground|floor %|direct specular|ssr|spot specular|floor filter|spot softness|point %|spot %|point softness|capture %
        internal Preferences(string file, Action<string> log)
        {
            this.file = file; this.log = log;
            try
            {
                if (!File.Exists(file)) return;
                if (new FileInfo(file).Length > 128) throw new FormatException();
                var fields = File.ReadAllText(file).Trim().Split('|');
                if (fields.Length != 12 || fields[0] != "1") throw new FormatException();
                // Everything is read before anything is kept: a file is accepted whole or not at all.
                bool ground = Bit(fields[1]), spec = Bit(fields[3]), ssr = Bit(fields[4]), spot = Bit(fields[5]), filter = Bit(fields[6]);
                int percent = Percentage(fields[2]), softness = Percentage(fields[7]), point = Percentage(fields[8]),
                    spotPower = Percentage(fields[9]), pointSoft = Percentage(fields[10]), capture = Percentage(fields[11]);
                Ground = ground; Percent = percent; Spec = spec; Ssr = ssr; Spot = spot; Filter = filter;
                Softness = softness; PointPower = point; SpotPower = spotPower; PointSoft = pointSoft; Capture = capture;
                log("loaded " + Encode());
            }
            catch (Exception e) { log("ignored invalid settings: " + e.GetType().Name); Failed = true; }
        }
        static bool Bit(string s) => s == "1" ? true : s == "0" ? false : throw new FormatException();
        static int Percentage(string s) =>
            int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int v) && v <= 100 ? v : throw new FormatException();
        string Encode() => FormattableString.Invariant($"1|{(Ground?1:0)}|{Percent}|{(Spec?1:0)}|{(Ssr?1:0)}|{(Spot?1:0)}|{(Filter?1:0)}|{Softness}|{PointPower}|{SpotPower}|{PointSoft}|{Capture}");
        internal void Defaults() { PointSoft=0; Capture=100; PointPower=SpotPower=100; Softness=0; Spot = true; Filter = false; Ground = Spec = Ssr = true; Percent = 100; Dirty = true; Flush(); }
        internal void Flush()
        {
            if (!Dirty) return;
            string temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(temp, Encode());
                if (File.Exists(file)) File.Replace(temp, file, null); else File.Move(temp, file);
                Dirty = Failed = false; log("saved " + Encode());
            }
            catch (Exception e) { Failed = true; log("settings write failed: " + e.GetType().Name); }
            finally { try { if (File.Exists(temp)) File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
        }
    }
}
