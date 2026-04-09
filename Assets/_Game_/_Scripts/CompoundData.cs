using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CompoundData", menuName = "Scriptable Objects/CompoundData")]
public class CompoundData : ScriptableObject
{
    public int compoundId;
    public string compoundName;
    public string formula;
    public string bondType;
    public List<ElementData> elements;
    public Sprite icon;
    
    [Header("Centrality Approach")]
    public List<ElementData> centralElements;
    public List<ElementData> peripheralElements;
}
