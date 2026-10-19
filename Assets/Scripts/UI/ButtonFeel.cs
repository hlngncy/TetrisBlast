using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonFeel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private Tween tween;
    public void OnPointerDown(PointerEventData e)
    {
        var b=GetComponent<Button>();
        if(b!=null && !b.IsInteractable()) return;
        tween?.Kill();
        tween=transform.DOScale(.96f,.09f).SetUpdate(true);
        SoundManager.PlayTap();
    }
    public void OnPointerUp(PointerEventData e) => Restore();
    public void OnPointerExit(PointerEventData e) => Restore();
    private void Restore() { tween?.Kill(); tween=transform.DOScale(1,.16f).SetEase(Ease.OutCubic).SetUpdate(true); }
    private void OnDisable() { tween?.Kill(); transform.localScale=Vector3.one; }
}
