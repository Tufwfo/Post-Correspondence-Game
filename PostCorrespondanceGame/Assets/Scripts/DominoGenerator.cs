using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class DominoGenerator : MonoBehaviour
{
    public GameObject slot;
    // Start is called before the first frame update
    void Start()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        int solutionLength = Random.Range(5, 10);
        string solution = "";
        for (int i = 0; i < solutionLength; i++)
        {
            solution += letters[Random.Range(0, letters.Length)];
        }
        print(solution);

        List<string> topSplits = new List<string>();
        int loops = 0;
        while (solution.Length > 0)
        {
            int splitLength = Random.Range(1, 4);
            if (splitLength >= solution.Length)
            {
                topSplits.Add(solution);
                break;
            } else
            {
                topSplits.Add(solution.Substring(0, splitLength));
                solution = solution[splitLength..];
            }
            loops++;
        }

        foreach (var item in topSplits)
        {
            print(item);
            print(1);
        }

        List<string> bottomSplits = new List<string>();
        //shift solution by random value then split again topSplits.count number of times

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
