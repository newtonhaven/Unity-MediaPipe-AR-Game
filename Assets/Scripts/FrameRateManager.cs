using UnityEngine;

public class FrameRateManager : MonoBehaviour
{
    void Awake()
    {
        QualitySettings.vSyncCount = 0;      // vSync can override targetFrameRate
        Application.targetFrameRate = 60;
    }
}