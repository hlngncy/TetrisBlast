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
        scoreManager.OnScoreChanged.AddListener(OnScoreChanged);
    }

    private void OnScoreChanged(int score)
    {
        scoreText.text = score.ToString();
    }
    
    
}
