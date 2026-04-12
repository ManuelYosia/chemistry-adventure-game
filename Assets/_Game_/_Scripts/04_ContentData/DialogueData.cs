using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueEntry
{
    public string characterName;
    public Sprite characterSprite;
    [TextArea(3, 10)]
    public string dialogueText;
}

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Scriptable Objects/DialogueData")]
public class DialogueData : ScriptableObject
{
    public List<DialogueEntry> dialogueEntries;

    [Header("End of Dialogue Triggers")]
    public TaskData taskToAssign;
    public QuestionData quizToTrigger;
    public bool completesLevelOnEnd;
}
