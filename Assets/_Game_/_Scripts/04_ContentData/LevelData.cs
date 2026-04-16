using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelId;
    public bool unlockedByDefault;
    [Header("Level Progress")]
    public TaskData initialTask;
    

    public int timeLimit = 300;
    public int penaltyAmount = 20;
    public int bonusAmount = 60;
}
