public sealed class Governor {
    public int Level {get; private set;}
    float elapsed, stable;
    int frames, slow;
    public void ResetWindow() { elapsed=stable=0; frames=slow=0; }
    public void Tick(float dt) {
        if(dt<=0 || dt>.25f) { ResetWindow(); return; }
        elapsed+=dt; frames++;
        if(dt>.040f) slow++;
        if(elapsed<.75f) return;
        float fps=frames/elapsed;
        if(fps<28.5f || slow*5>=frames) {
            if(Level<2) Level++;
            stable=0;
        } else if(fps>=29.6f && slow<=1) {
            stable+=elapsed;
            if(stable>=12 && Level>0) { Level--; stable=0; }
        } else stable=0;
        frames=slow=0; elapsed=0;
    }
}
