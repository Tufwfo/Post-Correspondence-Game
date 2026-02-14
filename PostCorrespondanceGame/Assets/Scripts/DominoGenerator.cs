using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;
using Random = UnityEngine.Random;

public class DominoGenerator : MonoBehaviour
{
    public GameObject slot;
    public int randomDecoyCount;
    public int halfBlankDecoyCount;
    public int edgeDecoyCount; //made to look like start or end tiles
    private List<Transform> newSlots = new List<Transform>();
    // Start is called before the first frame update
    void Start()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        int solutionLength = Random.Range(5, 11);
        string solution = "";
        for (int i = 0; i < solutionLength; i++)
        {
            solution += letters[Random.Range(0, letters.Length)];
        }
        //print(solution);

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

        string bottomSolution = solution;
        List<string> bottomSplits = new List<string>();
        while (bottomSolution.Length > 0)
        {
            int splitLength = Random.Range(1, 3);
            if (splitLength >= bottomSolution.Length)
            {
                bottomSplits.Add(bottomSolution);
                break;
            }
            else
            {
                bottomSplits.Add(bottomSolution.Substring(0, splitLength));
                bottomSolution = bottomSolution[splitLength..];
            }
        }

        //print("inserting blanks");
        if (topSplits.Count > bottomSplits.Count)
        {
            for (int i = 0; i < topSplits.Count - bottomSplits.Count; i++)
            {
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
            //print($"checking single tile solutions, {i}/{topSplits.Count} and {i}/{bottomSplits.Count}");
            if (topSplits[i] == bottomSplits[i]) //adds blanks to prevent single tile solutions
            {
                if(Random.Range(0, 1) == 0)
                {
                    topSplits.Insert(i, "");
                }
                else
                {
                    bottomSplits.Insert(i, "");
                }
            }
        }

        for(int i = 0; i < topSplits.Count; i++)
        {
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = topSplits[i];
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = bottomSplits[i];
        }


        for (int i = 0; i < randomDecoyCount; i++)
        {
            //print("making decoys");
            string decoyTopText = "";
            string decoyBottomText = "";
            for (int j = 0; j < Random.Range(1, 4); j++)
            {
                decoyTopText += letters[Random.Range(0, letters.Length)];
            }
            for (int j = 0; j < Random.Range(1, 4); j++)
            {
                decoyBottomText += letters[Random.Range(0, letters.Length)];
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for(int i = 0; i < halfBlankDecoyCount; i++)
        {
            string decoyTopText = "";
            string decoyBottomText = "";
            if (Random.Range(0, 2) == 0)
            {
                for (int j = 0; j < Random.Range(1, 4); j++)
                {
                    decoyTopText += letters[Random.Range(0, letters.Length)];
                }
            }
            else
            {
                for(int j = 0; j < Random.Range(1, 4); j++)
                {
                    decoyBottomText += letters[Random.Range(0, letters.Length)];
                }
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for (int i = 0; i < edgeDecoyCount; i++) 
        {

            string decoyTopText = "";
            string decoyBottomText = "";
            for (int j = 0; j < Random.Range(1, 4); j++)
            {
                decoyTopText += letters[Random.Range(0, letters.Length)];
            }
            if(Random.Range(0, 2) == 0) //starting tile
            {
                if(decoyTopText.Length > 2) //make bottom shorter
                {
                    decoyBottomText = decoyTopText.Substring(0, Random.Range(1, 3)); //1 or 2 letters long
                }
                else if(decoyTopText.Length < 2) //make bottom longer
                {
                    decoyBottomText = decoyTopText;
                    decoyBottomText += letters[Random.Range(0, letters.Length)];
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
                        decoyBottomText += letters[Random.Range(0, letters.Length)];
                    }
                }
            }
            else //ending tile
            {
                if (decoyTopText.Length > 2) //make bottom shorter
                {
                    int randomNum = Random.Range(1, 3);
                    decoyBottomText = decoyTopText[randomNum..]; //1 or 2 letters long
                }
                else if (decoyTopText.Length < 2) //make bottom longer
                {
                    decoyBottomText = decoyTopText;
                    decoyBottomText = decoyBottomText.Insert(0, letters[Random.Range(0, letters.Length)].ToString());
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
                        decoyBottomText = decoyBottomText.Insert(0, letters[Random.Range(0, letters.Length)].ToString());
                    }
                }
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for(int i = 0; i < this.transform.childCount-1; i++)
        {
            newSlots.Add(this.transform.GetChild(i));
        }
        newSlots = newSlots.OrderBy(i => Random.value).ToList();
        for (int i = 0; i < newSlots.Count; i++)
        {
            newSlots[i].SetAsFirstSibling();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
