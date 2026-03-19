using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WinText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<TMP_Text>().enabled = false;
    }

    public void EnableText()
    {
        GetComponent<TMP_Text>().enabled = true;
    }

    public void DisableText() 
    {
        GetComponent<TMP_Text>().enabled = false;
    }

    public bool isTextEnabled()
    {
        return GetComponent<TMP_Text>().isActiveAndEnabled;
    }
}
