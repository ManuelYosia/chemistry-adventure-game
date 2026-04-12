using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "Scriptable Objects/MapData")]
public class MapData : ScriptableObject
{
    public int mapId;
    public string mapName;
    public Sprite thumbnail;
    public List<LevelData> levels;
    public string sceneName;


}
