using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}

public class Scores : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private BestScoreData bestScore_ = new BestScoreData();
    private int currentScores_;
    private bool newBestScore_ = false;

    private string bestScoreKey_ = "bsdat";

    void Awake() {
        if(BinaryDataStream.Exist(bestScoreKey_))
        {
            StartCoroutine(ReadDataFile());
        }
    }

    private IEnumerator ReadDataFile()
    {
        bestScore_ = BinaryDataStream.Read<BestScoreData>(bestScoreKey_);
        yield return new WaitForEndOfFrame();
        Debug.Log("Read Best Score: " + bestScore_.score);
    }

    void Start() {
        newBestScore_ = false;
    }

    void OnEnable()
    {
        GameEvents.AddScores += _AddScores;
        GameEvents.GameOver += SaveBestScores;
    }

    void OnDisable()
    {
        GameEvents.AddScores -= _AddScores;
        GameEvents.GameOver -= SaveBestScores;  
    }

    private void _AddScores(int score)
    {
        currentScores_ += score;
        if(currentScores_ > bestScore_.score)
        {
            newBestScore_ = true;
            bestScore_.score = currentScores_;
        }
        UpdateScoreText();
    }

    private void SaveBestScores(bool newBestScores)
    {
        BinaryDataStream.Save<BestScoreData>(bestScore_, bestScoreKey_);
    }

    void UpdateScoreText()
    {
        scoreText.text = currentScores_.ToString();
    }
}
