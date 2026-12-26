using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class Dream30 : ModBehaviour {
    readonly Governor governor = new Governor();
    int oldFps, oldSync, cap, last=-1;
    readonly FramePacing pacing=new FramePacing();
    ModeNotice notice;
    double deviation;
    int lastSync=-1;
    UniversalRenderPipelineAsset asset;
    float original, applied, shadows, shadowSet, worst;
    readonly AmbientBudget ambient=new AmbientBudget();
    string Region() {
        var zm=ZoneManager.softInstance;
        return zm && zm.currentZone ? zm.currentZone.name : "menu";
    }
    GraphicsManager manager;
    Quality3Levels? previous, written;
    float seconds;
    int count, over40;
    AttackWarnings warnings;
    void Awake() {
        oldFps=Application.targetFrameRate;
        oldSync=QualitySettings.vSyncCount;
        notice=gameObject.AddComponent<ModeNotice>();
        notice.enabled=false;
        Limit();
        Debug.Log("[Dream30] 1.4 active");
        try {
            warnings=new AttackWarnings();
            warnings.Start();
        } catch(System.Exception ex) {
            Debug.LogWarning("[Dream30] warning setup skipped: "+ex);
            warnings?.Dispose();
            warnings=null;
        }
    }
    void Limit(bool toggle=false) {
        double hz=Screen.currentResolution.refreshRateRatio.value;
        if(toggle) pacing.Toggle();
        pacing.Step(Application.isFocused,hz,Time.unscaledDeltaTime);
        cap=pacing.Cap;
        if(Application.targetFrameRate!=cap) Application.targetFrameRate=cap;
        if(QualitySettings.vSyncCount!=pacing.Sync) QualitySettings.vSyncCount=pacing.Sync;
        if(lastSync!=pacing.Sync || toggle) {
            ClearSample();
            lastSync=pacing.Sync;
            Debug.Log("[Dream30] hz="+hz.ToString("F3")+" sync="+lastSync+" cap="+cap+" fallback="+pacing.Rejected);
            if(toggle || pacing.Rejected)
                notice.Show(lastSync>0 ? "F9   |   30 FPS   •   VSync x"+lastSync :
                    pacing.Auto ? "F9   |   30 FPS   •   Timer (fallback)" : "F9   |   30 FPS   •   Timer");
        }
    }
    void RestoreScale() {
        if(asset && Mathf.Approximately(asset.renderScale,applied)) asset.renderScale=original;
        if(asset && Mathf.Approximately(asset.shadowDistance,shadowSet)) asset.shadowDistance=shadows;
        asset=null;
    }
    void RestoreEffects() {
        if(manager && manager.effectQualityOverride==written) manager.effectQualityOverride=previous;
        manager=null;
    }
    readonly TransitionBudget transition = new TransitionBudget();
    void ClearSample() {
        governor.ResetWindow();
        deviation=0;
        seconds=worst=0;
        count=over40=0;
    }
    void LateUpdate() {
        var kb=UnityEngine.InputSystem.Keyboard.current;
        Limit(Application.isFocused && kb!=null && kb.f9Key.wasPressedThisFrame);
        var zone=ZoneManager.softInstance;
        double now=Time.realtimeSinceStartupAsDouble;
        transition.Update(zone && zone.isInAnyTransition,Application.isFocused,now);
        bool visible=warnings!=null && warnings.Enabled;
        warnings?.Draw(transition.Active || !Application.isFocused || Time.timeScale==0);
        if(warnings!=null && visible!=warnings.Enabled)
            notice.Show("F8   |   Attack warnings   "+(warnings.Enabled?"ON":"OFF"));
        if(transition.Changed) {
            ClearSample();
            if(transition.Active) governor.EnterRoom();
            else Debug.Log("[Dream30] transitionMs="+((now-transition.Start)*1000).ToString("F0")+" zone="+Region());
        }
        if(!Application.isFocused || (!transition.Active && Time.timeScale==0)) { ClearSample(); return; }
        var settings=DewSave.platformSettings?.graphics;
        if(settings==null) return;
        if(!transition.Active && !transition.Changed) Sample();
        ApplyGraphics(settings);
    }
    void Sample() {
        float dt=Time.unscaledDeltaTime;
        governor.Tick(dt);
        deviation+=System.Math.Abs(dt*1000.0-1000.0/30);
        seconds+=dt;
        count++;
        if(dt>.040f) over40++;
        worst=Mathf.Max(worst,dt);
        if(seconds>=5f) {
            Debug.Log("[Dream30] fps="+(count/seconds).ToString("F1")+" over40ms="+over40+"/"+count+" maxMs="+(worst*1000).ToString("F0")+" zone="+Region()+" level="+governor.Level+" ambient="+ambient.Count+" sync="+pacing.Sync+" meanAbsMs="+(deviation/count).ToString("F2"));
            deviation=0;
            worst=0;
            seconds=0; count=over40=0;
        }
    }
    void ApplyGraphics(DewGraphicsSettings settings) {
        int level=governor.Level;
        var next=GraphicsManager.softInstance;
        if(next!=manager) {
            RestoreEffects();
            manager=next;
            if(manager) previous=written=manager.effectQualityOverride;
        }
        if(manager && manager.effectQualityOverride==written && !previous.HasValue) {
            var desired=Quality3Levels.Low;
            written=settings.particleEffectQuality<desired ? settings.particleEffectQuality : desired;
            manager.effectQualityOverride=written;
        }
        // Avoid stacking two resolution controllers.
        if(!transition.Active) ambient.Apply(level);
        var pipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if(asset!=pipeline) {
            RestoreScale();
            asset=pipeline;
            if(asset) { original=applied=asset.renderScale; shadows=shadowSet=asset.shadowDistance; }
        }
        if(asset && Mathf.Approximately(asset.renderScale,applied)) {
            float scale=settings.enableDynamicResolution ? original : Mathf.Min(original,governor.Scale);
            if(!Mathf.Approximately(scale,applied)) asset.renderScale=applied=scale;
        }
        if(asset && Mathf.Approximately(asset.shadowDistance,shadowSet)) {
            float distance=shadows*governor.Shadow;
            if(!Mathf.Approximately(distance,shadowSet)) asset.shadowDistance=shadowSet=distance;
        }
        if(level!=last) {
            last=level;
            Debug.Log("[Dream30] level="+level+" scale="+(asset && !settings.enableDynamicResolution?applied.ToString("F2"):"game"));
        }
    }
    void OnDestroy() {
        if(notice) Destroy(notice);
        warnings?.Dispose();
        transition.Restore();
        ambient.Restore();
        RestoreEffects();
        RestoreScale();
        if(Application.targetFrameRate==cap) Application.targetFrameRate=oldFps;
        if(QualitySettings.vSyncCount==pacing.Sync) QualitySettings.vSyncCount=oldSync;
    }
}
