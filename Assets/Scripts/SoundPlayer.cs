using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    
    private AudioSource audioSource;
    public AudioClip soundEffect;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    
    void Update()
    {
        
    }
}
