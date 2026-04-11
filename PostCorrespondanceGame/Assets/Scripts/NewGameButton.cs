using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameButton : MonoBehaviour
{
    public GameObject confirmationScreen;
    public void Confirmation()
    {
        if (!GameObject.Find("Win Text").GetComponent<WinText>().isTextEnabled())
        {
            confirmationScreen.SetActive(true);
        }
        else
        {
            RestartGame();
        }
    }

    public void RestartGame()
    {
        if (GameObject.Find("Win Text").GetComponent<WinText>().isTextEnabled())
        {
            ScoreManager.instance.updateScore();
        }
        else
        {
            ScoreManager.instance.reduceScore();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // loads current scene
        SolutionChecker.Reset();
    }
}
