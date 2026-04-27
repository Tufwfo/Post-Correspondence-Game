using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    public GameObject confirmationScreen;
    public void Menu()
    {
        if (GameObject.Find("Win Text").GetComponent<WinText>().IsTextEnabled())
        {
            ScoreManager.instance.UpdateScore();
            SceneManager.LoadScene(0);
        }
        else
        {
            confirmationScreen.SetActive(true);
        }
    }

    public void ConfirmReturnToMenu()
    {
        ScoreManager.instance.ReduceScore();
        SceneManager.LoadScene(0);
    }
}
