using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestionData", menuName = "Scriptable Objects/QuestionData")]
public class QuestionData : ScriptableObject
{
    [TextArea(3, 5)] public string questionText;
    public string hintText;
    public bool completesLevelOnRightAnswer;
    
    [Header("Multiple Choice Settings")]
    public List<string> options;
    public int correctOptionIndex;
}
