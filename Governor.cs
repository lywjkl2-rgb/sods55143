public sealed class Governor {
    public int Level {get; private set;}
    float elapsed, stable;
    int frames, slow, severe;
    public void ResetWindow() { elapsed=stable=0; frames=slow=severe=0; }
    public void Tick(float dt) {
        if(dt<=0 || dt>.25f) { ResetWindow(); return; }
        severe=dt>=.050f ? severe+1 : 0;
        if(severe>=3 && Level<3) { Level=3; ResetWindow(); return; }
        elapsed+=dt; frames++;
        if(dt>.040f) slow++;
        if(elapsed<.36f) return;
        float fps=frames/elapsed;
        if((fps<28.5f && slow>=2) || slow*4>=frames || (fps<27 && slow==0)) {
            if(Level<3) Level++;
            stable=0;
        } else if(fps>=29.4f && slow==0) {
            stable+=elapsed;
            if(stable>=(Level==3?5f:9f) && Level>0) { Level--; stable=0; }
        } else stable=0;
        frames=slow=0; elapsed=0;
    }
}
