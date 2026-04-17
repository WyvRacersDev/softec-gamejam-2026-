using UnityEngine;
using System.Collections;

public class AudioSequence : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip introClip;
    public AudioClip loopClip;

    void Start()
    {
        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {

        audioSource.clip = introClip;
        audioSource.loop = false;
        audioSource.Play();

        yield return new WaitUntil(() => !audioSource.isPlaying);

        audioSource.clip = loopClip;
        audioSource.loop = true;
        audioSource.Play();
    }
}