using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioSource audioSource;
    void Start()
    {
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Subscribe<LinesClearedEvent>(OnLineCleared);
        EventBus.Subscribe<ShuffleEvent>(OnShuffleEvent);
        EventBus.Subscribe<PieceRotateEvent>(OnShapeRotate);
    }

    private void OnShuffleEvent(ShuffleEvent obj)
    {
        audioSource.PlayOneShot(clips[(int)AudioType.Shuffle]);
    }

    private void OnLineCleared(LinesClearedEvent obj)
    {
        audioSource.PlayOneShot(clips[(int)AudioType.LineCleared]);
    }

    private void OnPiecePlaced(PiecePlacedEvent obj)
    {
        audioSource.PlayOneShot(clips[(int)AudioType.PiecePlaced]);
    }

    private void OnGameOver(GameOverEvent gameOverEvent)
    {
        audioSource.PlayOneShot(clips[(int)AudioType.GameOver]);
    }

    private void OnShapeRotate(PieceRotateEvent pieceRotateEvent)
    {
        audioSource.PlayOneShot(clips[(int)AudioType.PieceRotated]);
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
