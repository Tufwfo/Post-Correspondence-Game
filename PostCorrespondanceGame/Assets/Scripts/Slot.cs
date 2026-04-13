using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Slot : MonoBehaviour, IDropHandler
{
    public ScrollRect scrollRect;
    public Slot newSlot;
    private Transform slotHolder;
    private List<string> topSolutionSplits;
    private List<string> bottomSolutionSplits;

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
                    SolutionChecker.AddDomino(DragHandler.dominoBeingDragged.transform.GetChild(1).GetComponent<TMP_Text>().text,
                                              DragHandler.dominoBeingDragged.transform.GetChild(2).GetComponent<TMP_Text>().text);
                }
                else
                {
                    SolutionChecker.InsertDomino(transform.GetSiblingIndex(),
                        DragHandler.dominoBeingDragged.transform.GetChild(1).GetComponent<TMP_Text>().text,
                        DragHandler.dominoBeingDragged.transform.GetChild(2).GetComponent<TMP_Text>().text);
                }

                DragHandler.dominoBeingDragged.transform.SetParent(transform);

                GameObject.Find("SolutionHandler").GetComponent<SolutionChecker>().NewCheckSolution();
            }
        }
        else if (transform.parent.name == "Tiles")
        {
            if (DragHandler.dominoBeingDragged)
            {
                //DragHandler.originalDomino.GetComponent<CanvasGroup>().blocksRaycasts = true;
                if(DragHandler.originalDomino.transform.GetSiblingIndex() > transform.GetSiblingIndex())
                {
                    Instantiate(DragHandler.originalDomino, DragHandler.originalDomino.transform.parent).transform.SetSiblingIndex(transform.GetSiblingIndex());
                }
                else
                {
                    Instantiate(DragHandler.originalDomino, DragHandler.originalDomino.transform.parent).transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
                }
                DragHandler.deleteOriginal = true;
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
