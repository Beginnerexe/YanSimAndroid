using UnityEngine;

public class Optimize : MonoBehaviour
{
    [SerializeField] private int targetWidth = 1280;
    [SerializeField] private int targetHeight = 720;
    [SerializeField] private int targetFps = 30;
    [SerializeField] private float lodBias = 0.5f;
    [SerializeField] private bool disableShadows = true;

    void Start()
    {
        // Cap resolution to avoid rendering at native 1080p/4K on phones
        Screen.SetResolution(targetWidth, targetHeight, true);

        // Cap frame rate to reduce heat and stuttering on budget GPUs (e.g. Mali-G52 MC2)
        Application.targetFrameRate = targetFps;
        QualitySettings.vSyncCount = 0;

        // Disable expensive filters and anti-aliasing for mobile performance
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
        QualitySettings.antiAliasing = 0;
        QualitySettings.lodBias = lodBias;

        if (disableShadows)
        {
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.shadowDistance = 0f;
        }
    }
}