using UnityEngine;

public class TypingSoundHandler : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip typingSound;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 1.2f;
    [SerializeField] private int playEveryNthCharacter = 1;
    
    private int characterCounter = 0;
    
    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = 0.5f;
    }
    
    public void PlayTypingSound()
    {
        characterCounter++;
        if (characterCounter % playEveryNthCharacter != 0)
            return;
        
        if (typingSound == null) return;
        
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(typingSound);
    }
    
    public void ResetCounter()
    {
        characterCounter = 0;
    }
}