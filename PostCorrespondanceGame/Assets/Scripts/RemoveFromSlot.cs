using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class RemoveFromSlot : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (transform.childCount > 0)
        {
            SolutionChecker.RemoveDomino(transform.GetSiblingIndex());
            Destroy(transform.gameObject);
            Hint.ResetHint();
        }
        GameObject.Find("SolutionHandler").GetComponent<SolutionChecker>().NewCheckSolution();
    }
}
