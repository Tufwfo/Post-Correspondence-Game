using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public TMP_Text scoreText;

 
    static int score = 0;
    float potentialScore = 240;


    private void Awake()
    {
        {
            instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        string difficulty = DifficultySelection.difficulty.ToString();
        switch (difficulty)
        {
            case "Easy":
                potentialScore = 60;
                break;
            case "Medium":
                potentialScore = 240;
                break;
            case "Hard":
                potentialScore = 480;
                break;
            default:
                potentialScore = 240;
                break;

        }
        score = PlayerPrefs.GetInt("Score");
        scoreText.text = "Score: " + score.ToString() + "<color=#00dd00ff> +" + Mathf.FloorToInt(potentialScore).ToString() + "</color>";
    }

    // Update is called once per frame
    void Update()
    {
        if (potentialScore > 10 && !GameObject.Find("Win Text").GetComponent<WinText>().IsTextEnabled())
        {
            potentialScore -= Time.deltaTime;
        }
        else if (!GameObject.Find("Win Text").GetComponent<WinText>().IsTextEnabled())
        {
            potentialScore = 10;
        }
        scoreText.text = "Score: " + score.ToString() + "<color=#00dd00ff> +" + Mathf.FloorToInt(potentialScore).ToString() + "</color>";
    }

    public void UpdateScore()
    {
        score += Mathf.FloorToInt(potentialScore);
        PlayerPrefs.SetInt("Score", score);
    }

    public void ReduceScore()
    {
        score -= 50;
        PlayerPrefs.SetInt("Score", score);
    }

    public void ReducePotentialScore()
    {
        potentialScore -= 40;
    }
}
