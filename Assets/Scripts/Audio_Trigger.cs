using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio_Trigger : MonoBehaviour
{
   [SerializeField] string soundnametag;
   public AudioManager audioManager;
   [SerializeField,Range(0.1f,1)]float volume=0.5f;

   public void PlaySound()
    {
        audioManager.Play(soundnametag);
    }

    public void PlaySound(AudioClip audioClip)
    {
        audioManager.Play(audioClip,volume);
    }


}
