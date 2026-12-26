using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class Dream30 : ModBehaviour {
    readonly Governor governor = new Governor();
    int oldFps, oldSync, cap, last=-1;
    UniversalRenderPipelineAsset asset;
    float original, applied;
    GraphicsManager manager;
    Quality3Levels? previous, written;
    float seconds;
    int count, over40;
    void Awake() {
        oldFps=Application.targetFrameRate;
        oldSync=QualitySettings.vSyncCount;
        Limit();
        Debug.Log("[Dream30] active");
    }
    void Limit() {
        cap=Application.isFocused ? 30 : 15;
        if(QualitySettings.vSyncCount!=0) QualitySettings.vSyncCount=0;
        if(Application.targetFrameRate!=cap) Application.targetFrameRate=cap;
    }
    void RestoreScale() {
        if(asset && Mathf.Approximately(asset.renderScale,applied)) asset.renderScale=original;
        asset=null;
    }
    void RestoreEffects() {
        if(manager && manager.effectQualityOverride==written) manager.effectQualityOverride=previous;
        manager=null;
    }
    void LateUpdate() {
        Limit();
        if(!Application.isFocused || Time.timeScale==0) { governor.ResetWindow(); return; }
        var settings=DewSave.platformSettings?.graphics;
        if(settings==null) return;
        float dt=Time.unscaledDeltaTime;
        governor.Tick(dt);
        seconds+=dt;
        count++;
        if(dt>.040f) over40++;
        if(seconds>=60f) {
            Debug.Log("[Dream30] fps="+(count/seconds).ToString("F1")+" over40ms="+over40+"/"+count);
            seconds=0; count=over40=0;
        }
        int level=governor.Level;
        var next=GraphicsManager.softInstance;
        if(next!=manager) {
            RestoreEffects();
            manager=next;
            if(manager) previous=written=manager.effectQualityOverride;
        }
        if(manager && manager.effectQualityOverride==written && !previous.HasValue) {
            var desired=level==0 ? Quality3Levels.Medium : Quality3Levels.Low;
            written=settings.particleEffectQuality<desired ? settings.particleEffectQuality : desired;
            manager.effectQualityOverride=written;
        }
        // Avoid stacking two resolution controllers.
        var pipeline=settings.enableDynamicResolution ? null : GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if(asset!=pipeline) {
            RestoreScale();
            asset=pipeline;
            if(asset) original=applied=asset.renderScale;
        }
        if(asset && Mathf.Approximately(asset.renderScale,applied)) {
            float scale=Mathf.Min(original,level==0?.90f:level==1?.82f:.75f);
            if(!Mathf.Approximately(scale,applied)) asset.renderScale=applied=scale;
        }
        if(level!=last) {
            last=level;
            Debug.Log("[Dream30] level="+level+" scale="+(asset?applied.ToString("F2"):"game"));
        }
    }
    void OnDestroy() {
        RestoreEffects();
        RestoreScale();
        if(Application.targetFrameRate==cap) Application.targetFrameRate=oldFps;
        if(QualitySettings.vSyncCount==0) QualitySettings.vSyncCount=oldSync;
    }
}

