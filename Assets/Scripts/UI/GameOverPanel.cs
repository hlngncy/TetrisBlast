using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private InterstitialAds interstitialAds;

    private void Awake()
    {
        gameObject.SetActive(false);
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        interstitialAds.LoadAd();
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
        interstitialAds.LoadAd();
        
    }

    public void OnGameOver(GameOverEvent gameOverEvent)
    {
        canvasGroup.alpha = 0;
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, 0.3f);
        int random = Random.Range(0, 4);
        if (random == 1)
        {
            interstitialAds.ShowAd();
        }
    }
}