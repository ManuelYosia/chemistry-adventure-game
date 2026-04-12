using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ElementDialogueTrigger
{
    public ElementData element;
    public DialogueData dialogue;
}

[System.Serializable]
public class CompoundDialogueTrigger
{
    public CompoundData compound;
    public DialogueData dialogue;
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelId;
    public bool unlockedByDefault;
    public DialogueData dialogueData;
    
    [Header("Event Triggers")]
    public List<ElementDialogueTrigger> elementTriggers;
    public List<CompoundDialogueTrigger> compoundTriggers;

    public int timeLimit = 300;
    public int penaltyAmount = 20;
    public int bonusAmount = 60;
}
