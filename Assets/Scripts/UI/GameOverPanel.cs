using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private InterstitialAds interstitialAds;
    [SerializeField] private TMP_Text summaryText;
    private ScoreManager score;
    private ComboManager combo;
    private bool restarting;
    private int completedRuns;
    private float lastAdTime = -180f;

    private void Awake()
    {
        score = FindFirstObjectByType<ScoreManager>();
        combo = FindFirstObjectByType<ComboManager>();
        if (summaryText == null)
        {
            TMP_Text title = GetComponentInChildren<TMP_Text>(true);
            var go = new GameObject("ResultSummary", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            summaryText = go.AddComponent<TextMeshProUGUI>();
            if (title != null) summaryText.font = title.font;
            summaryText.fontSize = 36;
            summaryText.alignment = TextAlignmentOptions.Center;
            summaryText.raycastTarget = false;
            var rect = summaryText.rectTransform;
            rect.anchorMin = new Vector2(.12f, .53f);
            rect.anchorMax = new Vector2(.88f, .60f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        gameObject.SetActive(false);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameOverEvent>(OnGameOver);
        canvasGroup.DOKill();
    }
    public void OnRetryClick()
    {
        if (restarting || (interstitialAds != null && interstitialAds.IsShowing)) return;
        restarting = true;
        // The in-game restart button also calls this method while this panel is inactive.
        canvasGroup.DOKill();
        canvasGroup.interactable = false;
        GameSession.StartNewGame();
        gameObject.SetActive(false);
        restarting = false;
    }
    public void OnGameOver(GameOverEvent e)
    {
        summaryText.text = $"<size=90>{score.Score:N0}</size>\n<size=24>YOUR SCORE</size>\n\n<size=30>BEST {score.HighScore:N0}    /    COMBO x{combo.BestCombo}</size>";
        canvasGroup.DOKill();
        canvasGroup.alpha = 0;
        canvasGroup.interactable = true;
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, .3f);
        completedRuns++;
        // Let players learn the game first; never interrupt consecutive short retries.
        if (completedRuns >= 3 && Time.unscaledTime - lastAdTime >= 180f &&
            interstitialAds != null && interstitialAds.State == InterstitialAds.AdState.Ready)
        {
            lastAdTime = Time.unscaledTime;
            interstitialAds.ShowAd();
        }
    }
}
