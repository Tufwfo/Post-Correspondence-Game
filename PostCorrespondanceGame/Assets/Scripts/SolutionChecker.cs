using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SolutionChecker : MonoBehaviour
{
    private static List<string> topSolutionSplits = new List<string>();
    private static List<string> bottomSolutionSplits = new List<string>();
    public GameObject solutionHolder;
    float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > 0.1f)
        {
            NewCheckSolution();
            timer = 0;
        }
    }
    public static void InsertDomino(int index, string topSplit, string bottomSplit)
    {
        /*print("insert");
        topSolutionSplits.RemoveAt(index);
        bottomSolutionSplits.RemoveAt(index);
        topSolutionSplits.Insert(index, topSplit);
        bottomSolutionSplits.Insert(index, bottomSplit);
        CheckSolution();*/
    }

    public static void AddDomino(string topSplit, string bottomSplit)
    {
        /*print("add");
        topSolutionSplits.Add(topSplit);
        bottomSolutionSplits.Add(bottomSplit);
        CheckSolution();*/
    }

    public static void RemoveDomino(int index) 
    {
        
        /*topSolutionSplits.RemoveAt(index);
        bottomSolutionSplits.RemoveAt(index);
        CheckSolution();
        foreach (string topSplit in topSolutionSplits)
        {
            //print($"{topSplit}");
        }
        foreach (string bottomSplit in bottomSolutionSplits)
        {
            //print(bottomSplit);
        }*/
    }

    public static void Reset()
    {
        topSolutionSplits.Clear();
        bottomSolutionSplits.Clear();
        GameObject.Find("Win Text").GetComponent<WinText>().DisableText();
    }

    public static bool CheckSolution()
    {
        string topSolution = "";
        string bottomSolution = "";
        foreach (var item in topSolutionSplits)
        {
                topSolution += item.ToString();
        }
        foreach (var item in bottomSolutionSplits)
        {
                bottomSolution += item.ToString();
        }
        
        //print(topSolution);
        //print(bottomSolution);
        if (string.Equals(topSolution, bottomSolution) && topSolution != "" && bottomSolution != "")
        {
            //GameObject.Find("Win Text").GetComponent<WinText>().EnableText();
            //print("old checker victory: " + topSolution + " " + bottomSolution);
            return true;
        }
        else
        {
            //print("old checker: " + topSolution + " " + bottomSolution);
            return false;
        }
    }

    //weird unpredictable bug was happening with the above code. this is much less efficient but much less likely to break
    public bool NewCheckSolution()
    {
        string topSolution = "";
        string bottomSolution = "";
        for (int i = 0; i < solutionHolder.transform.childCount - 1; i++)
        {
            Transform tile = solutionHolder.transform.GetChild(i).GetChild(0);
            topSolution += tile.GetChild(1).GetComponent<TMP_Text>().text;
            bottomSolution += tile.GetChild(2).GetComponent<TMP_Text>().text;
        }
        //GameObject.Find("TopSolution").GetComponent<TMP_Text>().text = topSolution;
        //GameObject.Find("BottomSolution").GetComponent<TMP_Text>().text = bottomSolution;
        if (string.Equals(topSolution, bottomSolution) && topSolution != "" && bottomSolution != "")
        {
            GameObject.Find("Win Text").GetComponent<WinText>().EnableText();
            //print("victory");
            return true;
        }
        else
        {
            //print("new checker: " + topSolution + " " + bottomSolution);
            //print("not victory");
            return false;
        }
    }
}
