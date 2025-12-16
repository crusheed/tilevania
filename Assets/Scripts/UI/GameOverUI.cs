using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Game Over screen displayed when player runs out of lives
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button mainMenuButton;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (retryButton != null)
            retryButton.onClick.AddListener(Retry);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ExitToMainMenu);
    }

    public void ShowGameOver(int finalScore)
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + finalScore;

        Time.timeScale = 0f; // Pause game
    }

    public void Retry()
    {
        Time.timeScale = 1f; // Resume time
        GameManager.Instance.ResetGame();
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f; // Resume time
        SceneTransitionManager.Instance.LoadScene(0);
    }
}
