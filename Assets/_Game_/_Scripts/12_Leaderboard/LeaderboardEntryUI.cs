using UnityEngine;
using UnityEngine.UI;

public class LeaderboardEntryUI : MonoBehaviour
{
    [SerializeField] private Text rankText;
    [SerializeField] private Text nameText;
    [SerializeField] private Text levelText;
    [SerializeField] private Text scoreText;

    public void Setup(int rank, string playerName, int playerMap, int playerLevel, int score)
    {
        if (rankText != null)  rankText.text  = rank.ToString();
        if (nameText != null)  nameText.text  = playerName;
        if (levelText != null) levelText.text = $"Level {playerMap}-{playerLevel}";
        if (scoreText != null) scoreText.text = score.ToString();
    }
}
