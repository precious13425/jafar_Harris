using UnityEngine;

[System.Serializable]
public struct AudioFile
{
    public string name;
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume;   // set to 1 in the Inspector
}

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioFile[] sounds;
    [Range(0f, 1f), Tooltip("0 = always heard (use for the player), 1 = positional (use for enemies)")]
    [SerializeField] float spatialBlend = 1f;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = spatialBlend;
    }

    public void Play(string name)
    {
        foreach (var s in sounds)
        {
            if (s.name != name || s.clips == null || s.clips.Length == 0) continue;
            source.PlayOneShot(s.clips[Random.Range(0, s.clips.Length)], s.volume);
            return;
        }
        Debug.LogWarning($"No sound called '{name}' on {gameObject.name}");
    }

    internal void Play(AudioClip audioClip,float volume)
    {
        source.PlayOneShot(audioClip,volume);
            
        
    }

}
