using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SolutionChecker : MonoBehaviour
{
    private static List<string> topSolutionSplits = new List<string>();
    private static List<string> bottomSolutionSplits = new List<string>();

    public static void InsertDomino(int index, string topSplit, string bottomSplit)
    {
        print("insert");
        topSolutionSplits.RemoveAt(index);
        bottomSolutionSplits.RemoveAt(index);
        topSolutionSplits.Insert(index, topSplit);
        bottomSolutionSplits.Insert(index, bottomSplit);
        CheckSolution();
    }

    public static void AddDomino(string topSplit, string bottomSplit)
    {
        print("add");
        topSolutionSplits.Add(topSplit);
        bottomSolutionSplits.Add(bottomSplit);
        CheckSolution();
    }

    public static void RemoveDomino(int index) 
    {
        
        topSolutionSplits.RemoveAt(index);
        bottomSolutionSplits.RemoveAt(index);
        foreach (string topSplit in topSolutionSplits)
        {
            print($"{topSplit}");
        }
        foreach (string bottomSplit in bottomSolutionSplits)
        {
            print(bottomSplit);
        }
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
        if (string.Equals(topSolution, bottomSolution))
        {
            GameObject.Find("Win Text").GetComponent<WinText>().EnableText();
            return true;
        }
        else
        {
            return false;
        }
    }
}
