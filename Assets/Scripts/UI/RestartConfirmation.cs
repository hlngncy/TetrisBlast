using UnityEngine;

public class RestartConfirmation : MonoBehaviour
{
    public GameObject panel;
    public GameOverPanel gameOverPanel;
    public void Show()
    {
        if(!GameSession.CanInteract || GameSession.DragOwner!=null) return;
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
    }
    public void Hide()=>panel.SetActive(false);
    public void Confirm(){Hide();gameOverPanel.OnRetryClick();}
}
