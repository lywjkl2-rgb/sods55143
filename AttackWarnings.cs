using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class AttackWarnings : IDisposable {
    static AttackWarnings active;
    readonly Harmony hooks=new Harmony("local.dream30.warnings");
    readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
    readonly List<Component> tracked=new List<Component>(32);
    readonly int tint=Shader.PropertyToID("_Color"), alpha=Shader.PropertyToID("_Alpha");
    GameObject root;
    WarningGraphic view;
    public bool Enabled => enabled && !reported;
    bool enabled=true, reported;
    int seen;
    public void Start() {
        root=new GameObject("Dream30 warnings",typeof(RectTransform),typeof(Canvas));
        UnityEngine.Object.DontDestroyOnLoad(root);
        var canvas=root.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=1;
        var child=new GameObject("Cast progress",typeof(RectTransform),typeof(CanvasRenderer));
        child.transform.SetParent(root.transform,false);
        view=child.AddComponent<WarningGraphic>();
        view.raycastTarget=false;
        var rt=view.rectTransform;
        rt.anchorMin=rt.pivot=Vector2.zero;
        rt.anchorMax=Vector2.one;
        rt.offsetMin=rt.offsetMax=Vector2.zero;
        hooks.Patch(AccessTools.Method(typeof(ArcTelegraphController),"UpdateProperties"),
            postfix:new HarmonyMethod(typeof(AttackWarnings),nameof(Arc)));
        hooks.Patch(AccessTools.Method(typeof(BoxTelegraphController),"UpdateProperties"),
            postfix:new HarmonyMethod(typeof(AttackWarnings),nameof(Box)));
        active=this;
        Debug.Log("[Dream30] warnings ready (F8)");
    }
    static void Arc(ArcTelegraphController __instance) { active?.Capture(__instance); }
    static void Box(BoxTelegraphController __instance) { active?.Capture(__instance); }
    static bool Playing(Component c) {
        return c is ArcTelegraphController a ? a.isPlaying : ((BoxTelegraphController)c).isPlaying;
    }
    static Entity Enemy(Component c) {
        var fx=c.GetComponentInParent<FxCastTelegraph>();
        if(!fx || !fx.isActiveAndEnabled) return null;
        var e=fx.castInfo.caster;
        var player=DewPlayer.local;
        if(!player || !e || !e.isAlive || !e.Visual || e.Visual.isRendererOff) return null;
        return player.GetTeamRelation(e)==TeamRelation.Enemy ? e : null;
    }
    void Capture(Component c) {
        if(!enabled) return;
        try {
            if(!c || !((Behaviour)c).isActiveAndEnabled || !Playing(c) || !Enemy(c)) return;
            if(!tracked.Contains(c) && tracked.Count<96) {
                tracked.Add(c);
                if(++seen==1) Debug.Log("[Dream30] first enemy warning detected");
            }
            if(c is ArcTelegraphController a) {
                Border(a.maxBorder,new Color(1,.21f,.04f,.88f));
                Border(a.fillBorder,new Color(1,.76f,.10f,.92f));
                Border(a.whiteBorder,new Color(1,1,.89f,Mathf.Lerp(.32f,.96f,a.value)));
            } else {
                var b=(BoxTelegraphController)c;
                Brighten(b.whites,.46f+.45f*b.value);
                Brighten(b.reds,.40f+.32f*b.value);
            }
        } catch(Exception ex) { Fail(ex); }
    }
    void Border(Renderer r,Color color) {
        if(!r || !r.enabled) return;
        r.GetPropertyBlock(block);
        block.SetColor(tint,color);
        r.SetPropertyBlock(block);
    }
    void Brighten(SpriteRenderer[] sprites,float floor) {
        if(sprites==null) return;
        foreach(var r in sprites) {
            if(!r || !r.enabled) continue;
            r.GetPropertyBlock(block);
            block.SetFloat(alpha,Mathf.Max(floor,block.GetFloat(alpha)));
            r.SetPropertyBlock(block);
        }
    }
    public void Draw(bool suppressed) {
        if(reported) return;
        try {
            if(Keyboard.current!=null && Keyboard.current.f8Key.wasPressedThisFrame) {
                enabled=!enabled;
                Debug.Log("[Dream30] warnings="+enabled);
            }
            var layout=view.layout;
            bool had=layout.Count>0;
            layout.Clear();
            var cam=tracked.Count>0 && !suppressed && enabled ? Dew.mainCamera : null;
            view.unit=Mathf.Clamp(Screen.height/1080f,.85f,2f);
            float height=Screen.height/view.unit;
            for(int i=tracked.Count-1;i>=0;i--) {
                var c=tracked[i];
                if(!enabled || !c || !((Behaviour)c).isActiveAndEnabled || !Playing(c)) {tracked.RemoveAt(i);continue;}
                if(!cam) continue;
                var e=Enemy(c);
                if(!e) continue;
                Vector3 p=cam.WorldToScreenPoint(e.Visual.GetAbovePosition());
                if(p.z<=0) continue;
                float progress=c is ArcTelegraphController a ? a.value : ((BoxTelegraphController)c).value;
                layout.Offer(e.GetInstanceID(),p.x/view.unit,p.y/view.unit,progress,Screen.width/view.unit,height);
            }
            layout.Arrange(height);
            if(had || layout.Count>0) view.SetVerticesDirty();
        } catch(Exception ex) { Fail(ex); }
    }
    void Fail(Exception ex) {
        enabled=false; reported=true;
        if(root) root.SetActive(false);
        Debug.LogWarning("[Dream30] warnings disabled: "+ex);
    }
    public void Dispose() {
        if(active==this) active=null;
        if(root) UnityEngine.Object.Destroy(root);
        try { hooks.UnpatchAll("local.dream30.warnings"); }
        catch(Exception ex) { Debug.LogWarning("[Dream30] warning cleanup: "+ex); }
    }
}
