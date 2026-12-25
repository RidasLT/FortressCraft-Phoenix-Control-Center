using System;

namespace PhoenixControlCenter
{
    // Menu dimensions in panel units, one place for the window and its offline layout test.
    internal static class Layout
    {
        internal const int Width=624, Pad=12, Body=Width-2*Pad;
        internal const int Accent=3, Header=44, TabRow=33, TabRows=2, TabsInRow=4, NavEnd=6, Nav=TabRows*TabRow+NavEnd, Status=40, Footer=42;
        internal const int Fixed=Accent+Header+Nav+Status+Footer;
        internal const int Row=36, Gap=3, Rows=11, Rail=8, RailGap=6;
        internal const int RowWidth=Body-Rail-RailGap; // rows keep this width with and without a scroll bar
        internal const int Height=Fixed+Rows*Row;
        // Text sizes: window title, row names and values, tabs and buttons, details.
        internal const int Title=16, Main=15, Chip=14, Small=13;
        // Row columns. Every slider starts at Indent+Name, every value and switch ends before the reset arrow.
        internal const int Indent=10, Name=216, Track=232, Value=78, Undo=34, Edge=8;
        internal const int Knob=14, Cycle=96, Heading=540;
        internal const int SwitchApplied=220; // switches have no slider, so their state text may be longer
        internal const int CycleApplied=200;
        internal const int ButtonName=300, Button=104, ButtonApplied=130, WideName=246, WideApplied=314, Info=340;
        // Header, tabs and footer.
        internal const int Grip=22, Brand=80, Product=158, Version=142, ModName=92, ModChip=50, Close=30;
        internal const int TabGap=6, Tab=(Body-(TabsInRow-1)*TabGap)/TabsInRow, Share=120, Key=250, Defaults=176;

        // Slower than the resolution: text stays readable at 1080 lines and does not fill the screen at 2160.
        // 1080: 0.82, 1440: 0.95, 2160: 1.20. A small or narrow window shrinks the menu until it fits.
        internal static float Zoom(float width,float height)
        {
            float lines=Math.Min(height,width*9f/16f);
            float zoom=.82f+(lines-1080f)*(.38f/1080f);
            return Math.Max(.1f,Math.Min(zoom,Math.Min((width-16f)/Width,(height-16f)/Height)));
        }
    }
}
