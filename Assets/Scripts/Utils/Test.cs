using UnityEngine;
using UnityEngine.EventSystems;

public class Test : MonoBehaviour,
    IPointerDownHandler,
    IBeginDragHandler,
    IDragHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("DOWN");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("BEGIN");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("DRAG");
    }
}