using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraDragZone : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public bool IsDragging { get; private set; }
    public float DragDeltaX { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        DragDeltaX = eventData.delta.x;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsDragging = false;
        DragDeltaX = 0f;
    }
    
}
