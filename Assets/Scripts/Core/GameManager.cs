using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int score = 0;
    [SerializeField] private int lives = 3;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private ObjectPool bulletPool;
    public ObjectPool BulletPool => bulletPool;

    // Power-up tracking
    private HashSet<string> unlockedPowerUps = new HashSet<string>();

    // Pause state
    private bool isPaused = false;
    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (bulletPool == null)
            bulletPool = FindFirstObjectByType<ObjectPool>();
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void TakeDamage(int amount)
    {
        if (lives > 0)
        {
            StartCoroutine(ReloadCurrentSceneAfterDelay(1.5f));
            lives -= amount;
            if (livesText != null)
                livesText.text = "Lives: " + lives;
        }

        if (lives <= 0)
            Die();
    }

    public void Die()
    {
        // Trigger Game Over UI
        GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>();
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver(score);
        }
        else
        {
            // Fallback if no Game Over UI
            ResetGameManager();
        }
    }

    private IEnumerator ReloadCurrentSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Scene currentScene = SceneManager.GetActiveScene();
        SceneTransitionManager.Instance.LoadScene(currentScene.name);
    }

    private void ResetGameManager()
    {
        Destroy(gameObject);
        SceneManager.LoadScene(0);
        PersistentScene.Instance.ResetPersistentScene();
    }

    // Power-Up System
    public void UnlockPowerUp(string powerUpId)
    {
        if (!unlockedPowerUps.Contains(powerUpId))
        {
            unlockedPowerUps.Add(powerUpId);
            Debug.Log($"Power-up unlocked: {powerUpId}");
        }
    }

    public bool IsPowerUpUnlocked(string powerUpId)
    {
        return unlockedPowerUps.Contains(powerUpId);
    }

    // Pause System
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public int GetScore() => score;
    public int GetLives() => lives;

    public void ResetGame()
    {
        score = 0;
        lives = 3;
        unlockedPowerUps.Clear();
        ResetGameManager();
    }
}
