using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShuffleManager : MonoBehaviour
{
    [SerializeField] private int maxShuffleCount = 3;
    [SerializeField] private Button shuffleButton;
    [SerializeField] private TMP_Text remainingShuffleText;
    public int RemainingShuffleCount { get; private set; }
    private void Awake() => EventBus.Subscribe<GameStartedEvent>(OnGameStarted);
    private void OnDestroy() => EventBus.Unsubscribe<GameStartedEvent>(OnGameStarted);
    private void OnGameStarted(GameStartedEvent e)
    {
        RemainingShuffleCount = maxShuffleCount;
        Refresh();
    }
    private void Refresh()
    {
        shuffleButton.interactable = RemainingShuffleCount > 0;
        remainingShuffleText.text = RemainingShuffleCount.ToString();
    }
    public bool CanShuffle() => RemainingShuffleCount > 0;
    public void Shuffle()
    {
        if (!CanShuffle() || !GameSession.CanInteract || GameSession.DragOwner != null) return;
        GameSession.Resolve();
        RemainingShuffleCount--;
        Refresh();
        EventBus.Publish(new ShuffleEvent());
    }
}
