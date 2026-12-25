using UnityEngine;

namespace PhoenixControlCenter
{
    // One prefix for every line of this mod in Player.log.
    internal static class ModLog
    {
        internal static void Write(string s) => Debug.Log("[PhoenixCC] " + s);
    }
}
