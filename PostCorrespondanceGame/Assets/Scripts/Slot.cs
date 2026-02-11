using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class Slot : MonoBehaviour, IDropHandler
{
    public ScrollToEnd scroll;

    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount > 0)
        {
            Destroy(transform.GetChild(0).gameObject);
        }
        Transform slotHolder = transform.parent;
        

        if (DragHandler.dominoBeingDragged)
        {
            if (slotHolder.GetChild(slotHolder.childCount - 1) == transform)
            {
                Instantiate(transform.gameObject, transform.position, Quaternion.identity, GameObject.Find("Solution").transform);
                scroll.ScrollToNewSlot();
            }

            DragHandler.dominoBeingDragged.transform.SetParent(transform);
        }
    }
}
