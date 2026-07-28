using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource comboAudio;
    void Start()
    {
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        //EventBus.Subscribe<LinesClearedEvent>(OnLineCleared);
        EventBus.Subscribe<ShuffleEvent>(OnShuffleEvent);
        EventBus.Subscribe<PieceRotateEvent>(OnShapeRotate);
        EventBus.Subscribe<ComboEvent>(OnCombo);
    }

    private void OnShuffleEvent(ShuffleEvent obj)
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.Shuffle]);
    }

    private void OnLineCleared(LinesClearedEvent obj)
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.LineCleared]);
    }

    private void OnPiecePlaced(PiecePlacedEvent obj)
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.PiecePlaced]);
    }

    private void OnGameOver(GameOverEvent gameOverEvent)
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.GameOver]);
    }

    private void OnShapeRotate(PieceRotateEvent pieceRotateEvent)
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clips[(int)AudioType.PieceRotated]);
    }

    private void OnCombo(ComboEvent e)
    {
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
}
