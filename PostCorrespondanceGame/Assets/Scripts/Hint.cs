using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class Hint : MonoBehaviour
{
    public GameObject solutionTiles;
    public void CheckSolution()
    {
        if (!GameObject.Find("Win Text").GetComponent<WinText>().isTextEnabled())
        {
            for (int i = 0; i < solutionTiles.transform.childCount - 1; i++)
            {
                Transform tile = solutionTiles.transform.GetChild(i).GetChild(0);
                if (tile.GetChild(3).GetComponent<TMP_Text>().text == "")
                {
                    tile.GetChild(6).GetComponent<Image>().enabled = true;
                }
                else
                {
                    if (int.Parse(tile.GetChild(3).GetComponent<TMP_Text>().text) == i + 1)
                    {
                        tile.GetChild(4).GetComponent<Image>().enabled = true;
                    }
                    else
                    {
                        tile.GetChild(5).GetComponent<Image>().enabled = true;
                    }
                }
            }
            ScoreManager.instance.reducePotentialScore();
        }
    }

    public static void ResetHint()
    {
        GameObject solutionTiles = GameObject.Find("Solution");
        for (int i = 0; i < solutionTiles.transform.childCount-1; i++)
        {
            Transform tile = solutionTiles.transform.GetChild(i).GetChild(0);
            tile.GetChild(4).GetComponent<Image>().enabled = false;
            tile.GetChild(5).GetComponent<Image>().enabled = false;
            tile.GetChild(6).GetComponent<Image>().enabled = false;
        }
    }
}
