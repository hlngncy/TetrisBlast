using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class FloatingPoint : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    private CanvasGroup canvasGroup;
    private FloatingPointPool pool;
    private Sequence sequence;
    public void Initialize(FloatingPointPool p) { pool = p; canvasGroup = GetComponent<CanvasGroup>(); }
    public void Cancel() { sequence?.Kill(); sequence = null; }
    private void OnDestroy() => Cancel();
    public void Play(string value, Color color, Vector3 scale)
    {
        Cancel();
        text.text = value;
        text.color = color;
        transform.localScale = scale * .5f;
        canvasGroup.alpha = 1;
        sequence = DOTween.Sequence().SetTarget(this);
        sequence.Append(transform.DOScale(scale, .15f).SetEase(Ease.OutBack));
        sequence.Join(transform.DOLocalMoveY(transform.localPosition.y + 140f, .9f));
        sequence.Join(canvasGroup.DOFade(0, .9f));
        sequence.OnComplete(() => pool.Release(this));
    }
}
