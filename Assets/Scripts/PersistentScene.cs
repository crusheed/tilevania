using UnityEngine;

public class PersistentScene : MonoBehaviour
{
    public static PersistentScene Instance { get; private set; }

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

    public void ResetPersistentScene()
    {
        Destroy(gameObject);
    }
}