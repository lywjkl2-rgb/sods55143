public sealed class FramePacing {
    public bool Auto { get; private set; } = true;
    public bool Rejected { get; private set; }
    public int Sync { get; private set; }
    public int Cap { get; private set; }
    int frames;
    double seconds;
    public void Toggle() {
        Auto=!Auto;
        Rejected=false;
        Reset();
    }
    void Reset() { frames=0; seconds=0; }
    static int Divisor(double hz) {
        // Include fractional display rates such as 59.94. Never round a faster rate down.
        for(int n=1;n<=4;n++)
            if(hz>=29.9*n && hz<=30.0*n) return n;
        return 0;
    }
    public void Step(bool focused,double hz,double dt) {
        Cap=focused ? 30 : 15;
        int wanted=focused && Auto && !Rejected ? Divisor(hz) : 0;
        if(wanted!=Sync || wanted==0 || !(dt>0)) {
            Sync=wanted;
            Reset();
            return;
        }
        // Some windowed drivers ignore the requested interval. Fall back to the timer.
        seconds+=dt;
        if(++frames>=6) {
            if(seconds<frames/31.0) { Rejected=true; Sync=0; }
            Reset();
        }
    }
}
