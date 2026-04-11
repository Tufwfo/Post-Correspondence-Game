using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TMP_Text scoreText;
    public TMP_Text highscoreText;

    static int score = 0;
    float potentialScore = 200;

    private void Awake()
    {
        {
            instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        score = PlayerPrefs.GetInt("Score");
        scoreText.text = "Score: " + score.ToString() + "<color=#00dd00ff> +" + Mathf.FloorToInt(potentialScore).ToString() + "</color>";
    }

    // Update is called once per frame
    void Update()
    {
        if (potentialScore > 10 && !GameObject.Find("Win Text").GetComponent<WinText>().isTextEnabled())
        {
            potentialScore -= Time.deltaTime;
        }
        else if (!GameObject.Find("Win Text").GetComponent<WinText>().isTextEnabled())
        {
            potentialScore = 10;
        }
        scoreText.text = "Score: " + score.ToString() + "<color=#00dd00ff> +" + Mathf.FloorToInt(potentialScore).ToString() + "</color>";
    }

    public void updateScore()
    {
        score += Mathf.FloorToInt(potentialScore);
        PlayerPrefs.SetInt("Score", score);
    }

    public void reduceScore()
    {
        score -= 50;
        PlayerPrefs.SetInt("Score", score);
    }

    public void reducePotentialScore()
    {
        potentialScore -= 50;
    }
}
