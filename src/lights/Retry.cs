namespace PhoenixControlCenter
{
    // The game may take a value back, or an effect may stop, for a moment: during loading or after a change of its graphics
    // quality. Try again after two seconds, at most three times for one camera and floor. Then the game keeps the value.
    internal struct Retry
    {
        internal const int Limit=3;
        internal const float Seconds=2;
        int used;
        float at;
        internal bool Due(bool stopped,float now)
        {
            if(!stopped || used>=Limit){at=0;return false;}
            if(at==0){at=now+Seconds;return false;}
            if(now<at)return false;
            at=0;used++;return true;
        }
    }
}
