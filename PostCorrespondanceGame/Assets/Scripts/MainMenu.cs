using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public static bool showSolution = false;

    public void Start()
    {
        showSolution = false;
    }
    public void toggleSolution(bool toggleValue)
    {
        showSolution = toggleValue;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
