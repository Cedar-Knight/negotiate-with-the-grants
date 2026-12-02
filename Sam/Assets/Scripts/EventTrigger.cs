using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class EventTrigger : MonoBehaviour
{
    private int index = 0;
    [SerializeField] private AudioClip[] branchOneClips;
    [SerializeField] private AudioClip[] branchTwoClips;
    [SerializeField] private AudioClip[] branchTwoAClips;
    [SerializeField] private AudioClip[] branchTwoBClips;
    [SerializeField] private Image endingImage;
    public float fadeDuration = 1f;
    [SerializeField] private List<Sprite> badEndingImages;
    [SerializeField] private List<Sprite> goodEndingImages;
    
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private GameObject branchTwoChoices;
    
    // Track which audio branch is currently playing
    private bool isPlayingSequence = false;
    private AudioClip[] currentSequence;
    private Coroutine currentCoroutine;

    private void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    // ========== AUDIO EVENT FUNCTIONS ==========

    public void PlayBranchOne()
    {
        if (branchOneClips.Length == 0) return;
        StartAudioSequence(branchOneClips);
    }

    public void PlayBranchTwo()
    {
        if (branchTwoClips.Length == 0) return;
        StartAudioSequence(branchTwoClips);
    }

    public void PlayBranchTwoA()
    {
        if (branchTwoAClips.Length == 0) return;
        StartAudioSequence(branchTwoAClips);
    }

    public void PlayBranchTwoB()
    {
        if (branchTwoBClips.Length == 0) return;
        StartAudioSequence(branchTwoBClips);
    }
    
    public float GetTotalClipLength(AudioClip[] audioClips)
    {
        float totalLength = 0f;
        
        foreach (AudioClip clip in audioClips)
        {
            if (clip != null)
            {
                totalLength += clip.length;
            }
        }
        
        return totalLength;
    }

    private void StartAudioSequence(AudioClip[] clips)
    {
        // Stop any currently playing sequence
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        
        // Start new sequence
        currentCoroutine = StartCoroutine(PlayAudioSequence(clips));
    }

    IEnumerator PlayAudioSequence(AudioClip[] clips)
    {
        isPlayingSequence = true;
        
        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i] != null)
            {
                audioSource.clip = clips[i];
                audioSource.Play();
                
                // Wait for this clip to finish before playing next
                yield return new WaitForSeconds(clips[i].length);
                
                // Add a small pause between clips
                // yield return new WaitForSeconds(0.5f);
            }
        }
        
        isPlayingSequence = false;
        currentCoroutine = null;
    }

    public void BranchOne()
    {
        StartCoroutine(BadEnding());
    }

    public void BranchTwo()
    {
        StartCoroutine(GoodEnding());
    }

    IEnumerator BadEnding()
    {
        PlayBranchOne();
        
        yield return new WaitForSeconds(GetTotalClipLength(branchOneClips) - 5f);
        
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
        
        endingImage.gameObject.SetActive(true);
        // Set initial alpha to 0
        Color color = Color.red;
        color.a = 0f;
        endingImage.color = color;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            
            // Calculate new alpha value
            color.a = Mathf.Clamp01(timer / fadeDuration);
            endingImage.color = color;
            
            yield return null;
        }

        color.a = 1f;
        endingImage.color = color;
        
        yield return new WaitForSeconds(2f);
        
        endingImage.color = Color.white;
        endingImage.sprite = badEndingImages[0];
        
        yield return new WaitForSeconds(2f);
        
        endingImage.sprite = badEndingImages[1];
        
        yield return new WaitForSeconds(2f);
        
        endingImage.sprite = badEndingImages[2];
    }

    IEnumerator GoodEnding()
    {
        PlayBranchTwo();
        
        yield return new WaitForSeconds(GetTotalClipLength(branchTwoClips));
        
        branchTwoChoices.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void BranchTwoA()
    {
        branchTwoChoices.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayBranchTwoA();
        StartCoroutine(BadEndingImagesProcess());
    }
    
    public void BranchTwoB()
    {
        branchTwoChoices.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayBranchTwoB();
        StartCoroutine(GoodEndingImagesProcess());
    }

    IEnumerator WaitForSeconds(float sec)
    {
        yield return new WaitForSeconds(sec);
    }
    
    IEnumerator BadEndingImagesProcess()
    {
        yield return new WaitForSeconds(30f);
        
        endingImage.gameObject.SetActive(true);
        
        Color color = Color.white;
        color.a = 1f;
        endingImage.color = color;
        endingImage.sprite = badEndingImages[0];
        
        yield return new WaitForSeconds(2f);
        
        endingImage.sprite = badEndingImages[1];
        
        yield return new WaitForSeconds(2f);
        
        endingImage.sprite = badEndingImages[2];
    }
    
    IEnumerator GoodEndingImagesProcess()
    {
        yield return new WaitForSeconds(30f);
        
        endingImage.gameObject.SetActive(true);
        
        Color color = Color.white;
        color.a = 1f;
        endingImage.color = color;
        endingImage.sprite = goodEndingImages[0];
        
        yield return new WaitForSeconds(2f);
        
        endingImage.sprite = goodEndingImages[1];
    }
}