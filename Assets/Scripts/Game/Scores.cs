using System;
using System.Collections;
using TMPro;
using UnityEngine;
[System.Serializable]
public class BestScoreData
{
    public int score = 0;
}

public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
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
        GameEvents.UpdateBestScoreBar(currentScores_, bestScore_.score);
    }

    void Start() {
        currentScores_ = 0;
        newBestScore_ = false;
        squareTextureData.SetStartColor();
        UpdateScoreText();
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

            SaveBestScores(true);
        }

        UpdateSquareColor();
        GameEvents.UpdateBestScoreBar(currentScores_, bestScore_.score);
        UpdateScoreText();
    }

    private void SaveBestScores(bool newBestScores)
    {
        BinaryDataStream.Save<BestScoreData>(bestScore_, bestScoreKey_);
    }

    private void UpdateSquareColor()
    {
        if(GameEvents.UpdateSquareColor != null && currentScores_ >= squareTextureData.tresholdVal)
        {
            squareTextureData.UpdateColor(currentScores_);
            GameEvents.UpdateSquareColor(squareTextureData.currentColor);
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = currentScores_.ToString();
    }
}
