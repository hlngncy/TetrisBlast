using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private ScoreManager scoreManager;
    private Tween countUp;
    private int displayed;
    private void Awake() => EventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);
    private void Start()
    {
        displayed=scoreManager.Score;
        scoreText.text=displayed.ToString("N0");
        highScoreText.text=scoreManager.HighScore.ToString("N0");
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<ScoreChangedEvent>(OnScoreChanged);
        countUp?.Kill();
    }
    private void OnScoreChanged(ScoreChangedEvent e)
    {
        countUp?.Kill();
        highScoreText.text=scoreManager.HighScore.ToString("N0");
        if(e.Score==0){displayed=0;scoreText.text="0";return;}
        countUp=DOTween.To(()=>displayed,value=>{displayed=value;scoreText.text=value.ToString("N0");},e.Score,.24f)
            .SetEase(Ease.OutCubic).SetTarget(this);
    }
}
