using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestionTask", menuName = "Scriptable Objects/QuestionTaskData")]
public class QuestionTaskData : TaskData
{
    public QuestionData question;

    private void Reset()
    {
        type = TaskType.AnsweringQuestion;
    }
}
