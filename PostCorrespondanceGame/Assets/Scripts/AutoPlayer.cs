using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AutoPlayer : MonoBehaviour
{
    public GameObject tiles;
    private bool wonGame = false;
    private WinText winText;
    private NewGameButton newGame;
    private static int earlyWins = 0;
    private static int intendedWins = 0;
    private static int missingWins = 0;
    // Start is called before the first frame update
    void Start()
    {
        winText = GameObject.Find("Win Text").GetComponent<WinText>();
        newGame = GameObject.Find("NewGame").GetComponent<NewGameButton>();
    }

    // Update is called once per frame
    void Update()
    {
        //bool stopLooping = false;
        for(int i = 0; i < DominoGenerator.maxSolutionLength; i++)
        {
            for(int j = 0; j < tiles.transform.childCount; j++)
            {
                string text = tiles.transform.GetChild(j).transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text;
                if(text == i.ToString() && !wonGame)
                {
                    SolutionChecker.AddDomino(tiles.transform.GetChild(j).transform.GetChild(0).transform.GetChild(1).GetComponent<TMP_Text>().text,
                                                tiles.transform.GetChild(j).transform.GetChild(0).transform.GetChild(2).GetComponent<TMP_Text>().text);
                    print($"found tile {SolutionChecker.CheckSolution()}");
                    wonGame = SolutionChecker.CheckSolution();
                    break;
                }
                else if(text == i.ToString() && wonGame)
                {
                    earlyWins++;
                    print($"*early wins: {earlyWins}");
                    print($"intended wins: {intendedWins}");
                    print($"missing wins: {missingWins}");
                    newGame.RestartGame();
                }
                if (wonGame)
                {
                    intendedWins++;
                    print($"early wins: {earlyWins}");
                    print($"*intended wins: {intendedWins}");
                    print($"missing wins: {missingWins}");
                    break;
                    //newGame.RestartGame();
                }
            }
        }
        if (!wonGame)
        {
            missingWins++;
            print($"early wins: {earlyWins}");
            print($"intended wins: {intendedWins}");
            print($"*missing wins: {missingWins}");
            //newGame.RestartGame();
        }
        newGame.RestartGame();
    }
}
