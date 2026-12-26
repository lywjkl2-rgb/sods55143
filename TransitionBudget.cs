using UnityEngine;

// Called even while the game clock is paused. Never boost for an entire network wait.
public sealed class TransitionBudget {
    public bool Active { get; private set; }
    public bool Boosting { get; private set; }
    public double Start { get; private set; }
    public bool Changed { get; private set; }
    ThreadPriority priority;
    int upload;
    public void Update(bool moving, bool focused, double now) {
        Changed = moving != Active;
        if (Changed && moving) Start = now;
        Active = moving;
        if (!moving || !focused || now-Start >= 8) { Restore(); return; }
        if (Boosting) return;
        priority = Application.backgroundLoadingPriority;
        upload = QualitySettings.asyncUploadTimeSlice;
        Boosting = true;
        if (priority < ThreadPriority.Normal) Application.backgroundLoadingPriority = ThreadPriority.Normal;
        if (upload < 6) QualitySettings.asyncUploadTimeSlice = 6;
    }
    public void Restore() {
        if (!Boosting) return;
        if (priority < ThreadPriority.Normal && Application.backgroundLoadingPriority == ThreadPriority.Normal)
            Application.backgroundLoadingPriority = priority;
        if (upload < 6 && QualitySettings.asyncUploadTimeSlice == 6)
            QualitySettings.asyncUploadTimeSlice = upload;
        Boosting = false;
    }
}
