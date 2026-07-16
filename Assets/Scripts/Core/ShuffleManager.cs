using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShuffleManager : MonoBehaviour
{
    [SerializeField] private int maxShuffleCount = 3;
    [SerializeField] private Button shuffleButton;
    [SerializeField] private TMP_Text remainingShuffleText;

    public int RemainingShuffleCount { get; private set; }

    private void OnEnable()
    {
        EventBus.Subscribe<GameStartedEvent>(OnGameStarted);
    }
    private void OnGameStarted(GameStartedEvent e)
    {
        RemainingShuffleCount = maxShuffleCount;
        shuffleButton.interactable = true;
        remainingShuffleText.text = RemainingShuffleCount.ToString();
    }

    public bool CanShuffle()
    {
        return RemainingShuffleCount > 0;
    }

    public void Shuffle()
    {
        if (!CanShuffle())
            return;

        RemainingShuffleCount--;
        remainingShuffleText.text = RemainingShuffleCount.ToString();
        if(RemainingShuffleCount == 0)
            shuffleButton.interactable = false;

        EventBus.Publish(new ShuffleEvent());
    }
}