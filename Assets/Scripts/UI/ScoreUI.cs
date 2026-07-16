using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private ScoreManager scoreManager;

    private void Start()
    {
        highScoreText.text = PlayerPrefs.GetInt("HighScore").ToString();
        scoreText.text = "0";
        EventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);
        EventBus.Subscribe<GameOverEvent>(OnGameEnd);
    }

    private void OnScoreChanged(ScoreChangedEvent score)
    {
        scoreText.text = score.Score.ToString();
    }

    private void OnGameEnd(GameOverEvent gameOverEvent)
    {
        highScoreText.text = PlayerPrefs.GetInt("HighScore").ToString();
        scoreText.text = "0";
    }
    
}
