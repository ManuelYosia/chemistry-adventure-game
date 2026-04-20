using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioLibrary", menuName = "ChemistryGame/Audio/AudioLibrary")]
public class AudioLibrary : ScriptableObject
{
    [System.Serializable]
    public struct AudioMapping
    {
        public string id;
        public AudioData audioData;
    }

    [SerializeField] private List<AudioMapping> audioMappings = new List<AudioMapping>();

    private Dictionary<string, AudioData> libraryDict;

    private void Initialize()
    {
        libraryDict = new Dictionary<string, AudioData>();
        foreach (var mapping in audioMappings)
        {
            if (!string.IsNullOrEmpty(mapping.id) && mapping.audioData != null)
            {
                if (!libraryDict.ContainsKey(mapping.id))
                {
                    libraryDict.Add(mapping.id, mapping.audioData);
                }
                else
                {
                    Debug.LogWarning($"Duplicate Audio ID found in library: {mapping.id}");
                }
            }
        }
    }

    public AudioData GetAudio(string id)
    {
        if (libraryDict == null) Initialize();

        if (libraryDict.TryGetValue(id, out AudioData data))
        {
            return data;
        }

        Debug.LogWarning($"Audio ID '{id}' not found in library.");
        return null;
    }
}
