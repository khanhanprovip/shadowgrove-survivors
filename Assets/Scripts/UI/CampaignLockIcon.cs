using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    // A geometric padlock stays sharp at card size and needs no font glyph.
    public sealed class CampaignLockIcon : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();var rect=rectTransform.rect;
            Vector2 Point(Vector2 p)=>new Vector2(rect.xMin+p.x*rect.width,rect.yMin+p.y*rect.height);
            void Quad(float x0,float y0,float x1,float y1,Color tint)
            {StageMinimapTopologyGraphic.AddQuad(mesh,Point(new Vector2(x0,y0)),Point(new Vector2(x1,y1)),tint);}
            void Polygon(List<Vector2> points,Color tint)
            {
                int start=mesh.currentVertCount;Vector2 center=Vector2.zero;foreach(var p in points)center+=p;center/=points.Count;
                void Vertex(Vector2 p){var v=UIVertex.simpleVert;v.position=Point(p);v.color=tint;mesh.AddVert(v);}
                Vertex(center);foreach(var p in points)Vertex(p);
                for(int i=0;i<points.Count;i++)mesh.AddTriangle(start,start+1+i,start+1+(i+1)%points.Count);
            }
            for(int i=0;i<16;i++)
            {
                float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;
                var c=new Vector2(.5f,.58f);
                Polygon(new List<Vector2>{c+new Vector2(Mathf.Cos(a)*.27f,Mathf.Sin(a)*.29f),c+new Vector2(Mathf.Cos(b)*.27f,Mathf.Sin(b)*.29f),c+new Vector2(Mathf.Cos(b)*.17f,Mathf.Sin(b)*.19f),c+new Vector2(Mathf.Cos(a)*.17f,Mathf.Sin(a)*.19f)},color);
            }
            Quad(.23f,.48f,.33f,.59f,color);Quad(.67f,.48f,.77f,.59f,color);
            Polygon(new List<Vector2>{new(.18f,.09f),new(.82f,.09f),new(.88f,.15f),new(.88f,.53f),new(.82f,.59f),new(.18f,.59f),new(.12f,.53f),new(.12f,.15f)},color);
            var key=new List<Vector2>();for(int i=0;i<16;i++){float a=i*Mathf.PI*2/16;key.Add(new Vector2(.5f+Mathf.Cos(a)*.065f,.37f+Mathf.Sin(a)*.065f));}
            Polygon(key,ForestUI.Dark);Quad(.475f,.22f,.525f,.37f,ForestUI.Dark);
        }
    }
}
