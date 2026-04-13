using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public int rank;
    public string username;
    public int total_score;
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
    [SerializeField] private GameObject entryPrefab;

    [Header("Settings")]
    [SerializeField] private int displayLimit = 10;

    private void Start()
    {
        if (leaderboardPanel != null)
        {
            // If the panel starts active, fetch data immediately
            if (leaderboardPanel.activeSelf)
            {
                FetchGlobalLeaderboard();
            }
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

        // Clear existing entries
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
        if (entryContainer == null || entryPrefab == null) return;

        foreach (var entry in entries)
        {
            GameObject newEntry = Instantiate(entryPrefab, entryContainer);
            LeaderboardEntryUI entryUI = newEntry.GetComponent<LeaderboardEntryUI>();
            if (entryUI != null)
            {
                entryUI.Setup(entry.rank, entry.username, entry.total_score);
            }
        }
    }
}
