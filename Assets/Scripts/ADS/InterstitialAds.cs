using UnityEngine;
using UnityEngine.Advertisements;

public class InterstitialAds : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] private string _androidAdUnitId = "Interstitial_Android";
    [SerializeField] private string _iOSAdUnitId = "Interstitial_iOS";
    public enum AdState { Idle, Loading, Ready, Showing }
    public AdState State { get; private set; }
    public bool IsShowing => State == AdState.Showing;
    public IInterstitialAdClient Client { get; set; } = new UnityInterstitialAdClient();
    private string adUnitId;
    private bool requested;
    private float retryAt;
    private int failures;
    private void Awake() => adUnitId = Application.platform == RuntimePlatform.IPhonePlayer ? _iOSAdUnitId : _androidAdUnitId;
    private void Start() => LoadAd();
    private void Update() => TryLoad();
    public void LoadAd() { requested = true; TryLoad(); }
    private void TryLoad()
    {
        if (!requested || State != AdState.Idle || !Client.IsInitialized || !Client.IsSupported ||
            Time.unscaledTime < retryAt || string.IsNullOrWhiteSpace(adUnitId)) return;
        State = AdState.Loading;
        Client.Load(adUnitId, this);
    }
    public void ShowAd()
    {
        // Never queue a surprise ad to appear after the player has retried.
        if (State != AdState.Ready || !Client.IsInitialized || !Client.IsSupported) return;
        State = AdState.Showing;
        Client.Show(adUnitId, this);
    }
    public void OnUnityAdsAdLoaded(string id)
    {
        if (this == null || id != adUnitId || State != AdState.Loading) return;
        State = AdState.Ready;
        failures = 0;
    }
    public void OnUnityAdsFailedToLoad(string id, UnityAdsLoadError error, string message)
    {
        if (this == null || id != adUnitId || State != AdState.Loading) return;
        ScheduleRetry();
        Debug.LogWarning($"Ad load failed: {error}: {message}");
    }
    private void ScheduleRetry()
    {
        State = AdState.Idle;
        failures++;
        retryAt = Time.unscaledTime + Mathf.Min(60, 5 * Mathf.Pow(2, Mathf.Min(failures - 1, 4)));
    }
    public void OnUnityAdsShowFailure(string id, UnityAdsShowError error, string message)
    {
        if (this == null || id != adUnitId || State != AdState.Showing) return;
        ScheduleRetry();
        Debug.LogWarning($"Ad show failed: {error}: {message}");
    }
    public void OnUnityAdsShowStart(string id) { }
    public void OnUnityAdsShowClick(string id) { }
    public void OnUnityAdsShowComplete(string id, UnityAdsShowCompletionState state)
    {
        if (this == null || id != adUnitId || State != AdState.Showing) return;
        State = AdState.Idle;
        retryAt = 0;
        LoadAd();
    }
}

// Small SDK seam allows lifecycle tests without network requests or real ads.
public interface IInterstitialAdClient
{
    bool IsInitialized { get; }
    bool IsSupported { get; }
    void Load(string id, IUnityAdsLoadListener listener);
    void Show(string id, IUnityAdsShowListener listener);
}
public sealed class UnityInterstitialAdClient : IInterstitialAdClient
{
    public bool IsInitialized => Advertisement.isInitialized;
    public bool IsSupported => Advertisement.isSupported;
    public void Load(string id, IUnityAdsLoadListener listener) => Advertisement.Load(id, listener);
    public void Show(string id, IUnityAdsShowListener listener) => Advertisement.Show(id, listener);
}
