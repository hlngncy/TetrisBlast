using System;
using UnityEngine;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int scorePerBlock = 10;
    [SerializeField] private int scorePerTile = 20;

    public int Score { get; private set; }

    public UnityEvent<int> OnScoreChanged = new ();
    
    private int _highScore;

    private void Start()
    {
        _highScore = PlayerPrefs.GetInt("HighScore");
    }

    public void AddPlacementScore(int blockCount)
    {
        AddScore(blockCount * scorePerBlock);
    }

    public void AddLineScore()
    {
        AddScore(scorePerTile);
    }

    private void AddScore(int amount)
    {
        Debug.Log($"Adding score {amount} / {Score}");
        Score += amount;
        OnScoreChanged?.Invoke(Score);
        if(Score > _highScore)
            PlayerPrefs.SetInt("HighScore", Score);
    }

    public void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
    }
}