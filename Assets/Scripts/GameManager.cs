using System.Collections;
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
            bulletPool = FindObjectOfType<ObjectPool>();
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
        ResetGameManager();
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
}
