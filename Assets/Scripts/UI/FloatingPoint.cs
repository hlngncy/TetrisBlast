using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class FloatingPoint : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private CanvasGroup canvasGroup;

    private FloatingPointPool pool;

    public void Initialize(FloatingPointPool p)
    {
        pool = p;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Play(string value, Color color)
    {
        text.text = value;
        text.color = color;

        transform.localScale = Vector3.one * .5f;
        transform.localPosition = Vector3.zero;

        canvasGroup.alpha = 1;

        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOScale(1f, .15f).SetEase(Ease.OutBack));

        seq.Join(
            transform.DOLocalMoveY(140f, .9f)
        );

        seq.Join(
            canvasGroup.DOFade(0f, .9f)
        );

        seq.OnComplete(() =>
        {
            pool.Release(this);
        });
    }
}