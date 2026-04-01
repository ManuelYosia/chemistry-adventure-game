using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "ElementData", menuName = "Scriptable Objects/ElementData")]
public class ElementData : ScriptableObject
{
    public int elementId;
    public string elementName;
    public string symbol;
    public int valenceElectrons;
    public Sprite icon;
}
