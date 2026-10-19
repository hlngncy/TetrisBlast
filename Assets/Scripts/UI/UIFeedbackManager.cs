using DG.Tweening;
using UnityEngine;

public class UIFeedbackManager : MonoBehaviour
{
    [SerializeField] private FloatingPointPool pool;
    [SerializeField] private RectTransform textRoot;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private RectTransform comboRoot;

    private ScoreManager score;
    private Vector2 boardPosition;

    private void Awake()
    {
        score = FindFirstObjectByType<ScoreManager>();
        boardPosition = boardRoot.anchoredPosition;
        EventBus.Subscribe<GameStartedEvent>(ResetFeedback);

        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Subscribe<LinesClearedEvent>(OnLinesCleared);
        EventBus.Subscribe<ComboEvent>(OnCombo);
        EventBus.Subscribe<BombPlacedEvent>(OnBomb);
    }

    private void ResetFeedback(GameStartedEvent e)
    {
        boardRoot.DOKill();
        boardRoot.anchoredPosition = boardPosition;
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetFeedback);

        EventBus.Unsubscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Unsubscribe<LinesClearedEvent>(OnLinesCleared);
        EventBus.Unsubscribe<ComboEvent>(OnCombo);
        EventBus.Unsubscribe<BombPlacedEvent>(OnBomb);
        boardRoot.DOKill();
    }

    private void OnPiecePlaced(PiecePlacedEvent e)
    {
        SpawnFeedback($"+{score.PlacementScore(e.Piece)}", Vector3.one,  Color.white,e.Piece.transform, false);
    }

    private void OnLinesCleared(LinesClearedEvent e)
    {
        SpawnFeedback(e.LineCount > 1 ? $"{e.LineCount} LINES. BEAUTIFUL." : "CLEAN LINE", Vector3.one, new Color(.62f,.79f,1f),textRoot);
        ShakeGameplay(Mathf.Min(12, 4 + e.LineCount * 2));
    }

    private void OnCombo(ComboEvent e)
    {
        if(e.ComboCount >= 3) SpawnFeedback($"ON A ROLL  x{e.ComboCount}", Vector3.one, new Color(1,.8f,.5f), comboRoot);
    }

    private void OnBomb(BombPlacedEvent e) => ShakeGameplay(16);

    private void ShakeGameplay(float strength)
    {
        boardRoot.DOKill();

        boardRoot.anchoredPosition = boardPosition;
        boardRoot.DOShakeAnchorPos(
            0.28f,
            strength,
            18,
            90,
            true,
            true);
    }

    private void SpawnFeedback(string text, Vector3 scale, Color color, Transform parent, bool setParent = true)
    {
        FloatingPoint point = pool.Get();
        if (point == null) return;
        if (setParent)
        {
            point.transform.SetParent(parent, false);
            point.transform.localPosition = Vector3.zero;
        }
        else
        {
            point.transform.SetParent(textRoot, false);
            point.transform.position = parent.position;
        }
        point.Play(text, color, scale);
    }
}