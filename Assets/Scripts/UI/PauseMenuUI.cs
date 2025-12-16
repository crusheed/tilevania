using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pause menu UI with Resume and Exit options
/// </summary>
public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button exitButton;

    private void Start()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitToMainMenu);
    }

    private void Update()
    {
        // Toggle pause with ESC key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameManager.Instance.IsPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);

        GameManager.Instance.PauseGame();
    }

    public void Resume()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        GameManager.Instance.ResumeGame();
    }

    public void ExitToMainMenu()
    {
        GameManager.Instance.ResumeGame(); // Reset time scale
        SceneTransitionManager.Instance.LoadScene(0); // Load main menu
    }
}
