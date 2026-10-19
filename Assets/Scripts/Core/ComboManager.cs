using UnityEngine;

public class ComboManager : MonoBehaviour
{
    [SerializeField] private int maxMisses = 2;
    public int Combo { get; private set; }
    public int BestCombo { get; private set; }
    private int remainingMisses;
    public int RemainingMisses => remainingMisses;

    private void Awake() => EventBus.Subscribe<GameStartedEvent>(ResetGame);
    private void OnDestroy() => EventBus.Unsubscribe<GameStartedEvent>(ResetGame);
    private void ResetGame(GameStartedEvent e)
    {
        Combo = BestCombo = 0;
        remainingMisses = maxMisses;
    }
    public void RegisterTurn(int clearedLines)
    {
        if (clearedLines > 0)
        {
            Combo += clearedLines;
            BestCombo = Mathf.Max(BestCombo, Combo);
            remainingMisses = maxMisses;
            EventBus.Publish(new ComboEvent(Combo));
        }
        else if (Combo > 0 && --remainingMisses <= 0)
            Combo = 0;
    }
}
