using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class StartPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        gameObject.SetActive(true);
    }

    public void OnPlayClick()
    {
        canvasGroup.alpha = 1;
        canvasGroup.DOFade(0, 0.3f).OnComplete(() =>
            {
                EventBus.Publish(new GameStartedEvent());
                gameObject.SetActive(false);
            }
        );
    }
}
