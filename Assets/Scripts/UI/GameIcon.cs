using UnityEngine;
using UnityEngine.UI;

// Vector UI icons: consistent rounded strokes at every canvas scale.
public class GameIcon : MaskableGraphic
{
    public enum Symbol { SoundOn, SoundOff, Shuffle, Bomb, Restart, Trophy, Play, Rotate, Spark }
    [SerializeField] private Symbol symbol;
    public Symbol Kind { get=>symbol; set {symbol=value;SetVerticesDirty();} }
    private VertexHelper mesh;
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();mesh=vh;
        switch(symbol)
        {
            case Symbol.SoundOn: case Symbol.SoundOff:
                Poly(new[]{new Vector2(16,39),new Vector2(31,39),new Vector2(49,23),new Vector2(49,77),new Vector2(31,61),new Vector2(16,61)});
                if(symbol==Symbol.SoundOn){Arc(47,50,20,-55,55,5);Arc(47,50,34,-55,55,5);}
                else{Line(64,38,83,62,6);Line(64,62,83,38,6);}break;
            case Symbol.Shuffle:
                Path(6,new Vector2(15,27),new Vector2(31,27),new Vector2(67,73),new Vector2(85,73));
                Path(6,new Vector2(15,73),new Vector2(31,73),new Vector2(42,59));
                Path(6,new Vector2(58,40),new Vector2(67,27),new Vector2(85,27));
                Path(6,new Vector2(75,17),new Vector2(85,27),new Vector2(75,37));
                Path(6,new Vector2(75,63),new Vector2(85,73),new Vector2(75,83));break;
            case Symbol.Bomb:
                Disk(44,43,28);Line(60,66,66,75,10);
                Path(5,new Vector2(66,75),new Vector2(75,86),new Vector2(84,85));
                Line(83,94,83,99,3);Line(92,85,98,85,3);Line(91,93,95,97,3);
                break;
            case Symbol.Restart:
                Arc(50,48,29,-135,155,6);Path(6,new Vector2(16,72),new Vector2(23,86),new Vector2(37,78));break;
            case Symbol.Trophy:
                Path(6,new Vector2(30,82),new Vector2(70,82),new Vector2(68,52),new Vector2(60,41),new Vector2(50,36),new Vector2(40,41),new Vector2(32,52),new Vector2(30,82));
                Path(5,new Vector2(30,74),new Vector2(17,74),new Vector2(18,59),new Vector2(24,52),new Vector2(32,51));
                Path(5,new Vector2(70,74),new Vector2(83,74),new Vector2(82,59),new Vector2(76,52),new Vector2(68,51));
                Line(50,36,50,20,6);Line(34,16,66,16,6);break;
            case Symbol.Play: Poly(new[]{new Vector2(32,19),new Vector2(79,50),new Vector2(32,81)});break;
            case Symbol.Rotate:
                Arc(50,50,31,-125,135,5);Path(5,new Vector2(17,73),new Vector2(27,85),new Vector2(40,77));
                Path(5,new Vector2(40,36),new Vector2(62,36),new Vector2(62,59),new Vector2(40,59),new Vector2(40,36));break;
            case Symbol.Spark:
                Poly(new[]{new Vector2(52,94),new Vector2(28,49),new Vector2(47,49),new Vector2(39,9),new Vector2(76,59),new Vector2(55,59)});break;
        }
    }
    private Vector2 P(Vector2 p)
    {
        var r=GetPixelAdjustedRect();float side=Mathf.Min(r.width,r.height);
        return r.center+(p-Vector2.one*50)*(side/100);
    }
    private void Poly(Vector2[] points)
    {
        int start=mesh.currentVertCount;
        foreach(var p in points)mesh.AddVert(P(p),color,Vector2.zero);
        for(int i=1;i<points.Length-1;i++)mesh.AddTriangle(start,start+i,start+i+1);
    }
    private void Disk(float x,float y,float radius)
    {
        const int steps=24;int start=mesh.currentVertCount;mesh.AddVert(P(new Vector2(x,y)),color,Vector2.zero);
        for(int i=0;i<=steps;i++){float a=i*2*Mathf.PI/steps;mesh.AddVert(P(new Vector2(x+Mathf.Cos(a)*radius,y+Mathf.Sin(a)*radius)),color,Vector2.zero);}
        for(int i=0;i<steps;i++)mesh.AddTriangle(start,start+i+1,start+i+2);
    }
    private void Line(float x,float y,float xx,float yy,float width)
    {
        var a=new Vector2(x,y);var b=new Vector2(xx,yy);var d=(b-a).normalized;var n=new Vector2(-d.y,d.x)*width/2;
        Poly(new[]{a+n,b+n,b-n,a-n});Disk(x,y,width/2);Disk(xx,yy,width/2);
    }
    private void Path(float width,params Vector2[] points){for(int i=1;i<points.Length;i++)Line(points[i-1].x,points[i-1].y,points[i].x,points[i].y,width);}
    private void Arc(float x,float y,float radius,float from,float to,float width)
    {
        Vector2 previous=default;
        for(int i=0;i<=30;i++){float a=Mathf.Lerp(from,to,i/30f)*Mathf.Deg2Rad;var p=new Vector2(x+Mathf.Cos(a)*radius,y+Mathf.Sin(a)*radius);if(i>0)Line(previous.x,previous.y,p.x,p.y,width);previous=p;}
    }
}
