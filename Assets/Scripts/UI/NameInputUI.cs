using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Name input UI for submitting scores to leaderboard
/// </summary>
public class NameInputUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TMP_Text completionTimeText;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button skipButton;
    [SerializeField] private LeaderboardUI leaderboardUI; // Direct reference

    [Header("Settings")]
    [SerializeField] private int maxNameLength = 20;

    private float savedTime;
    private string savedLevelId;

    private void Start()
    {
        if (nameInputPanel != null)
            nameInputPanel.SetActive(false);

        if (submitButton != null)
            submitButton.onClick.AddListener(SubmitScore);

        if (skipButton != null)
            skipButton.onClick.AddListener(Skip);

        if (nameInputField != null)
            nameInputField.characterLimit = maxNameLength;
    }

    public void ShowNameInput(float completionTime, string levelId)
    {
        savedTime = completionTime;
        savedLevelId = levelId;

        // Pause the game
        Time.timeScale = 0f;

        if (nameInputPanel != null)
            nameInputPanel.SetActive(true);

        if (completionTimeText != null)
        {
            int minutes = (int)(completionTime / 60f);
            float seconds = completionTime % 60f;
            completionTimeText.text = $"Completion Time: {minutes:00}:{seconds:00.00}";
        }

        if (nameInputField != null)
        {
            nameInputField.text = "";
            nameInputField.Select();
            nameInputField.ActivateInputField();
        }
    }

    public void SubmitScore()
    {
        string playerName = nameInputField != null ? nameInputField.text.Trim() : "Player";

        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Anonymous";
        }

        // Upload to Firebase
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.UploadScore(playerName, savedTime, savedLevelId);
        }

        HidePanel();

        // Resume game time
        Time.timeScale = 1f;

        // Show leaderboard after submitting
        ShowLeaderboard();
    }

    public void Skip()
    {
        HidePanel();

        // Resume game time
        Time.timeScale = 1f;

        // Return to main menu
        ReturnToMenu();
    }

    private void HidePanel()
    {
        if (nameInputPanel != null)
            nameInputPanel.SetActive(false);
    }

    private void ShowLeaderboard()
    {
        if (leaderboardUI != null)
        {
            Debug.Log("Showing leaderboard...");
            leaderboardUI.ShowLeaderboard();
        }
        else
        {
            Debug.LogError("LeaderboardUI reference not assigned in NameInputUI! Assign it in the inspector.");
            ReturnToMenu();
        }
    }

    private void ReturnToMenu()
    {
        // Wait a bit then return to main menu
        Invoke(nameof(LoadMainMenu), 1f);
    }

    private void LoadMainMenu()
    {
        // Make sure time is running before loading scene
        Time.timeScale = 1f;

        // Load scene 0 (should be main menu in build settings)
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
