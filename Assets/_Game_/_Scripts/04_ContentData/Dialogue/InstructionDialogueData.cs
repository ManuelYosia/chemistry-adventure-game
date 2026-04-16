using UnityEngine;

[CreateAssetMenu(fileName = "NewInstructionDialogue", menuName = "Scriptable Objects/InstructionDialogueData")]
public class InstructionDialogueData : DialogueData
{
    public DialogueData nextDialogue;
    public TaskData taskToAssign;
    public DialogueData waitingDialogue;

}