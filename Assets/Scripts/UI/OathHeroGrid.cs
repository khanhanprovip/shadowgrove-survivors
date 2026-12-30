using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    // The content grows by rows; adding heroes never shrinks the existing cards.
    [DefaultExecutionOrder(110)]
    public sealed class OathHeroGrid : MonoBehaviour
    {
        RectTransform rect;
        GridLayoutGroup grid;
        public int Columns=2;
        public float RowHeight=210;
        public ScrollRect Scroll;
        void LateUpdate()
        {
            if(rect==null)rect=(RectTransform)transform;
            if(grid==null)grid=GetComponent<GridLayoutGroup>();
            if(grid==null)return;
            float width=Scroll!=null&&Scroll.viewport!=null?Scroll.viewport.rect.width:rect.rect.width;
            if(width<=0)return;
            Vector2 size=new((width-grid.spacing.x*(Columns-1)-grid.padding.horizontal)/Columns,RowHeight);
            if(Vector2.Distance(grid.cellSize,size)>.1f){grid.cellSize=size;LayoutRebuilder.MarkLayoutForRebuild(rect);}
        }
    }
}
