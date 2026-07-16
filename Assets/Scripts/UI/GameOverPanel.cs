using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    private void Awake()
    {
        gameObject.SetActive(false);
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
    }

    public void OnRetryClick()
    {
        canvasGroup.alpha = 1;
        canvasGroup.DOFade(0, 0.3f).OnComplete(() =>
            {
                EventBus.Publish(new GameStartedEvent());
                gameObject.SetActive(false);
            }
        );
        
    }

    public void OnGameOver(GameOverEvent gameOverEvent)
    {
        canvasGroup.alpha = 0;
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, 0.3f);
    }
}