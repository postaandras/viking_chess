using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Counter))]
public class CounterEditor : Editor
{
    private const float BarHeight = 20f;
    private const float LabelHeight = 18f;
    private readonly Color whiteTeamColor = new Color(0.9f, 0.9f, 0.9f);
    private readonly Color blackTeamColor = new Color(0.3f, 0.3f, 0.3f);
    private readonly Color recentWhiteColor = new Color(0.7f, 0.8f, 1.0f); // Light blue for recent white wins
    private readonly Color recentBlackColor = new Color(0.4f, 0.4f, 0.5f); // Dark blue for recent black wins

    public override void OnInspectorGUI()
    {
        // Draw the default inspector
        DrawDefaultInspector();

        Counter counter = (Counter)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Win Statistics", EditorStyles.boldLabel);

        // Calculate the percentages
        int totalGames = counter.whiteWin + counter.blackWin;
        float whitePercentage = totalGames > 0 ? (float)counter.whiteWin / totalGames : 0f;
        float blackPercentage = totalGames > 0 ? (float)counter.blackWin / totalGames : 0f;

        // Draw percentage labels
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"White: {whitePercentage:P1}", GUILayout.Width(100));
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Black: {blackPercentage:P1}", GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();

        // Create a rect for the entire bar
        Rect barRect = EditorGUILayout.GetControlRect(false, BarHeight);

        if (totalGames > 0)
        {
            // Draw white side
            Rect whiteRect = new Rect(barRect.x, barRect.y, barRect.width * whitePercentage, barRect.height);
            EditorGUI.DrawRect(whiteRect, whiteTeamColor);

            // Draw black side
            Rect blackRect = new Rect(barRect.x + whiteRect.width, barRect.y, barRect.width * blackPercentage, barRect.height);
            EditorGUI.DrawRect(blackRect, blackTeamColor);

            // Draw border
            EditorGUI.DrawRect(new Rect(barRect.x, barRect.y, barRect.width, 1), Color.black);
            EditorGUI.DrawRect(new Rect(barRect.x, barRect.y + barRect.height - 1, barRect.width, 1), Color.black);
            EditorGUI.DrawRect(new Rect(barRect.x, barRect.y, 1, barRect.height), Color.black);
            EditorGUI.DrawRect(new Rect(barRect.x + barRect.width - 1, barRect.y, 1, barRect.height), Color.black);
        }
        else
        {
            // Draw empty bar
            EditorGUI.DrawRect(barRect, Color.gray);

            // Draw "No Games" text
            GUIStyle centeredStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            EditorGUI.LabelField(barRect, "No Games Played", centeredStyle);
        }

        // Draw game counts
        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"White Wins: {counter.whiteWin}", GUILayout.Width(120));
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Black Wins: {counter.blackWin}", GUILayout.Width(120));
        EditorGUILayout.EndHorizontal();

        // Total games
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField($"Total Games: {totalGames}", EditorStyles.boldLabel);

        // RECENT GAMES SECTION (LAST 1000)
        EditorGUILayout.Space(15);
        EditorGUILayout.LabelField("Recent Games Statistics (Last 1000)", EditorStyles.boldLabel);

        // Get recent game statistics
        int recentWhiteWins = counter.RecentWhiteWins;
        int recentBlackWins = counter.RecentBlackWins;
        int recentGamesCount = counter.RecentGamesCount;

        float recentWhitePercentage = recentGamesCount > 0 ? (float)recentWhiteWins / recentGamesCount : 0f;
        float recentBlackPercentage = recentGamesCount > 0 ? (float)recentBlackWins / recentGamesCount : 0f;

        // Draw recent percentage labels with different colors
        EditorGUILayout.BeginHorizontal();
        GUIStyle whiteStyle = new GUIStyle(EditorStyles.label);
        whiteStyle.normal.textColor = Color.blue;
        GUIStyle blackStyle = new GUIStyle(EditorStyles.label);
        blackStyle.normal.textColor = new Color(0.4f, 0.4f, 0.6f);

        EditorGUILayout.LabelField($"White: {recentWhitePercentage:P1}", whiteStyle, GUILayout.Width(100));
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Black: {recentBlackPercentage:P1}", blackStyle, GUILayout.Width(100));
        EditorGUILayout.EndHorizontal();

        // Create a rect for the recent games bar
        Rect recentBarRect = EditorGUILayout.GetControlRect(false, BarHeight);

        if (recentGamesCount > 0)
        {
            // Draw recent white side
            Rect recentWhiteRect = new Rect(recentBarRect.x, recentBarRect.y, recentBarRect.width * recentWhitePercentage, recentBarRect.height);
            EditorGUI.DrawRect(recentWhiteRect, recentWhiteColor);

            // Draw recent black side
            Rect recentBlackRect = new Rect(recentBarRect.x + recentWhiteRect.width, recentBarRect.y, recentBarRect.width * recentBlackPercentage, recentBarRect.height);
            EditorGUI.DrawRect(recentBlackRect, recentBlackColor);

            // Draw border
            EditorGUI.DrawRect(new Rect(recentBarRect.x, recentBarRect.y, recentBarRect.width, 1), Color.black);
            EditorGUI.DrawRect(new Rect(recentBarRect.x, recentBarRect.y + recentBarRect.height - 1, recentBarRect.width, 1), Color.black);
            EditorGUI.DrawRect(new Rect(recentBarRect.x, recentBarRect.y, 1, recentBarRect.height), Color.black);
            EditorGUI.DrawRect(new Rect(recentBarRect.x + recentBarRect.width - 1, recentBarRect.y, 1, recentBarRect.height), Color.black);
        }
        else
        {
            // Draw empty bar
            EditorGUI.DrawRect(recentBarRect, Color.gray);

            // Draw "No Recent Games" text
            GUIStyle centeredStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            EditorGUI.LabelField(recentBarRect, "No Recent Games Played", centeredStyle);
        }

        // Draw recent game counts
        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"Recent White Wins: {recentWhiteWins}", GUILayout.Width(150));
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Recent Black Wins: {recentBlackWins}", GUILayout.Width(150));
        EditorGUILayout.EndHorizontal();

        // Recent games counter
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField($"Games in Recent History: {recentGamesCount}/{counter.GetType().GetField("maxRecentGames").GetValue(counter)}", EditorStyles.boldLabel);
    }
}