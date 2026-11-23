using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;

    [SerializeField] private GameObject soundFXObject;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
       if (soundFXObject == null) return;

        // Spawn GameObject with AudioSource component
        GameObject audioObject = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        AudioSource audioSource = audioObject.GetComponent<AudioSource>();

        // Assign the audio clip
        audioSource.clip = audioClip;
        
        // Assign volume
        audioSource.volume = volume;

        // Play sound
        audioSource.Play();
        
        // Get length of sound FX clip
        float clipLength = audioSource.clip.length;

        // Destroy the GameObject after it finishes playing
        Destroy(audioObject, clipLength);
    }

     public void PlayRandomSFXClip(AudioClip[] audioClip, Transform spawnTransform, float volume)
    {
       if (soundFXObject == null) return;

        //assign a random index
        int rand = Random.Range(0, audioClip.Length);
        
        // Spawn GameObject with AudioSource component
        GameObject audioObject = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        AudioSource audioSource = audioObject.GetComponent<AudioSource>();

        // Assign the audio clip
        audioSource.clip = audioClip[rand];
        
        // Assign volume
        audioSource.volume = volume;

        // Play sound
        audioSource.Play();
        
        // Get length of sound FX clip
        float clipLength = audioSource.clip.length;

        // Destroy the GameObject after it finishes playing
        Destroy(audioObject, clipLength);
    }
}