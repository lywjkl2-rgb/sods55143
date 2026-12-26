using System;

// Screen coordinates in logical pixels. Prefer the nearest free row above each head.
public sealed class WarningLayout {
    public const int Limit=12;
    public struct Mark {
        public int id;
        public float x, y, head, progress;
    }
    public readonly Mark[] marks=new Mark[Limit];
    public int Count { get; private set; }
    public void Clear() { Count=0; }
    public void Offer(int id,float x,float y,float progress,float width,float height) {
        if(!(progress>0 && progress<=1 && x>=18 && x<=width-18 && y>0 && y<height-16)) return;
        int slot=Count;
        for(int i=0;i<Count;i++) if(marks[i].id==id) { slot=i; break; }
        if(slot==Count && Count==Limit) {
            slot=0;
            for(int i=1;i<Count;i++) if(marks[i].progress<marks[slot].progress) slot=i;
            if(marks[slot].progress>=progress) return;
        }
        if(slot<Count && marks[slot].id==id && marks[slot].progress>=progress) return;
        if(slot==Count) Count++;
        marks[slot]=new Mark {id=id,x=x,head=y,progress=progress};
    }
    static bool Later(Mark a,Mark b) {
        bool lateA=a.progress>=.75f, lateB=b.progress>=.75f;
        return lateA!=lateB ? lateB : a.id>b.id;
    }
    public void Arrange(float height) {
        // Prioritize late warnings in tight crowds, keeping stable lanes within each band.
        for(int i=1;i<Count;i++) {
            var m=marks[i]; int j=i;
            while(j>0 && Later(marks[j-1],m)) { marks[j]=marks[j-1]; j--; }
            marks[j]=m;
        }
        int used=0;
        for(int i=0;i<Count;i++) {
            var m=marks[i];
            for(int row=0;row<4;row++) {
                m.y=m.head+24+row*33;
                if(m.y>height-16) break;
                bool free=true;
                for(int j=0;j<used;j++)
                    if(Math.Abs(marks[j].x-m.x)<36 && Math.Abs(marks[j].y-m.y)<32) {free=false;break;}
                if(free) {marks[used++]=m; break;}
            }
        }
        Count=used;
    }
}
