using System;
using TMPro;
using UnityEngine;

public class Scores : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int currentScores_;
    void OnEnable()
    {
        GameEvents.AddScores += _AddScores;
    }

    void OnDisable()
    {
        GameEvents.AddScores -= _AddScores;   
    }

    private void _AddScores(int score)
    {
        currentScores_ += score;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = currentScores_.ToString();
    }

    void Start()
    {
        
    }
}
