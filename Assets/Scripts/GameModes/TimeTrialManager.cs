using TMPro;
using UnityEngine;

/// <summary>
/// Manages time trial mode with timer display
/// </summary>
public class TimeTrialManager : MonoBehaviour
{
    public static TimeTrialManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject timerPanel;
    [SerializeField] private NameInputUI nameInputUI; // Direct reference

    [Header("Settings")]
    [SerializeField] private string currentLevelId = "level1";

    private float currentTime = 0f;
    private bool isRunning = false;
    private bool levelCompleted = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // Only activate if in Time Trial mode
        if (GameModeManager.Instance != null && GameModeManager.Instance.IsTimeTrial())
        {
            StartTimer();
        }
        else
        {
            // Hide timer in normal mode
            if (timerPanel != null)
                timerPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (isRunning && !levelCompleted)
        {
            currentTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    public void StartTimer()
    {
        currentTime = 0f;
        isRunning = true;
        levelCompleted = false;

        if (timerPanel != null)
            timerPanel.SetActive(true);
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void CompleteLevel()
    {
        if (levelCompleted) return;

        // Only show leaderboard in Time Trial mode
        if (GameModeManager.Instance == null || !GameModeManager.Instance.IsTimeTrial())
        {
            Debug.Log("Not in Time Trial mode, skipping name input");
            return;
        }

        levelCompleted = true;
        isRunning = false;

        Debug.Log($"Level completed in {currentTime:F2} seconds!");

        // Show name input UI for leaderboard
        if (nameInputUI != null)
        {
            Debug.Log("NameInputUI found, showing name input panel");
            nameInputUI.ShowNameInput(currentTime, currentLevelId);
        }
        else
        {
            Debug.LogError("NameInputUI reference not assigned in TimeTrialManager! Assign it in the inspector.");
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = (int)(currentTime / 60f);
            float seconds = currentTime % 60f;
            timerText.text = $"Time: {minutes:00}:{seconds:00.00}";
        }
    }

    public float GetCurrentTime() => currentTime;
    public bool IsRunning() => isRunning;
    public string GetLevelId() => currentLevelId;
}
