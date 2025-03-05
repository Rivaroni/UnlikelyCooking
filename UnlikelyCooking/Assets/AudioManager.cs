using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource soundeffectSource;
    public AudioSource musicSource;

    private Dictionary<string, AudioClip> clipQue = new Dictionary<string, AudioClip>();

    private static AudioManager _instance;

    public static AudioManager Instance { get { return _instance; } }


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PlaySoundEffect(AudioClip clip, float volume = 1, float pitch = 1)
    {
        if (clip == null)
            return;

        soundeffectSource.pitch = pitch;
        soundeffectSource.PlayOneShot(clip, volume);
    }

    public void PlayAndBlockClip(AudioClip clip, string sourceType, float blockTime)
    {
        if (clipQue.ContainsKey(sourceType))
        {
            clipQue.Remove(sourceType);
        }
        else
        {
            PlaySoundEffect(clip);
            StartCoroutine(blockClip(sourceType, blockTime));
        }

        clipQue.Add(sourceType, clip);
    }

    public void QueClip(AudioClip clip, string sourceType, float queTime)
    {
        if(clipQue.ContainsKey(sourceType))
        {
            clipQue.Remove(sourceType);
        }else
        {
            StartCoroutine(playClip(sourceType, queTime));
        }
        
        clipQue.Add(sourceType, clip);
    }

    public IEnumerator playClip(string clipSource, float queTime)
    {
        yield return new WaitForSeconds(queTime);

        PlaySoundEffect(clipQue[clipSource]);
        clipQue.Remove(clipSource);
    }

    public IEnumerator blockClip(string clipSource, float blockTime)
    {
        yield return new WaitForSeconds(blockTime);

        clipQue.Remove(clipSource);
    }
}