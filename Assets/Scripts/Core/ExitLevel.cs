using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitLevel : MonoBehaviour
{
    [SerializeField] private float waitTimeForExit = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Complete time trial if active
            if (TimeTrialManager.Instance != null)
            {
                TimeTrialManager.Instance.CompleteLevel();
            }

            StartCoroutine(NextLevel());
        }
    }

    private IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(waitTimeForExit);

        // Check if we're in Time Trial mode
        bool isTimeTrial = GameModeManager.Instance != null && GameModeManager.Instance.IsTimeTrial();

        if (isTimeTrial)
        {
            // Time Trial: The name input UI will be shown by TimeTrialManager
            // After submitting, the leaderboard will be shown
            // The leaderboard's back button will return to menu
            // So we don't need to do anything here
        }
        else
        {
            // Normal Mode: Continue to next level
            int totalScenes = SceneManager.sceneCountInBuildSettings;
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentSceneIndex + 1;

            if (currentSceneIndex < totalScenes - 1)
            {
                SceneTransitionManager.Instance.LoadScene(nextSceneIndex);
            }
            else
            {
                // Completed all levels, return to main menu
                SceneTransitionManager.Instance.LoadScene("MainMenu");
            }
        }
    }
}

