using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DifficultySelection : MonoBehaviour
{

    public Toggle useLettersToggle;
    public Toggle useWordsToggle;
    public static bool useWords = false;
    public enum DifficultyEnum { Easy, Medium, Hard }
    public static DifficultyEnum difficulty;

    public void Start()
    {
        if (useWords)
        {
            UseWords(true);
        }
        else
        {
            UseLetters(true);
        }

    }
    public void EasyGame()
    {
        DominoGenerator.minSolutionLength = 3;
        DominoGenerator.maxSolutionLength = 6;
        DominoGenerator.minLettersPerTile = 1;
        DominoGenerator.maxLettersPerTile = 2;
        DominoGenerator.randomDecoyCount = 3;
        DominoGenerator.halfBlankDecoyCount = 1;
        DominoGenerator.edgeDecoyCount = 1;
        difficulty = DifficultyEnum.Easy;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void MediumGame()
    {
        DominoGenerator.minSolutionLength = 5;
        DominoGenerator.maxSolutionLength = 10;
        DominoGenerator.minLettersPerTile = 1;
        DominoGenerator.minLettersPerTile = 3;
        DominoGenerator.randomDecoyCount = 3;
        DominoGenerator.halfBlankDecoyCount = 3;
        DominoGenerator.edgeDecoyCount = 3;
        difficulty = DifficultyEnum.Medium;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void HardGame()
    {
        DominoGenerator.minSolutionLength = 7;
        DominoGenerator.maxSolutionLength = 12;
        DominoGenerator.minLettersPerTile = 2;
        DominoGenerator.minLettersPerTile = 4;
        DominoGenerator.randomDecoyCount = 2;
        DominoGenerator.halfBlankDecoyCount = 3;
        DominoGenerator.edgeDecoyCount = 5;
        difficulty = DifficultyEnum.Hard;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void UseWords(bool toggleValue)
    {
        useLettersToggle.interactable = toggleValue;
        useLettersToggle.isOn = !toggleValue;
        useWordsToggle.interactable = !toggleValue;
        useWords = true;
    }

    public void UseLetters(bool toggleValue)
    {
        useLettersToggle.interactable = !toggleValue;
        useWordsToggle.interactable = toggleValue;
        useWordsToggle.isOn = !toggleValue;
        useWords = false;
    }
}
