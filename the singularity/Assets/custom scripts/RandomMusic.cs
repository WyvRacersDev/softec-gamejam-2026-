using UnityEngine;
using System.Collections;

public class RandomMusic : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Loop Pool")]
    public AudioClip[] loopClips;

    private AudioClip lastClip;

    void Start()
    {
        StartCoroutine(MusicFlow());
    }

    IEnumerator MusicFlow()
    {
        while (true)
        {
            AudioClip next = GetRandomClip();

            audioSource.clip = next;
            audioSource.loop = true;
            audioSource.Play();

           
            yield return new WaitUntil(() => !audioSource.isPlaying);
        }
    }

    AudioClip GetRandomClip()
    {
        if (loopClips.Length == 0) return null;

        AudioClip chosen;

        do
        {
            chosen = loopClips[Random.Range(0, loopClips.Length)];
        }
        while (loopClips.Length > 1 && chosen == lastClip);

        lastClip = chosen;
        return chosen;
    }
}