using UnityEngine;

public class AudioTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    private AudioSource audioSource;
    private int index = 0;
    private bool isPlayingSequence = false;
    private bool played = false;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // Automatically play next clip when current finishes
        if (isPlayingSequence && !audioSource.isPlaying)
        {
            PlayNextClip();
        }
    }

    void PlayNextClip()
    {
        // Stop if we've played all clips
        if (index >= clips.Length)
        {
            isPlayingSequence = false;
            index = 0;
            return;
        }

        audioSource.clip = clips[index];
        audioSource.Play();
        index++;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger if not already playing
        if (!played && !isPlayingSequence && clips.Length > 0)
        {
            played = true;
            isPlayingSequence = true;
            index = 0; // Start from beginning
            PlayNextClip();
        }
    }
}