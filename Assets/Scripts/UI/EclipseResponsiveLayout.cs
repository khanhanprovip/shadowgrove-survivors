using System.Collections.Generic;
using RGame.RoguelikeKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    // Fit cells to the actual Canvas/viewport width, including windowed 16:10.
    [DefaultExecutionOrder(100)]
    public sealed class EclipseAdaptiveGrid : MonoBehaviour
    {
        public int Columns=3;
        public float RowHeight=180;
        public ScrollRect Scroll;
        GridLayoutGroup grid;
        RectTransform rect;
        void LateUpdate()
        {
            if(grid==null)grid=GetComponent<GridLayoutGroup>();
            if(rect==null)rect=(RectTransform)transform;
            if(grid==null||rect.rect.width<=0)return;
            float available=Scroll!=null&&Scroll.viewport!=null?Scroll.viewport.rect.width:rect.rect.width;
            if(Scroll!=null&&Scroll.content!=null)
                foreach(var item in Scroll.content.GetComponentsInChildren<LevelItem>())
                    if(item.transform.parent!=transform)item.transform.SetParent(transform,false);
            float width=(available-grid.padding.horizontal-grid.spacing.x*(Columns-1))/Columns;
            var size=new Vector2(Mathf.Max(1,width),RowHeight);
            if(Vector2.Distance(grid.cellSize,size)>.1f){grid.cellSize=size;LayoutRebuilder.MarkLayoutForRebuild(rect);}
            if(Scroll!=null&&Scroll.content!=null)
            {
                var position=Scroll.content.anchoredPosition;
                if(Mathf.Abs(position.x)>.01f)Scroll.content.anchoredPosition=new Vector2(0,position.y);
            }
        }
    }

    public sealed class EclipseRankView : MonoBehaviour
    {
        public PowerUpAttributeUpgrade Item;
        readonly List<Image> pips=new();
        RectTransform bar;
        TMP_Text counter;
        public void Initialize(PowerUpAttributeUpgrade item)
        {
            Item=item;
            if(counter!=null)return;
            var group=new GameObject("Eclipse_Ranks",typeof(RectTransform));group.transform.SetParent(transform,false);
            bar=(RectTransform)group.transform;ForestUI.Place(bar,.32f,.10f,.72f,.33f);
            counter=ForestUI.Label(transform,"Eclipse_RankCount","","",18,.75f,.10f,.94f,.33f,TextAlignmentOptions.MidlineRight,ForestUI.Muted);
            counter.GetComponent<ForestText>().enabled=false;
            for(int i=0;i<Item.MaximumLevel;i++)pips.Add(ForestUI.Picture(bar,"Rank"+i,null,0,0,1,1));
        }
        void LateUpdate()
        {
            if(Item==null||counter==null)return;
            int level=Mathf.Clamp(Item.CurrentLevel,0,Item.MaximumLevel);
            counter.text=level+" / "+Item.MaximumLevel;
            counter.color=level==Item.MaximumLevel?ForestUI.Gold:ForestUI.Muted;
            float width=Mathf.Min(18,(bar.rect.width-4*(pips.Count-1))/Mathf.Max(1,pips.Count));
            for(int i=0;i<pips.Count;i++)
            {
                var pip=pips[i];var rt=pip.rectTransform;
                rt.anchorMin=rt.anchorMax=new Vector2(0,.5f);rt.pivot=Vector2.one*.5f;
                rt.sizeDelta=new Vector2(Mathf.Max(2,width),8);rt.anchoredPosition=new Vector2(width*.5f+i*(width+4),0);
                pip.color=i<level?ForestUI.Gold:ForestUI.Line;
            }
        }
    }
}
