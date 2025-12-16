using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays global leaderboard with top scores
/// </summary>
public class LeaderboardUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private Transform entryContainer;
    [SerializeField] private GameObject entryPrefab;
    [SerializeField] private Button refreshButton;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text loadingText;

    [Header("Settings")]
    [SerializeField] private string levelId = "level1";
    [SerializeField] private int topCount = 10;

    private List<GameObject> entryObjects = new List<GameObject>();
    private bool shownAfterTimeTrial = false;

    private void Start()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);

        if (refreshButton != null)
            refreshButton.onClick.AddListener(RefreshLeaderboard);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackButton);
    }

    public void ShowLeaderboard()
    {
        // Check if we're showing this after a time trial completion
        shownAfterTimeTrial = GameModeManager.Instance != null && GameModeManager.Instance.IsTimeTrial();

        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(true);

        RefreshLeaderboard();
    }

    public void HideLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);

        shownAfterTimeTrial = false;
    }

    private void OnBackButton()
    {
        HideLeaderboard();

        // If shown after time trial, return to main menu
        if (shownAfterTimeTrial)
        {
            // Make sure time is running
            Time.timeScale = 1f;
            // Load scene 0 (main menu)
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }

    public void RefreshLeaderboard()
    {
        if (loadingText != null)
        {
            loadingText.gameObject.SetActive(true);
            loadingText.text = "Loading...";
        }

        // Clear existing entries
        foreach (GameObject obj in entryObjects)
        {
            Destroy(obj);
        }
        entryObjects.Clear();

        // Fetch from Firebase
        if (FirebaseManager.Instance != null && FirebaseManager.Instance.IsInitialized())
        {
            FirebaseManager.Instance.FetchTopScores(levelId, topCount, OnScoresFetched);
        }
        else
        {
            if (loadingText != null)
            {
                loadingText.text = "Firebase not initialized";
            }
        }
    }

    private void OnScoresFetched(List<LeaderboardEntry> entries)
    {
        if (loadingText != null)
            loadingText.gameObject.SetActive(false);

        if (entries == null || entries.Count == 0)
        {
            if (loadingText != null)
            {
                loadingText.gameObject.SetActive(true);
                loadingText.text = "No scores yet!";
            }
            return;
        }

        // Create UI entries
        for (int i = 0; i < entries.Count; i++)
        {
            CreateLeaderboardEntry(i + 1, entries[i]);
        }
    }

    private void CreateLeaderboardEntry(int rank, LeaderboardEntry entry)
    {
        if (entryPrefab == null || entryContainer == null) return;

        GameObject entryObj = Instantiate(entryPrefab, entryContainer);
        entryObjects.Add(entryObj);

        // Find text components (assuming prefab has these)
        TMP_Text[] texts = entryObj.GetComponentsInChildren<TMP_Text>();
        if (texts.Length >= 3)
        {
            texts[0].text = rank.ToString();
            texts[1].text = entry.playerName;
            texts[2].text = entry.GetFormattedTime();
        }
    }
}
