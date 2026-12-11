using System.Collections.Generic;
using UnityEngine;

public class PlayerAudioManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] List<AudioClip> hurtAudio = new List<AudioClip>();
    [SerializeField] List<AudioClip> deathAudio = new List<AudioClip>();
    [SerializeField] float minPitch, maxPitch;

    void OnValidate()
    {
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlayDeathAudio()
    {
        audioSource.transform.SetParent(null);

        AudioClip selectedClip = PickRandomAudio(deathAudio);
        audioSource.clip = selectedClip;

        PlayAudio();
        Destroy(gameObject, 2f);
    }

    public void PlayDamageAudio()
    {
        AudioClip selectedClip = PickRandomAudio(hurtAudio);
        audioSource.clip = selectedClip;

        PlayAudio();
    }

    AudioClip PickRandomAudio(List<AudioClip> clips)
    {
        int index = Random.Range(0, clips.Count);

        return clips[index];
    }

    void VaryPitch()
    {
        audioSource.pitch = Random.Range(minPitch, maxPitch);
    }

    void PlayAudio()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        VaryPitch();

        audioSource.Play();
    }
}
