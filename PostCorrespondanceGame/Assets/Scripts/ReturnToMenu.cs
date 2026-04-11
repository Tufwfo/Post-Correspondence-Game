using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    public void Menu()
    {
        if (GameObject.Find("Win Text").GetComponent<WinText>().isTextEnabled())
        {
            ScoreManager.instance.updateScore();
        }
        else
        {
            ScoreManager.instance.reduceScore();
        }
        SceneManager.LoadScene(0);

    }
}
