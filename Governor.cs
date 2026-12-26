public sealed class Governor {
    public int Level {get; private set;}
    public void EnterRoom() {
        ResetWindow();
        if(Level<2) Level=2;
    }
    public float Scale => Level==0?.80f:Level==1?.70f:Level==2?.60f:.50f;
    public float Shadow => Level==0?.70f:Level==1?.50f:Level==2?.30f:0f;
    float elapsed, stable;
    int frames, slow, severe;
    public void ResetWindow() { elapsed=stable=0; frames=slow=severe=0; }
    public void Tick(float dt) {
        if(dt<=0 || dt>.25f) { ResetWindow(); return; }
        severe=dt>=.050f ? severe+1 : 0;
        if(severe>=2 && Level<3) { Level=3; ResetWindow(); return; }
        elapsed+=dt; frames++;
        if(dt>.040f) slow++;
        if(elapsed<.28f) return;
        float fps=frames/elapsed;
        if((fps<28.5f && slow>=2) || (slow>=2 && slow*4>=frames) || (fps<28 && slow==0)) {
            if(Level<3) Level++;
            stable=0;
        } else if(fps>=29.4f && slow==0) {
            stable+=elapsed;
            if(stable>=(Level==3?4f:6f) && Level>0) { Level--; stable=0; }
        } else stable=0;
        frames=slow=0; elapsed=0;
    }
}
