using System;
using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;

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
    private int displayedScore_ = 0;
    private Tween scoreTween_;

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
        scoreTween_?.Kill();
        int startScore = displayedScore_;
        int targetScore = currentScores_;

        scoreTween_ = DOVirtual.Int(startScore, targetScore, 0.3f, value =>
        {
            displayedScore_ = value;
            scoreText.text = value.ToString();
        }).SetEase(Ease.OutQuad).SetLink(gameObject);

        // Subtle punch on the score number
        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(new Vector3(0.15f, 0.15f, 0f), 0.18f, 6, 0.5f);
    }
}
