using DG.Tweening;
using TMPro;
using UnityEngine;

public class PolishHUD : MonoBehaviour
{
    public TMP_Text status,score,combo;
    private ComboManager comboManager;
    private ScoreManager scoreManager;
    private bool celebrated;
    private int previousBest,lastCombo=-1,lastMisses=-1;
    private Tween scorePulse;
    private void Awake()
    {
        comboManager=FindFirstObjectByType<ComboManager>();
        scoreManager=FindFirstObjectByType<ScoreManager>();
        EventBus.Subscribe<GameStartedEvent>(ResetRun);
        EventBus.Subscribe<RecoveryAvailableEvent>(Recovery);
        EventBus.Subscribe<PiecePlacedEvent>(Placed);
        EventBus.Subscribe<ScoreChangedEvent>(ScoreChanged);
        EventBus.Subscribe<ShuffleEvent>(Shuffled);
        EventBus.Subscribe<BombPlacedEvent>(Bombed);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetRun);
        EventBus.Unsubscribe<RecoveryAvailableEvent>(Recovery);
        EventBus.Unsubscribe<PiecePlacedEvent>(Placed);
        EventBus.Unsubscribe<ScoreChangedEvent>(ScoreChanged);
        EventBus.Unsubscribe<ShuffleEvent>(Shuffled);
        EventBus.Unsubscribe<BombPlacedEvent>(Bombed);
        scorePulse?.Kill();
    }
    private void ResetRun(GameStartedEvent e)
    {
        previousBest=scoreManager.HighScore;celebrated=false;
        scorePulse?.Kill();score.transform.localScale=Vector3.one;
        status.text="Tap a piece to rotate. Drag it onto the board.";
        combo.text="";lastCombo=lastMisses=-1;
    }
    private void Recovery(RecoveryAvailableEvent e)=>status.text="No space? Try a shuffle or drag a bomb.";
    private void Placed(PiecePlacedEvent e)=>status.text="Make room for your next move.";
    private void Shuffled(ShuffleEvent e)=>status.text="Fresh pieces. Fresh possibilities.";
    private void Bombed(BombPlacedEvent e)=>status.text="A little breathing room.";
    private void ScoreChanged(ScoreChangedEvent e)
    {
        if(e.Score<=0)return;
        scorePulse?.Kill();score.transform.localScale=Vector3.one;
        scorePulse=score.transform.DOPunchScale(Vector3.one*.05f,.22f,1,.3f);
        if(!celebrated && previousBest>0 && e.Score>previousBest)
        { celebrated=true;status.text="A NEW PERSONAL BEST. Keep going!"; }
    }
    private void LateUpdate()
    {
        if(comboManager==null)return;
        int current=comboManager.Combo,misses=comboManager.RemainingMisses;
        if(current==lastCombo && misses==lastMisses)return;
        lastCombo=current;lastMisses=misses;
        combo.text=current>0?$"COMBO x{current}   /   {misses} MOVES TO KEEP IT":"";
    }
}
