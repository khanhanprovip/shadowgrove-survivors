using UnityEngine;
using UnityEngine.UI;

namespace DATN.UI
{
    // One layout owner for the three equal-height character selection cards.
    [DefaultExecutionOrder(110)]
    public sealed class OathHeroGrid : MonoBehaviour
    {
        RectTransform rect;
        GridLayoutGroup grid;
        void LateUpdate()
        {
            if(rect==null)rect=(RectTransform)transform;
            if(grid==null)grid=GetComponent<GridLayoutGroup>();
            if(grid==null||rect.rect.width<=0||rect.rect.height<=0)return;
            Vector2 size=new((rect.rect.width-grid.spacing.x*2-grid.padding.horizontal)/3,rect.rect.height-grid.padding.vertical);
            if(Vector2.Distance(grid.cellSize,size)>.1f){grid.cellSize=size;LayoutRebuilder.MarkLayoutForRebuild(rect);}
        }
    }
}
