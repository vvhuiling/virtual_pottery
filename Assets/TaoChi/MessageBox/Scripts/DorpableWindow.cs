using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DorpableWindow : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Texture2D HoverCurser = null;
    [SerializeField]
    private RectTransform TargetWindow = null;
    [SerializeField]
    private RectTransform Parent = null;

    private Vector2 offset = Vector2.zero;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Parent, eventData.position, eventData.enterEventCamera, out Vector2 pos))
        {
            offset = (Vector2)TargetWindow.localPosition - pos;
            //GetComponent<Image>().raycastTarget = false;
        }
    }

    private Bounds GetBounds()
    {
        Vector3[] points = new Vector3[4];
        TargetWindow.GetWorldCorners(points);

        Vector3 min = Parent.InverseTransformPoint(points[0]);
        Vector3 max = Parent.InverseTransformPoint(points[2]);
        Bounds bounds = new Bounds(( min + max ) / 2f, max - min );
        return bounds;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 correction = Vector2.zero;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Parent, eventData.position, eventData.pressEventCamera, out Vector2 pos))
        {
            TargetWindow.localPosition = offset + pos;

            Bounds bounds = GetBounds();
            if (bounds.min.x < Parent.rect.xMin)
                correction.x += Parent.rect.xMin - bounds.min.x;
            else if (bounds.max.x > Parent.rect.xMax)
                correction.x += Parent.rect.xMax - bounds.max.x;

            if (bounds.min.y < Parent.rect.yMin)
                correction.y += Parent.rect.yMin - bounds.min.y;
            else if (bounds.max.y > Parent.rect.yMax)
                correction.y += Parent.rect.yMax - bounds.max.y;

            TargetWindow.localPosition += (Vector3)correction;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if( HoverCurser != null )
            Cursor.SetCursor(HoverCurser, Vector2.zero, CursorMode.Auto);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if( HoverCurser != null )
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
