using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickHandler : MonoBehaviour, IPointerClickHandler
{
    public GameObject slot;
    private Transform slotHolder;

    public void Start()
    {
        slotHolder = GameObject.Find("Solution").transform;

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (transform.parent.name == "Tiles")
        {
            slot = slotHolder.GetChild(slotHolder.childCount - 1).gameObject;
            slot.GetComponent<Slot>().CreateSlot();
            Transform newTile = Instantiate(transform.GetChild(0), transform.position, Quaternion.identity, slot.transform);
            newTile.GetComponent<CanvasGroup>().blocksRaycasts = false;
            SolutionChecker.AddDomino(transform.GetChild(0).transform.GetChild(1).GetComponent<TMP_Text>().text,
                        transform.GetChild(0).transform.GetChild(2).GetComponent<TMP_Text>().text);
            GameObject.Find("SolutionHandler").GetComponent<SolutionChecker>().NewCheckSolution();
        }
    }
}
