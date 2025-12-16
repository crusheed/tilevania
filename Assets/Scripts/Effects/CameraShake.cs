using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Shakes the camera using Cinemachine Impulse for visual impact
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Cinemachine")]
    [SerializeField] private CinemachineImpulseSource impulseSource;

    [Header("Shake Settings")]
    [SerializeField] private float defaultShakeIntensity = 1f;
    [SerializeField] private float defaultShakeDuration = 0.2f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Get or add impulse source
        if (impulseSource == null)
        {
            impulseSource = GetComponent<CinemachineImpulseSource>();
            if (impulseSource == null)
            {
                impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();
            }
        }
    }

    /// <summary>
    /// Trigger camera shake with custom intensity
    /// </summary>
    public void Shake(float duration = -1f, float intensity = -1f)
    {
        if (impulseSource != null)
        {
            float shakeIntensity = intensity > 0 ? intensity : defaultShakeIntensity;

            // Generate impulse
            impulseSource.GenerateImpulse(shakeIntensity);
        }
        else
        {
            Debug.LogWarning("CameraShake: No CinemachineImpulseSource found!");
        }
    }

    /// <summary>
    /// Trigger default camera shake
    /// </summary>
    public void ShakeDefault()
    {
        Shake(defaultShakeDuration, defaultShakeIntensity);
    }
}

