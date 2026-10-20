using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private ScoreManager scoreManager;
    private Tween countUp;
    private int displayed, lastRendered = -1;
    private readonly char[] digits = new char[16];
    private void Awake() => EventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);
    private void Start()
    {
        displayed=scoreManager.Score;
        RenderScore(displayed);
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
        if(e.Score==0){displayed=0;RenderScore(0);return;}
        countUp=DOTween.To(()=>displayed,value=>{displayed=value;RenderScore(value);},e.Score,.24f)
            .SetEase(Ease.OutCubic).SetTarget(this);
    }
    private void RenderScore(int value)
    {
        if (value == lastRendered) return;
        lastRendered = value;
        int cursor = digits.Length, group = 0;
        do
        {
            if (group == 3) { digits[--cursor] = ','; group = 0; }
            digits[--cursor] = (char)('0' + value % 10);
            value /= 10;
            group++;
        } while (value > 0);
        scoreText.SetCharArray(digits, cursor, digits.Length - cursor);
    }

}
