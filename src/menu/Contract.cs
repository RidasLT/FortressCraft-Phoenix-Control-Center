using System;
using System.Collections.Generic;

namespace PhoenixControlCenter
{
    // Main thread. Providers own validation, persistence and resource lifetime.
    public interface ISection
    {
        string Title { get; }
        string Status { get; }
        IReadOnlyList<Parameter> Parameters { get; }
        void RestoreDefaults();
    }

    public readonly struct Reading
    {
        public readonly bool Supported, Enabled;
        public readonly int Value;
        public readonly string Applied;
        // Why the stored value does not act at the moment. Null: it acts.
        public readonly string Note;
        public Reading(bool supported, bool enabled, int value, string applied, string note = null)
        { Supported = supported; Enabled = enabled; Value = value; Applied = note ?? applied; Note = note; }
    }

    public sealed class Parameter
    {
        public string Name { get; }
        public int Min { get; }
        public int Max { get; }
        public string Unit { get; }
        internal Action ResetEffect {get;set;}
        internal Func<int> Native {get;set;}
        internal Func<string> NativeLabel {get;set;}
        internal Action ResetOne {get;set;}
        internal string Display(int value)=>Format!=null?Format(value):value+Unit;
        // Relative sliders express identity on the current unmodified target.
        internal void Relative(bool additive)
        {
            Native=()=>additive?0:100;
            NativeLabel=()=>additive?"0% (native roughness)":"100% of native";
            ResetOne=()=>request(Native());
        }
        internal Func<int,string> Format {get;set;}
        internal Func<int> Swatch {get;set;}
        internal bool Cycle {get;set;}
        // Row kinds of Share Settings. Button: a switch that always reads 0 and shows this text. The others are ReadOnly rows.
        internal bool ReadOnly {get;set;}
        internal string Button {get;set;}
        internal bool Heading {get;set;}
        internal bool Wide {get;set;}
        public bool IsSwitch => Unit == null;
        public Func<Reading> Read { get; private set; }
        readonly Action<int> request;
        // Omit unit for a binary switch. For a slider use a unit or an empty string.
        public Parameter(string name, Func<Reading> read, Action<int> request, string unit = null, int min = 0, int max = 1)
        {
            if (max <= min || (unit == null && (min != 0 || max != 1))) throw new ArgumentException(nameof(max));
            Name = name; Read = read; this.request = request; Unit = unit; Min = min; Max = max;
        }
        // While parked() the row shows its stored value and is locked: the mod is switched OFF and reads nothing from the game.
        internal void Park(Func<bool> parked, Func<int> stored)
        {
            var live = Read;
            Read = () => parked() ? new Reading(true, false, stored(), "") : live();
        }
        public void Set(int value)
        {
            var state = Read();
            if (!state.Supported || !state.Enabled) return;
            value = Math.Max(Min, Math.Min(Max, value));
            if (state.Value != value) request(value);
        }
    }
}
