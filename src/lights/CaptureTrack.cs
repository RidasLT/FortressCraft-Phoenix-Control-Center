namespace PhoenixControlCenter
{
    // What is known about the captures of one floor probe. The game renders that probe every 1 to 4 frames, by its frame time
    // budget and the resolution of the probe, so a single frame without a capture says nothing.
    internal sealed class CaptureTrack
    {
        // Well above the longest interval of the game, short enough to notice that the captures have really stopped.
        internal const int Hold=30;
        internal int Count; // point and spot lights in the last capture
        int frame=-1000;
        bool proven;
        internal int Frame=>frame;
        // True when the last capture of this probe also reached its second pass, which gives the light list back. HDRP takes the
        // probe's camera from a pool after two frames without a capture, so the camera is no part of this.
        internal bool Begin(int now)
        {
            bool before=proven;
            frame=now;Count=0;proven=false;
            return before;
        }
        internal void End(int now)=>proven=frame==now;
        internal int Live(int now)=>proven && now-frame<=Hold?Count:0;
    }
}
