using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string username;
    public int total_score;
    public int total_stars;
    public int highest_unlocked_map_id;
    public int highest_unlocked_level_id;

    // Assigned client-side after sorting
    [NonSerialized] public int rank;
}

[Serializable]
public class LeaderboardResponse
{
    public string status;
    public string message;
    public List<LeaderboardEntry> data;
}

public class LeaderboardUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private Transform entryContainer;

    [Header("Entry Prefabs (by Rank)")]
    [SerializeField] private GameObject entryPrefabRank1;
    [SerializeField] private GameObject entryPrefabRank2;
    [SerializeField] private GameObject entryPrefabRank3;
    [SerializeField] private GameObject entryPrefabDefault;

    [Header("Settings")]
    [SerializeField] private int displayLimit = 10;

    private void Start()
    {
        if (leaderboardPanel != null && leaderboardPanel.activeSelf)
        {
            FetchGlobalLeaderboard();
        }
    }

    public void OpenLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
            FetchGlobalLeaderboard();
        }
    }

    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }
    }

    public void FetchGlobalLeaderboard()
    {
        if (Main.ApiManager == null) return;

        foreach (Transform child in entryContainer)
        {
            Destroy(child.gameObject);
        }

        StartCoroutine(Main.ApiManager.GetGlobalLeaderboard<LeaderboardResponse>(displayLimit, (response) =>
        {
            if (response.status == "success")
            {
                PopulateLeaderboard(response.data);
            }
            else
            {
                Debug.LogError("LeaderboardUI: Failed to fetch leaderboard: " + response.message);
            }
        }));
    }

    private void PopulateLeaderboard(List<LeaderboardEntry> entries)
    {
        if (entryContainer == null) return;

        // Sort highest to lowest score
        entries.Sort((a, b) => b.total_score.CompareTo(a.total_score));

        // Assign rank based on sorted position
        for (int i = 0; i < entries.Count; i++)
        {
            entries[i].rank = i + 1;
        }

        foreach (var entry in entries)
        {
            GameObject prefab = GetPrefabForRank(entry.rank);
            if (prefab == null) continue;

            GameObject newEntry = Instantiate(prefab, entryContainer);
            LeaderboardEntryUI entryUI = newEntry.GetComponent<LeaderboardEntryUI>();
            if (entryUI != null)
            {
                entryUI.Setup(entry.rank, entry.username, entry.highest_unlocked_map_id, entry.highest_unlocked_level_id, entry.total_score);
            }
        }
    }

    private GameObject GetPrefabForRank(int rank)
    {
        return rank switch
        {
            1 => entryPrefabRank1 != null ? entryPrefabRank1 : entryPrefabDefault,
            2 => entryPrefabRank2 != null ? entryPrefabRank2 : entryPrefabDefault,
            3 => entryPrefabRank3 != null ? entryPrefabRank3 : entryPrefabDefault,
            _ => entryPrefabDefault
        };
    }
}
