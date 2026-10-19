using UnityEngine;
using UnityEngine.Advertisements;

public class AdsInitializer : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] private string _androidGameId;
    [SerializeField] private string _iOSGameId;
    [SerializeField] private bool _testMode = true;
    private bool initializing;
    private float retryAt;
    private int failures;
    private void Start() => InitializeAds();
    private void Update()
    {
        if (failures > 0 && failures <= 3 && Time.unscaledTime >= retryAt) InitializeAds();
    }
    public void InitializeAds()
    {
        if (initializing || Advertisement.isInitialized || !Advertisement.isSupported) return;
        string id = Application.platform == RuntimePlatform.IPhonePlayer ? _iOSGameId : _androidGameId;
        if (string.IsNullOrWhiteSpace(id)) return;
        initializing = true;
        Advertisement.Initialize(id, _testMode, this);
    }
    public void OnInitializationComplete()
    {
        if (this == null) return;
        initializing = false;
        failures = 0;
    }
    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        if (this == null) return;
        initializing = false;
        failures++;
        retryAt = Time.unscaledTime + Mathf.Min(60, 5 * Mathf.Pow(2, failures - 1));
        Debug.LogWarning($"Ads initialization failed: {error}: {message}");
    }
}
