using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static GameObject dominoBeingDragged;
    public static GameObject originalDomino;
    public static bool deleteOriginal = false;
    private GameObject duplicateDomino;
    private GameObject tempParent; 
    Vector3 startPosition;
    Transform startParent;

    public void OnBeginDrag(PointerEventData eventData)
    {
        dominoBeingDragged = gameObject;
        originalDomino = transform.parent.gameObject;
        startPosition = transform.position;
        startParent = transform.parent;
        duplicateDomino = Instantiate(dominoBeingDragged, transform.position, Quaternion.identity, GameObject.Find("Canvas").transform);
        duplicateDomino.GetComponent<CanvasGroup>().blocksRaycasts = false;
        
        tempParent = GameObject.Find("DraggedObjectParent"); //keeps domino rendered above everything while dragging
        duplicateDomino.transform.SetParent(tempParent.transform);
        dominoBeingDragged = duplicateDomino;
        dominoBeingDragged.transform.localScale = new Vector3(1, 1.5f, 1);
    }

    public void OnDrag(PointerEventData eventData)
    {
        dominoBeingDragged.transform.position = new Vector3(eventData.position.x, eventData.position.y, 10);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dominoBeingDragged.transform.parent.name == "DraggedObjectParent")
        {
            Destroy(dominoBeingDragged);
        }
        if (deleteOriginal)
        {
            Destroy(originalDomino);
        }
        transform.position = startPosition;

        dominoBeingDragged = null;
        originalDomino = null;
        //GetComponent<CanvasGroup>().blocksRaycasts = true;
        deleteOriginal = false;
    }
}
