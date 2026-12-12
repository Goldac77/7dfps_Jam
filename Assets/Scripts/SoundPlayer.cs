
using UnityEngine;
using System.Collections.Generic;

public class SoundPlayer : MonoBehaviour
{
    public List<AudioClip> Clips = new();
    public AudioSource Source;

    public void PlayAudio(int index)
    {
        Source.PlayOneShot(Clips[index]);
    }
    public void PlayRandom()=>PlayAudio(Random.Range(0,Clips.Count-1));
}