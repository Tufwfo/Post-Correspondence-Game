using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class DominoGenerator : MonoBehaviour
{
    public GameObject slot;
    public int minSolutionLength;
    public int maxSolutionLength;
    public int randomDecoyCount;
    public int halfBlankDecoyCount;
    public int edgeDecoyCount; //made to look like start or end tiles
    private List<Transform> newSlots = new List<Transform>();

    void Start()
    {
        int solutionLength = Random.Range(minSolutionLength, maxSolutionLength+1);
        string solution = CreateString(solutionLength);
        print(solution);

        string topSolution = solution;
        List<string> topSplits = new List<string>();
        while (topSolution.Length > 0)
        {
            int splitLength = Random.Range(1, 4);
            if (splitLength >= topSolution.Length)
            {
                topSplits.Add(topSolution);
                break;
            } else
            {
                topSplits.Add(topSolution.Substring(0, splitLength));
                topSolution = topSolution[splitLength..];
            }
        }
        List<int> topSplitLength = new List<int>();
        int totalTopSplitLength = 0;
        foreach (var topSplit in topSplits) 
        {
            totalTopSplitLength += topSplit.Length;
            topSplitLength.Add(totalTopSplitLength);
        }

        string bottomSolution = solution;
        List<string> bottomSplits = new List<string>();
        int bottomSplitLength = 0;
        while (bottomSolution.Length > 0)
        {
            int splitLength = Random.Range(1, 4);
            print("begin bottom solution");
            if(bottomSplits.Count < topSplitLength.Count)
            {
                splitLength = topSplitLength[bottomSplits.Count] - bottomSplitLength;
                while (bottomSplitLength + splitLength == topSplitLength[bottomSplits.Count])
                {
                    splitLength = Random.Range(1, 4);
                }
            }

            if (splitLength >= bottomSolution.Length)
            {
                bottomSplits.Add(bottomSolution);
                break;
            }
            else
            {
                bottomSplits.Add(bottomSolution.Substring(0, splitLength));
                bottomSolution = bottomSolution[splitLength..];
                bottomSplitLength += splitLength;
            }
        }

        print("inserting blanks");
        if (topSplits.Count > bottomSplits.Count)
        {
            for (int i = 0; i < topSplits.Count - bottomSplits.Count; i++)
            {
                print("bottom blank");
                if (Random.Range(0, 2) == 0) //empty space at start
                {
                    bottomSplits.Insert(0, "");
                }
                else // empty space at end
                {
                    bottomSplits.Add("");
                }
            }
        }
        else if (topSplits.Count < bottomSplits.Count)
        {
            for (int i = 0; i < bottomSplits.Count - topSplits.Count; i++)
            {
                print("top blank");
                if (Random.Range(0, 2) == 0) //empty space at start
                {
                    topSplits.Insert(0, "");
                }
                else // empty space at end
                {
                    topSplits.Add("");
                }
            }
        }
        else
        {
            print("blank on both ends");
            if (Random.Range(0, 2) == 0) //empty at start on top and end on bottom
            {
                int numOfSpaces = Random.Range(1, 3);
                for (int i = 0; i < numOfSpaces; i++)
                {
                    topSplits.Insert(0, "");
                    bottomSplits.Add("");
                }
            }
            else
            {
                int numOfSpaces = Random.Range(1, 3);
                for (int i = 0; i < numOfSpaces; i++)
                {
                    topSplits.Add("");
                    bottomSplits.Insert(0, "");
                }
            }
        }

        for(int i = 0; i < topSplits.Count && i < bottomSplits.Count; i++)
        {
            print($"checking single tile solutions, {i}/{topSplits.Count} and {i}/{bottomSplits.Count}");
            print($"{topSplits[i]} & {bottomSplits[i]}");
            if (topSplits[i] == bottomSplits[i]) //adds blanks to prevent single tile solutions
            {
                if(Random.Range(0, 2) == 0)
                {
                    topSplits.Insert(i, "");
                }
                else
                {
                    bottomSplits.Insert(i, "");
                }
            }
        }

        if(topSplits.Count > bottomSplits.Count)
        {
            if (topSplits[topSplits.Count-1] != "")
            {
                bottomSplits.Add("");
            }
            else
            {
                bottomSplits.Add(CreateString(1));
            }
        }
        else if(topSplits.Count < bottomSplits.Count)
        {
            if (bottomSplits[bottomSplits.Count-1] != "")
            {
                topSplits.Add("");
            }
            else
            {
                topSplits.Add(CreateString(1));
            }
        }

        for (int i = 0; i < topSplits.Count; i++)
        {
            print($"generating tiles {i}/{topSplits.Count} {bottomSplits.Count}");
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = topSplits[i];
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = bottomSplits[i];
            if (MainMenu.showSolution)
            {
                newSlot.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = this.transform.childCount.ToString();
            }
        }


        for (int i = 0; i < randomDecoyCount; i++)
        {
            print($"making random decoys {i}/{randomDecoyCount}");
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = CreateString(Random.Range(1, 4));
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = CreateString(Random.Range(1, 4));
        }

        for(int i = 0; i < halfBlankDecoyCount; i++)
        {
            print($"making half blank decoys {i}/{halfBlankDecoyCount}");
            string decoyTopText = "";
            string decoyBottomText = "";
            if (Random.Range(0, 2) == 0)
            {
                decoyTopText = CreateString(Random.Range(1, 4));
            }
            else
            {
                decoyBottomText = CreateString(Random.Range(1, 4));
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for (int i = 0; i < edgeDecoyCount; i++) 
        {
            print($"making edge decoys {i}/{edgeDecoyCount}");
            string decoyTopText = CreateString(Random.Range(1, 4));
            string decoyBottomText = "";
            if(Random.Range(0, 2) == 0) //starting tile
            {
                print("start tile");
                if(decoyTopText.Length > 2) //make bottom shorter
                {
                    decoyBottomText = decoyTopText.Substring(0, Random.Range(1, 3)); //1 or 2 letters long
                }
                else if(decoyTopText.Length < 2) //make bottom longer
                {
                    decoyBottomText = CreateString(1, decoyTopText);
                }
                else if (decoyTopText.Length == 2) //randomly choose when 2 letters long
                {
                    if(Random.Range(0, 2) == 0)
                    {
                        decoyBottomText = decoyTopText.Substring(0, 1);
                    }
                    else
                    {
                        decoyBottomText = decoyTopText;
                        decoyBottomText = CreateString(1, decoyTopText);
                    }
                }
            }
            else //ending tile
            {
                print("end tile");
                if (decoyTopText.Length > 2) //make bottom shorter
                {
                    int randomNum = Random.Range(1, 3);
                    decoyBottomText = decoyTopText[randomNum..]; //1 or 2 letters long
                }
                else if (decoyTopText.Length < 2) //make bottom longer
                {
                    decoyBottomText = decoyTopText;
                    decoyBottomText = decoyBottomText.Insert(0, CreateString(1));
                }
                else if (decoyTopText.Length == 2) //randomly choose when 2 letters long
                {
                    if (Random.Range(0, 2) == 0)
                    {
                        decoyBottomText = decoyTopText[decoyTopText.Length - 1].ToString();
                    }
                    else
                    {
                        decoyBottomText = decoyTopText;
                        decoyBottomText = decoyBottomText.Insert(0, CreateString(0));
                    }
                }
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for(int i = 0; i < this.transform.childCount; i++)
        {
            print($"adding slots to hierarchy {i}/{transform.childCount}");
            newSlots.Add(this.transform.GetChild(i));
        }
        newSlots = newSlots.OrderBy(i => Random.value).ToList();
        for (int i = 0; i < newSlots.Count; i++)
        {
            print($"randomising order {i}/{newSlots.Count}");
            newSlots[i].SetAsFirstSibling();
        }
    }

    private string CreateString(int length, string startingText = "")
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        for (int j = 0; j < length; j++)
        {
            startingText += letters[Random.Range(0, letters.Length)];
        }
        return startingText;
    }
}
