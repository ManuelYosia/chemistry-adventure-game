using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelId;
    public bool unlockedByDefault;
    public List<QuestionData> questions;
    public DialogueData dialogueData;
    public int timeLimit = 300;
    public int penaltyAmount = 20;
    public int bonusAmount = 60;
}
