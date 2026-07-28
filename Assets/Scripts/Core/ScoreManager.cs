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
        EventBus.Subscribe<GameStartedEvent>(Initialize);
        EventBus.Subscribe<PiecePlacedEvent>(AddPlacementScore);
        EventBus.Subscribe<LinesClearedEvent>(AddLineScore);
        EventBus.Subscribe<GameOverEvent>(OnGameEnd);
        EventBus.Subscribe<ComboEvent>(OnCombo);
    }

    private void Initialize(GameStartedEvent gameStartedEvent)
    {
        ResetScore();
        _highScore = PlayerPrefs.GetInt("HighScore");
    }

    private void OnCombo(ComboEvent e)
    {
        AddScore(100 * (e.ComboCount / 8));
    }
    private void AddPlacementScore(PiecePlacedEvent e)
    {
        AddScore(PieceDefinition.GetPlacementScore() * scorePerBlock);
    }

    private void AddLineScore(LinesClearedEvent e)
    {
        AddScore(scorePerTile * e.TileCount);
    }

    private void AddScore(int amount)
    {
        Score += amount;
        EventBus.Publish(new ScoreChangedEvent(Score));
        if(Score > _highScore)
            PlayerPrefs.SetInt("HighScore", Score);
    }

    private void ResetScore()
    {
        Score = 0;
        EventBus.Publish(new ScoreChangedEvent(Score));
    }

    private void OnGameEnd(GameOverEvent gameOverEvent)
    {
        ResetScore();
    }
}