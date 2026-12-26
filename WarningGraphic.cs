using UnityEngine;
using UnityEngine.UI;

// One non-interactive overlay mesh for the whole crowd.
public sealed class WarningGraphic : Graphic {
    public readonly WarningLayout layout=new WarningLayout();
    public float unit;
    static readonly Color32 ink=new Color32(28,11,33,243);
    static readonly Color32 amber=new Color32(255,202,60,255);
    static readonly Color32 coral=new Color32(255,73,49,255);
    void Quad(VertexHelper h,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color32 color) {
        int n=h.currentVertCount;
        h.AddVert(a*unit,color,Vector2.zero); h.AddVert(b*unit,color,Vector2.zero);
        h.AddVert(c*unit,color,Vector2.zero); h.AddVert(d*unit,color,Vector2.zero);
        h.AddTriangle(n,n+1,n+2); h.AddTriangle(n,n+2,n+3);
    }
    void Rect(VertexHelper h,float x,float y,float w,float height,Color32 c) {
        Quad(h,new Vector2(x,y),new Vector2(x,y+height),new Vector2(x+w,y+height),new Vector2(x+w,y),c);
    }
    void Diamond(VertexHelper h,float x,float y,float r,Color32 c) {
        Quad(h,new Vector2(x-r,y),new Vector2(x,y+r),new Vector2(x+r,y),new Vector2(x,y-r),c);
    }
    protected override void OnPopulateMesh(VertexHelper h) {
        h.Clear();
        for(int i=0;i<layout.Count;i++) {
            var m=layout.marks[i];
            Rect(h,m.x-1.5f,m.head,3,m.y-m.head,ink);
            Rect(h,m.x-.6f,m.head,1.2f,m.y-m.head,amber);
        }
        for(int i=0;i<layout.Count;i++) {
            var m=layout.marks[i]; float x=m.x,y=m.y;
            bool late=m.progress>=.75f;
            Diamond(h,x,y+2,14,ink);
            Diamond(h,x,y+2,11,late?coral:amber);
            Color32 glyph=late?new Color32(255,255,255,255):ink;
            Rect(h,x-1.5f,y+1,3,7,glyph); Rect(h,x-1.5f,y-4,3,3,glyph);
            Rect(h,x-16,y-15,32,6,ink);
            Rect(h,x-14,y-13,28*m.progress,2,late?coral:amber);
        }
    }
}
