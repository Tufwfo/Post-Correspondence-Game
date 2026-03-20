using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class DominoGenerator : MonoBehaviour
{
    public GameObject slot;
    public static int minSolutionLength = 5;
    public static int maxSolutionLength = 10;
    public static int minLettersPerTile = 1;
    public static int maxLettersPerTile = 3;
    public static int randomDecoyCount = 3;
    public static int halfBlankDecoyCount = 3;
    public static int edgeDecoyCount = 3; //made to look like start or end tiles
    private bool useWords = DifficultySelection.useWords;
    private List<Transform> newSlots = new List<Transform>();
    public TextAsset threeLetterWordsFile;
    public TextAsset fourLetterWordsFile;
    public TextAsset fiveLetterWordsFile;

    void Start()
    {
        var content = threeLetterWordsFile.text;
        var words = content.Split("\n");
        List<string> threeLetterWords = new List<string>(words);

        content = fourLetterWordsFile.text;
        words = content.Split("\n");
        List<string> fourLetterWords = new List<string>(words);

        content = fiveLetterWordsFile.text;
        words = content.Split("\n");
        List<string> fiveLetterWords = new List<string>(words);

        int solutionLength = Random.Range(minSolutionLength, maxSolutionLength + 1);
        string solution = "";
        if (useWords)
        {
            while(solutionLength > 0)
            {
                if(solutionLength > 3)
                {
                    switch (Random.Range(3, 6))
                    {
                        case 3:
                            string word = threeLetterWords[Random.Range(0, threeLetterWords.Count)];
                            string cleanWord = word.Trim(' ', '\n');
                            solution += cleanWord;
                            solutionLength -= 3;
                            break;

                        case 4:
                            word = fourLetterWords[Random.Range(0, fourLetterWords.Count)];
                            cleanWord = word.Trim(' ', '\n');
                            solution += cleanWord;
                            solutionLength -= 4;
                            break;

                        case 5:
                            word = fiveLetterWords[Random.Range(0, fiveLetterWords.Count)].ToUpper();
                            cleanWord = word.Trim(' ', '\n');
                            solution += cleanWord;
                            solutionLength -= 5;
                            break;
                    }
                }
                else if(solutionLength > 1 && solutionLength < 4)
                {
                    solution += threeLetterWords[Random.Range(0, threeLetterWords.Count)];
                    solutionLength = 0;
                }
                else
                {
                    solutionLength = 0;
                }
            }
            print(solution);
        }
        else
        {
            solution = CreateString(solutionLength);
            print(solution);
        }

        solution = solution.Trim();
        solution = solution.Replace("\r", "");
        string topSolution = solution;
        List<string> topSplits = new List<string>();
        while (topSolution.Length > 0)
        {
            int splitLength = Random.Range(minLettersPerTile, maxLettersPerTile+1);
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
            int splitLength = Random.Range(minLettersPerTile, maxLettersPerTile + 1);
            print("begin bottom solution");
            if(bottomSplits.Count < topSplitLength.Count)
            {
                splitLength = topSplitLength[bottomSplits.Count] - bottomSplitLength;
                int loops = 0;
                while (bottomSplitLength + splitLength == topSplitLength[bottomSplits.Count])
                {
                    if(loops < 1000)
                    {
                        splitLength = Random.Range(minLettersPerTile, maxLettersPerTile + 1);
                        loops++;
                    }
                    else
                    {
                        splitLength = Random.Range(1, maxLettersPerTile + 1);
                        loops++;
                    }
                    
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
                //if (Random.Range(0, 2) == 0) //empty space at start
                //{
                //    bottomSplits.Insert(0, "");
                //}
                //else // empty space at end
                //{
                    bottomSplits.Add("");
                //}
            }
        }
        else if (topSplits.Count < bottomSplits.Count)
        {
            for (int i = 0; i < bottomSplits.Count - topSplits.Count; i++)
            {
                print("top blank");
                //if (Random.Range(0, 2) == 0) //empty space at start
                //{
                //    topSplits.Insert(0, "");
                //}
                //else // empty space at end
                //{
                    topSplits.Add("");
                //}
            }
        }
        else
        {
            print("blank on both ends");
            //if (Random.Range(0, 2) == 0) //empty at start on top and end on bottom
            //{
            //    int numOfSpaces = Random.Range(1, 3);
            //    for (int i = 0; i < numOfSpaces; i++)
            //    {
            //        topSplits.Insert(0, "");
            //        bottomSplits.Add("");
            //    }
            //}
            //else
            //{
            //    int numOfSpaces = Random.Range(1, 3);
            //    for (int i = 0; i < numOfSpaces; i++)
            //    {
            //        topSplits.Add("");
            //        bottomSplits.Insert(0, "");
            //    }
            //}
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
            while(topSplits.Count != bottomSplits.Count)
            {
                if (topSplits[topSplits.Count - 1] != "")
                {
                    bottomSplits.Add("");
                }
                else
                {
                    bottomSplits.Add(CreateString(1));
                }
            }
        }
        else if(topSplits.Count < bottomSplits.Count)
        {
            while(topSplits.Count != bottomSplits.Count)
            {
                if (bottomSplits[bottomSplits.Count - 1] != "")
                {
                    topSplits.Add("");
                }
                else
                {
                    topSplits.Add(CreateString(1));
                }
            }
        }

        for (int i = 0; i < topSplits.Count; i++)
        {
            //print($"generating tiles {i}/{topSplits.Count} {bottomSplits.Count}");
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = topSplits[i];
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = bottomSplits[i];
            newSlot.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = this.transform.childCount.ToString();
            newSlot.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().enabled = false;
        }


        for (int i = 0; i < randomDecoyCount; i++)
        {
            //print($"making random decoys {i}/{randomDecoyCount}");
            string decoyTopText = "";
            string decoyBottomText = "";
            while(decoyTopText == decoyBottomText)
            {
                decoyTopText = CreateString(Random.Range(minLettersPerTile, maxLettersPerTile + 1));
                decoyBottomText = CreateString(Random.Range(minLettersPerTile, maxLettersPerTile + 1));
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for(int i = 0; i < halfBlankDecoyCount; i++)
        {
            //print($"making half blank decoys {i}/{halfBlankDecoyCount}");
            string decoyTopText = "";
            string decoyBottomText = "";
            if (Random.Range(0, 2) == 0)
            {
                decoyTopText = CreateString(Random.Range(minLettersPerTile, maxLettersPerTile + 1));
            }
            else
            {
                decoyBottomText = CreateString(Random.Range(minLettersPerTile, maxLettersPerTile + 1));
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for (int i = 0; i < edgeDecoyCount; i++) 
        {
            //print($"making edge decoys {i}/{edgeDecoyCount}");
            string decoyTopText = "";
            string decoyBottomText = "";
            while(decoyTopText == decoyBottomText)
            {
                decoyTopText = CreateString(Random.Range(minLettersPerTile, maxLettersPerTile + 1));
                if (Random.Range(0, 2) == 0) //starting tile
                {
                    print("start tile");
                    if (decoyTopText.Length > 2) //make bottom shorter
                    {
                        decoyBottomText = decoyTopText.Substring(0, Random.Range(1, 3)); //1 or 2 letters long
                    }
                    else if (decoyTopText.Length < 2) //make bottom longer
                    {
                        decoyBottomText = CreateString(1, decoyTopText);
                    }
                    else if (decoyTopText.Length == 2) //randomly choose when 2 letters long
                    {
                        if (Random.Range(0, 2) == 0)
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
            }
            var newSlot = Instantiate(slot, this.transform);
            newSlot.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = decoyTopText;
            newSlot.transform.GetChild(0).GetChild(2).GetComponent<TMP_Text>().text = decoyBottomText;
        }

        for(int i = 0; i < this.transform.childCount; i++)
        {
            //print($"adding slots to hierarchy {i}/{transform.childCount}");
            newSlots.Add(this.transform.GetChild(i));
        }
        newSlots = newSlots.OrderBy(i => Random.value).ToList();
        for (int i = 0; i < newSlots.Count; i++)
        {
            //print($"randomising order {i}/{newSlots.Count}");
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

    public void toggleSolution(bool toggleValue)
    {
        foreach (var slot in newSlots) 
        {
            slot.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().enabled = toggleValue;
        }
    }
}
