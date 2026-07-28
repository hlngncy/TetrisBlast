using DG.Tweening;
using UnityEngine;

public class UIFeedbackManager : MonoBehaviour
{
    [SerializeField] private FloatingPointPool pool;
    [SerializeField] private RectTransform textRoot;
    [SerializeField] private RectTransform boardRoot;

    private void Awake()
    {
        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Subscribe<LinesClearedEvent>(OnLinesCleared);
        EventBus.Subscribe<ComboEvent>(OnCombo);
    }

    private void OnPiecePlaced(PiecePlacedEvent e)
    {
        SpawnFeedback($"+{PieceDefinition.GetPlacementScore()*10}", e.Piece.transform);
    }

    private void OnLinesCleared(LinesClearedEvent e)
    {
        SpawnFeedback($"Awesome!");
        ShakeGameplay();
    }

    private void OnCombo(ComboEvent e)
    {
        SpawnFeedback($"x{e.ComboCount} COMBO", boardRoot);
        ShakeGameplay();
    }

    private void ShakeGameplay()
    {
        boardRoot.DOKill();

        boardRoot.DOShakeAnchorPos(
            0.18f,
            15f,
            25,
            90,
            true,
            true);
    }

    private void SpawnFeedback(string text, Transform parent = null)
    {
        FloatingPoint point = pool.Get();

        if(parent == null)
            point.transform.SetParent(textRoot, false);
        else 
            point.transform.localPosition = parent.transform.localPosition;

        point.Play(text);
    }
}