using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Level Scene Names")]
    [SerializeField] private string firstLevelSceneName = "Level1";
    [SerializeField] private string timeTrialLevelSceneName = "Level1"; // Can be different level for time trial

    /// <summary>
    /// Start Normal Mode - begins at first level and progresses through all levels
    /// </summary>
    public void PlayNormalMode()
    {
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.StartNormalMode();
        }
        SceneTransitionManager.Instance.LoadScene(firstLevelSceneName);
    }

    /// <summary>
    /// Start Time Trial Mode - loads specific time trial level
    /// </summary>
    public void PlayTimeTrialMode()
    {
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.StartTimeTrialMode();
        }
        SceneTransitionManager.Instance.LoadScene(timeTrialLevelSceneName);
    }

    /// <summary>
    /// Show Global Ranking
    /// </summary>
    public void ShowRanking()
    {
        LeaderboardUI leaderboard = FindFirstObjectByType<LeaderboardUI>();
        if (leaderboard != null)
        {
            leaderboard.ShowLeaderboard();
        }
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
