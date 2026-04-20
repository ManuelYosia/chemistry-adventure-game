using UnityEngine;

[CreateAssetMenu(fileName = "NewAudioData", menuName = "ChemistryGame/Audio/AudioData")]
public class AudioData : ScriptableObject
{
    [Header("Audio Clip")]
    public AudioClip clip;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float volume = 1f;
    [Range(0.1f, 3f)]
    public float pitch = 1f;
    public bool loop = false;
}
