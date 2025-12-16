using UnityEngine;

/// <summary>
/// Manages game mode selection (Normal or Time Trial)
/// </summary>
public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance { get; private set; }

    public enum GameMode
    {
        Normal,
        TimeTrial
    }

    [Header("Current Mode")]
    [SerializeField] private GameMode currentMode = GameMode.Normal;

    public GameMode CurrentMode => currentMode;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Set game mode (call from main menu)
    /// </summary>
    public void SetGameMode(GameMode mode)
    {
        currentMode = mode;
        Debug.Log($"Game mode set to: {mode}");
    }

    /// <summary>
    /// Start Normal Mode
    /// </summary>
    public void StartNormalMode()
    {
        SetGameMode(GameMode.Normal);
    }

    /// <summary>
    /// Start Time Trial Mode
    /// </summary>
    public void StartTimeTrialMode()
    {
        SetGameMode(GameMode.TimeTrial);
    }

    public bool IsTimeTrial()
    {
        return currentMode == GameMode.TimeTrial;
    }

    public bool IsNormal()
    {
        return currentMode == GameMode.Normal;
    }
}
