using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Counter : MonoBehaviour
{
    public int whiteWin;
    public int blackWin;
    public static Counter Instance;

    // Queue to track the last 1000 games (1 = white win, 0 = black win)
    private Queue<int> recentResults = new Queue<int>();
    private const int maxRecentGames = 1000;

    // Properties to expose recent win statistics
    public int RecentWhiteWins => recentResults.Count(r => r == 1);
    public int RecentBlackWins => recentResults.Count(r => r == 0);
    public int RecentGamesCount => recentResults.Count;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public void BlackWon()
    {
        blackWin++;

        // Add to recent results (0 = black win)
        AddRecentResult(0);

        PrintResults();
    }

    public void WhiteWon()
    {
        whiteWin++;

        // Add to recent results (1 = white win)
        AddRecentResult(1);

        PrintResults();
    }

    private void AddRecentResult(int winner)
    {
        // Add the result to our queue
        recentResults.Enqueue(winner);

        // If we exceed our max count, remove the oldest result
        if (recentResults.Count > maxRecentGames)
        {
            recentResults.Dequeue();
        }
    }

    public void PrintResults()
    {
        //Debug.Log($"White win: {whiteWin}, Black win: {blackWin}");
        //Debug.Log($"Recent 1000 games - White: {RecentWhiteWins}, Black: {RecentBlackWins}");
    }

    private void OnDestroy()
    {
        Debug.ClearDeveloperConsole();
        PrintResults();
    }
}