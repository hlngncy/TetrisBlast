using DG.Tweening;
using UnityEngine;

public class StartPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    private bool starting;
    private void Start() => gameObject.SetActive(true);
    private void OnDestroy() => canvasGroup.DOKill();
    public void OnPlayClick()
    {
        if (starting) return;
        starting = true;
        canvasGroup.interactable = false;
        canvasGroup.DOFade(0, .3f).OnComplete(() =>
        {
            GameSession.StartNewGame();
            gameObject.SetActive(false);
        });
    }
}
