using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Slot : MonoBehaviour, IDropHandler
{
    public ScrollRect scrollRect;
    public Slot newSlot;
    private Transform slotHolder;

    public void OnDrop(PointerEventData eventData)
    {
        if (transform.parent.name == "Solution") {
            if (DragHandler.dominoBeingDragged)
            {
                if (transform.childCount > 0)
                {
                    Destroy(transform.GetChild(0).gameObject);
                }
                slotHolder = transform.parent;

                if (slotHolder.GetChild(slotHolder.childCount - 1) == transform)
                {
                    CreateSlot();                    
                }

                DragHandler.dominoBeingDragged.transform.SetParent(transform);
            }
        }
    }

    public void CreateSlot()
    {
        Instantiate(newSlot, transform.position, Quaternion.identity, GameObject.Find("Solution").transform);
        Canvas.ForceUpdateCanvases();
        scrollRect.horizontalNormalizedPosition = 1;
        Canvas.ForceUpdateCanvases();
    }
}
