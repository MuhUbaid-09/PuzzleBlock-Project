using System;
using UnityEngine;

public class GameOverPopUp : MonoBehaviour
{
    public GameObject gameOverPopUp;
    public GameObject losePopUp;
    public GameObject newbestScorePopUp;

    void Start()
    {
        gameOverPopUp.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.GameOver += _GameOver;
    }

    void OnDisable()
    {
       GameEvents.GameOver += _GameOver;
    }

    
    private void _GameOver(bool newBestScore)
    {
        gameOverPopUp.SetActive(true);
        losePopUp.SetActive(false);
        newbestScorePopUp.SetActive(true);
    }
}
