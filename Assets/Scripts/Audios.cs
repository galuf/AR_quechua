using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audios : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip[] audios; 
    

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void SelectAdudio(int indice)
    {
        audioSource.clip = audios[indice];
        audioSource.Play();
    }

}
