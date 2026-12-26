using UnityEngine;
using System.Collections.Generic;

// Only game-tagged ambient emitters. Never traverse enemy or projectile trees.
public sealed class AmbientBudget {
    struct Entry { public ParticleSystem ps; public float original, applied; }
    readonly List<Entry> items=new List<Entry>();
    readonly List<ParticleSystem> found=new List<ParticleSystem>();
    float next;
    int last=-1;
    public int Count => items.Count;
    public void Restore() {
        foreach(var e in items) {
            if(!e.ps) continue;
            var em=e.ps.emission;
            if(Mathf.Approximately(em.rateOverTimeMultiplier,e.applied))
                em.rateOverTimeMultiplier=e.original;
        }
        items.Clear();
        last=-1;
    }
    public void Apply(int level) {
        if(level!=last) { Restore(); last=level; next=0; }
        if(Time.unscaledTime<next || EnvParticle.instances==null) return;
        next=Time.unscaledTime+1f;
        for(int i=items.Count-1;i>=0;i--) if(!items[i].ps) items.RemoveAt(i);
        foreach(var env in EnvParticle.instances) {
            if(!env || !env.gameObject.activeInHierarchy) continue;
            env.GetComponentsInChildren<ParticleSystem>(false, found);
            foreach(var ps in found) {
                if(!ps || !ps.main.loop) continue;
                bool known=false;
                foreach(var e in items) if(e.ps==ps) { known=true; break; }
                if(known) continue;
                var em=ps.emission;
                float rate=em.rateOverTimeMultiplier;
                if(!em.enabled || rate<=0) continue;
                float value=rate*(level==0?.55f:level==1?.35f:level==2?.20f:.10f);
                em.rateOverTimeMultiplier=value;
                items.Add(new Entry {ps=ps,original=rate,applied=value});
            }
            found.Clear();
        }
    }
}
