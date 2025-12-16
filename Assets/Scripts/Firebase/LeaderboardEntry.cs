using System;

/// <summary>
/// Data class for leaderboard entries
/// </summary>
[Serializable]
public class LeaderboardEntry : IComparable<LeaderboardEntry>
{
    public string playerName;
    public float time;
    public long timestamp;

    public LeaderboardEntry()
    {
        playerName = "";
        time = 0f;
        timestamp = 0;
    }

    public LeaderboardEntry(string name, float completionTime)
    {
        playerName = name;
        time = completionTime;
        timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    public int CompareTo(LeaderboardEntry other)
    {
        if (other == null) return 1;

        // Lower time is better (ascending order)
        return time.CompareTo(other.time);
    }

    public string GetFormattedTime()
    {
        int minutes = (int)(time / 60f);
        float seconds = time % 60f;
        return $"{minutes:00}:{seconds:00.00}";
    }
}
