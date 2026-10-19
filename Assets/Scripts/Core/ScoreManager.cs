using UnityEngine;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int scorePerBlock = 10;
    [SerializeField] private int scorePerTile = 20;
    [SerializeField] private string highScoreKey = "HighScore";
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public UnityEvent<int> OnScoreChanged = new();

    private void Awake()
    {
        HighScore = PlayerPrefs.GetInt(highScoreKey, 0);
        EventBus.Subscribe<GameStartedEvent>(Initialize);
        EventBus.Subscribe<PiecePlacedEvent>(AddPlacementScore);
        EventBus.Subscribe<LinesClearedEvent>(AddLineScore);
        EventBus.Subscribe<ComboEvent>(OnCombo);
        EventBus.Subscribe<GameOverEvent>(OnGameEnd);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(Initialize);
        EventBus.Unsubscribe<PiecePlacedEvent>(AddPlacementScore);
        EventBus.Unsubscribe<LinesClearedEvent>(AddLineScore);
        EventBus.Unsubscribe<ComboEvent>(OnCombo);
        EventBus.Unsubscribe<GameOverEvent>(OnGameEnd);
    }
    private void Initialize(GameStartedEvent e)
    {
        HighScore = PlayerPrefs.GetInt(highScoreKey, 0);
        Score = 0;
        Notify();
    }
    public int PlacementScore(Piece piece) => piece.Shape.Count * scorePerBlock;
    private void AddPlacementScore(PiecePlacedEvent e) => AddScore(PlacementScore(e.Piece));
    private void AddLineScore(LinesClearedEvent e) => AddScore(scorePerTile * e.TileCount);
    private void OnCombo(ComboEvent e) => AddScore(100 * e.ComboCount);
    private void AddScore(int amount)
    {
        Score += amount;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(highScoreKey, HighScore);
        }
        Notify();
    }
    private void Notify()
    {
        OnScoreChanged.Invoke(Score);
        EventBus.Publish(new ScoreChangedEvent(Score));
    }
    private void OnGameEnd(GameOverEvent e) => PlayerPrefs.Save();
    private void OnApplicationPause(bool paused) { if (paused) PlayerPrefs.Save(); }
}
