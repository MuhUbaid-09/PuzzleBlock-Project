using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BestScoreBar : MonoBehaviour
{
    public Image fillInImage;
    public TextMeshProUGUI bestScoreText;

    void OnEnable()
    {
        GameEvents.UpdateBestScoreBar += _UpdatebestScoreBar;
    }

    void OnDisable()
    {
        GameEvents.UpdateBestScoreBar -= _UpdatebestScoreBar;
    }

    private void _UpdatebestScoreBar(int currentScore, int bestScore)
    {
        float currentPercentage = (float) currentScore / (float) bestScore;
        fillInImage.fillAmount = currentPercentage;
        bestScoreText.text = bestScore.ToString();
    }
}
