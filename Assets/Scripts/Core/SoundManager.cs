using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource comboAudio;
    [SerializeField] private Image soundButtonImage;
    [SerializeField] private Sprite[] soundButtonSprites;
    private bool isSoundActive = true;
    void Start()
    {
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Subscribe<ShuffleEvent>(OnShuffleEvent);
        EventBus.Subscribe<PieceRotateEvent>(OnShapeRotate);
        EventBus.Subscribe<ComboEvent>(OnCombo);
        EventBus.Subscribe<BombPlacedEvent>(OnBomb);
    }

    public void OnSoundButtonClicked()
    {
        isSoundActive = !isSoundActive;
        soundButtonImage.sprite = isSoundActive ? soundButtonSprites[0] : soundButtonSprites[1];
    }
    private void OnShuffleEvent(ShuffleEvent obj)
    {
        if(!isSoundActive) return;
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.Shuffle]);
    }

    private void OnPiecePlaced(PiecePlacedEvent obj)
    {
        if(!isSoundActive) return;
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.PiecePlaced]);
    }

    private void OnGameOver(GameOverEvent gameOverEvent)
    {
        if(!isSoundActive) return;
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.GameOver]);
    }

    private void OnShapeRotate(PieceRotateEvent pieceRotateEvent)
    {
        if(!isSoundActive) return;
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.PieceRotated]);
    }

    private void OnBomb(BombPlacedEvent pieceRotateEvent)
    {
        if(!isSoundActive) return;
        audioSource.pitch = 1.2f;
        audioSource.PlayOneShot(clips[(int)AudioType.BombPlaced]);
    }

    private void OnCombo(ComboEvent e)
    {
        if(!isSoundActive) return;
        switch (e.ComboCount)
        {
            case 1:
                comboAudio.pitch = 1.1f;
                comboAudio.Play();
                break;
            case 2:
                comboAudio.pitch = 1.2f;
                comboAudio.Play();
                break;
            case 3:
                comboAudio.pitch = 1.3f;
                comboAudio.Play();
                break;
            case 4:
                comboAudio.pitch = 1.4f;
                comboAudio.Play();
                break;
            default:
                comboAudio.pitch = 1.5f;
                comboAudio.Play();
                break;
        }
    }
}

enum AudioType
{
    Shuffle = 0,
    LineCleared = 1,
    PiecePlaced = 2,
    GameOver = 3,
    PieceRotated = 4,
    BombPlaced = 5
}
