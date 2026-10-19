using UnityEngine;

[ExecuteAlways]
public class PolishLayout : MonoBehaviour
{
    public RectTransform content;
    public static float ContentScale { get; private set; } = 1;
    private Vector2 lastSize;
    private Rect lastSafe;
    private void OnEnable() => Refresh();
    private void LateUpdate()
    {
        var root = (RectTransform)transform;
        if (root.rect.size != lastSize || Screen.safeArea != lastSafe) Refresh();
    }
    public void Refresh()
    {
        if (content == null) return;
        var root = (RectTransform)transform;
        lastSize = root.rect.size;
        lastSafe = Screen.safeArea;
        Rect area = new Rect(0,0,1,1);
        var canvas = GetComponent<Canvas>();
        bool renderingPreview = canvas != null && canvas.worldCamera != null && canvas.worldCamera.targetTexture != null;
        if (Application.isPlaying && !renderingPreview && Screen.width > 0 && Screen.height > 0)
            area = new Rect(lastSafe.x/Screen.width,lastSafe.y/Screen.height,lastSafe.width/Screen.width,lastSafe.height/Screen.height);
        float scale = Mathf.Min(lastSize.x*area.width/1080f,lastSize.y*area.height/1920f);
        ContentScale = Mathf.Max(.01f,scale);
        content.anchorMin = content.anchorMax = area.center;
        content.sizeDelta = new Vector2(1080,1920);
        content.anchoredPosition = Vector2.zero;
        content.localScale = Vector3.one*ContentScale;
    }
}
