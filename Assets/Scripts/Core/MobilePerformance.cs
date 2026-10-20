using UnityEngine;

public static class MobilePerformance
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Configure()
    {
        if (!Application.isMobilePlatform) return;
        // Let the mobile frame pacer target 60 rather than Unity's default 30.
        // High-refresh devices should not spend extra battery rendering this UI puzzle at 120+.
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}
