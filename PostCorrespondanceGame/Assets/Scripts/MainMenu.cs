using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{

    public void Start()
    {
        DifficultySelection.useWords = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
