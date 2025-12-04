using UnityEngine;
using System.Collections.Generic;

public class AudioSystem
{
    private AudioSource audioSource;
    private Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    public AudioSystem()
    {
        GameObject audioObj = new GameObject("AudioSystem");
        Object.DontDestroyOnLoad(audioObj);

        audioSource = audioObj.AddComponent<AudioSource>();

        LoadAllClips();
    }

    private void LoadAllClips()
    {
        AudioClip[] loaded = Resources.LoadAll<AudioClip>("Audio");

        foreach (var clip in loaded)
        {
            clips[clip.name] = clip;
            Debug.Log("[AudioSystem] Loaded clip: " + clip.name);
        }
    }

    public void PlaySFX(string clipName)
    {
        if (clips.TryGetValue(clipName, out AudioClip clip))
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("[AudioSystem] Missing clip: " + clipName);
        }
    }
}