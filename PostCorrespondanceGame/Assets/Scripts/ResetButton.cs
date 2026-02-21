using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetButton : MonoBehaviour
{
    public GameObject slotHolder;

    public void resetBoard()
    {
        for(int i = slotHolder.transform.childCount - 2; i > -1; i--)
        {
            Destroy(slotHolder.transform.GetChild(i).gameObject);
        }
        SolutionChecker.Reset();
    }
}
