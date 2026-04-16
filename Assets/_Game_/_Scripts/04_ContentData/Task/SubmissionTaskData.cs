using UnityEngine;


[CreateAssetMenu(fileName = "NewSubmissionTask", menuName = "Scriptable Objects/SubmissionTaskData")]
public class SubmissionTaskData : TaskData
{
    [Header("Submission Settings")]
    public CompoundData targetCompound;

    private void Reset()
    {
        type = TaskType.Submission;
    }
}
