using UnityEngine;

public class MobileOptimizer : MonoBehaviour
{
    [Header("Frame Rate")]
    [Tooltip("30 = hemat baterai stabil, 60 = lebih smooth tapi boros")]
    public int targetFPS = 30;

    [Header("Shadow")]
    [Tooltip("Matikan shadow = penghematan GPU terbesar di mobile")]
    public bool disableShadows = true;
    [Tooltip("Jarak shadow dirender. Lebih kecil = lebih hemat")]
    public float shadowDistance = 25f;

    [Header("Texture")]
    [Tooltip("Half = texture resolusi setengah, lebih hemat memory")]
    public bool halfTexture = true;

    [Header("Lainnya")]
    public bool disableAntiAliasing = true;
    public bool disableVSync = true;

    void Awake()
    {
        // Frame rate
        Application.targetFrameRate = targetFPS;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // VSync (harus mati agar targetFrameRate aktif)
        if (disableVSync)
            QualitySettings.vSyncCount = 0;

        // Shadow
        if (disableShadows)
            QualitySettings.shadows = ShadowQuality.Disable;

        QualitySettings.shadowDistance = shadowDistance;

        // Anti aliasing
        if (disableAntiAliasing)
            QualitySettings.antiAliasing = 0;

        // Texture
        if (halfTexture)
            QualitySettings.globalTextureMipmapLimit = 1; // 0=full, 1=half, 2=quarter

        // Physics — kurangi iterasi solver (default 6, mobile cukup 4)
        Physics.defaultSolverIterations = 4;
        Physics.defaultSolverVelocityIterations = 1;

        // Matikan auto-sync transform (hemat CPU)
        Physics.simulationMode = SimulationMode.FixedUpdate;

        Debug.Log("[MobileOptimizer] Applied. FPS target: " + targetFPS);
    }
}
