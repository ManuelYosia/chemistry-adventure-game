using UnityEngine;

[CreateAssetMenu(fileName = "QuestionData", menuName = "Scriptable Objects/QuestionData")]
public class QuestionData : ScriptableObject
{
    public int QuestionID;
    public string questionText;
    public string hintText;
    public string correctAnswer;
    public CompoundData targetCompound;
}
