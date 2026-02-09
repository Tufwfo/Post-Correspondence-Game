using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static GameObject dominoBeingDragged;
    public GameObject tempParent; 
    Vector3 startPosition;
    Transform startParent;

    public void OnBeginDrag(PointerEventData eventData)
    {
        dominoBeingDragged = gameObject;
        startPosition = transform.position;
        startParent = transform.parent;
        GetComponent<CanvasGroup>().blocksRaycasts = false;
        dominoBeingDragged.transform.SetParent(tempParent.transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = new Vector3(eventData.position.x, eventData.position.y, 10);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dominoBeingDragged.transform.parent == tempParent)
        {
            transform.position = startPosition;
        }
        transform.position = startPosition;
        dominoBeingDragged = null;
        GetComponent<CanvasGroup>().blocksRaycasts = true;
    }
}
