using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ScaleUpAndDown : MonoBehaviour
{
    void Start()
    {
        transform.DOScale(1.2F, 1F).SetLoops(-1, LoopType.Yoyo);
    }
}
