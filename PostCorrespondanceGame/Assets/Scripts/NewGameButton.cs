using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameButton : MonoBehaviour
{
    public GameObject confirmationScreen;
    public void Confirmation()
    {
        if (!GameObject.Find("Win Text").GetComponent<WinText>().IsTextEnabled())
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
        if (GameObject.Find("Win Text").GetComponent<WinText>().IsTextEnabled())
        {
            ScoreManager.instance.UpdateScore();
        }
        else
        {
            ScoreManager.instance.ReduceScore();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // loads current scene
        SolutionChecker.Reset();
    }
}
