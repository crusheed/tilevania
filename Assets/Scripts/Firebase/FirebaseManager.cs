using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using UnityEngine;

/// <summary>
/// Manages Firebase operations for leaderboard
/// </summary>
public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }

    private DatabaseReference databaseReference;
    private FirebaseAuth auth;
    private bool isInitialized = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                databaseReference = FirebaseDatabase.DefaultInstance.RootReference;

                // Sign in anonymously
                SignInAnonymously();

                Debug.Log("Firebase initialized successfully!");
            }
            else
            {
                Debug.LogError($"Could not resolve Firebase dependencies: {task.Result}");
            }
        });
    }

    private void SignInAnonymously()
    {
        auth.SignInAnonymouslyAsync().ContinueWith(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("Anonymous sign-in was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError($"Anonymous sign-in failed: {task.Exception}");
                return;
            }

            FirebaseUser user = task.Result.User;
            isInitialized = true;
            Debug.Log($"Signed in anonymously with user ID: {user.UserId}");
        });
    }

    /// <summary>
    /// Upload player time to leaderboard
    /// </summary>
    public void UploadScore(string playerName, float time, string levelId)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Firebase not initialized yet!");
            return;
        }

        LeaderboardEntry entry = new LeaderboardEntry(playerName, time);
        string json = JsonUtility.ToJson(entry);

        // Generate unique key for this entry
        string key = databaseReference.Child("leaderboard").Child(levelId).Push().Key;

        databaseReference.Child("leaderboard").Child(levelId).Child(key).SetRawJsonValueAsync(json).ContinueWith(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("Score uploaded successfully!");
            }
            else
            {
                Debug.LogError($"Failed to upload score: {task.Exception}");
            }
        });
    }

    /// <summary>
    /// Fetch top N scores from leaderboard
    /// </summary>
    public void FetchTopScores(string levelId, int count, System.Action<List<LeaderboardEntry>> callback)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Firebase not initialized yet!");
            callback?.Invoke(new List<LeaderboardEntry>());
            return;
        }

        databaseReference.Child("leaderboard").Child(levelId)
            .OrderByChild("time")
            .LimitToFirst(count)
            .GetValueAsync().ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError($"Failed to fetch scores: {task.Exception}");
                    callback?.Invoke(new List<LeaderboardEntry>());
                    return;
                }

                if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

                    foreach (DataSnapshot childSnapshot in snapshot.Children)
                    {
                        string json = childSnapshot.GetRawJsonValue();
                        LeaderboardEntry entry = JsonUtility.FromJson<LeaderboardEntry>(json);
                        entries.Add(entry);
                    }

                    // Sort by time (ascending)
                    entries.Sort();

                    callback?.Invoke(entries);
                }
            });
    }

    public bool IsInitialized() => isInitialized;
}
