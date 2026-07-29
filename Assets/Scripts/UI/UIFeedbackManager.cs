using DG.Tweening;
using UnityEngine;

public class UIFeedbackManager : MonoBehaviour
{
    [SerializeField] private FloatingPointPool pool;
    [SerializeField] private RectTransform textRoot;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private RectTransform comboRoot;

    private void Awake()
    {
        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Subscribe<LinesClearedEvent>(OnLinesCleared);
        EventBus.Subscribe<ComboEvent>(OnCombo);
    }

    private void OnPiecePlaced(PiecePlacedEvent e)
    {
        SpawnFeedback($"+{PieceDefinition.GetPlacementScore()*10}", Vector3.one,  Color.white,e.Piece.transform, false);
    }

    private void OnLinesCleared(LinesClearedEvent e)
    {
        SpawnFeedback($"Awesome!", Vector3.one, Color.white,textRoot);
        ShakeGameplay();
    }

    private void OnCombo(ComboEvent e)
    {
        SpawnFeedback($"x{e.ComboCount} COMBO", Vector3.one * 1.2f, Color.yellow, comboRoot);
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

    private void SpawnFeedback(string text, Vector3 scale, Color color, Transform parent, bool setParent = true)
    {
        FloatingPoint point = pool.Get();
        if (setParent)
        {
            point.transform.parent = parent;
            point.transform.localPosition = Vector3.zero;
        }
        else
        {
            point.transform.position = parent.position;
        }
        point.Play(text, color);
    }
}