using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FirstPersonInteractor : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private string interactableTag = "Interactable";
    [SerializeField] private string npcTag = "NPC";
    
    [Header("Bullet")]
    [SerializeField] private bool hasBullet = true; // Player starts with one bullet
    
    [Header("Events")]
    [SerializeField] private EventTrigger eventTrigger;
    [SerializeField] private string event1Name = "Failure";
    [SerializeField] private string event2Name = "Success";
    
    [Header("UI")]
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private GameObject letterContent;
    [SerializeField] private GameObject centerMark; // Crosshair or center dot UI
    [SerializeField] private TMP_Text bulletStatusText; // UI text to show bullet status
    
    [Header("Camera")]
    [SerializeField] private Camera playerCam;
    
    [Header("Shooting")]
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float npcReactionRadius = 10f;
    [SerializeField] private LayerMask npcLayerMask = -1;
    
    private GameObject currentTarget;
    private Animator animator;
    private bool isAimingAtNPC;
    
    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (playerCam == null) playerCam = Camera.main;
        if (interactPrompt != null) interactPrompt.SetActive(false);
        if (centerMark != null) centerMark.SetActive(false);
        
        // Ensure audio source component
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        
        // Initialize bullet status
        UpdateBulletStatusUI();
    }
    
    void Update()
    {
        // Raycast from screen center
        Ray ray = playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        
        // Reset aiming state
        isAimingAtNPC = false;
        
        // Close letter with Escape
        if (Input.GetKeyDown(KeyCode.Escape) && letterContent.activeSelf) 
            letterContent.SetActive(false);
        
        // Check for NPCs first
        if (Physics.Raycast(ray, out hit, interactRange))
        {
            if (hit.collider.CompareTag(npcTag))
            {
                isAimingAtNPC = true;
                
                // Show center mark when aiming at NPC
                if (centerMark != null && hasBullet) centerMark.SetActive(true);
                
                // Handle shooting input (only if player has bullet)
                if (Input.GetMouseButtonDown(0) && hasBullet)
                {
                    ShootNPC(hit.collider.gameObject);
                }
                else if (Input.GetMouseButtonDown(0) && !hasBullet)
                {
                    Debug.Log("No bullets remaining!");
                }
                return;
            }
            else
            {
                centerMark.SetActive(false);
            }
            
            // Check for interactable objects
            if (hit.collider.CompareTag(interactableTag))
            {
                currentTarget = hit.collider.gameObject;
                ShowPrompt($"Press {interactKey} to interact");
                
                // Check for interaction input
                if (Input.GetKeyDown(interactKey))
                {
                    InteractWithObject(currentTarget);
                }
                
                // Hide center mark when aiming at interactable
                if (centerMark != null) centerMark.SetActive(false);
                return;
            }
        }
        
        // No valid target
        currentTarget = null;
        isAimingAtNPC = false;
        HidePrompt();
        
        // Hide center mark when not aiming at NPC
        if (centerMark != null) centerMark.SetActive(false);
    }
    
    void ShootNPC(GameObject npc)
    {
        // Use the bullet
        hasBullet = false;
        UpdateBulletStatusUI();
        
        Debug.Log($"Shot NPC: {npc.name}");
        Debug.Log("Bullet used! No more bullets remaining.");
        
        // Play shoot sound
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
        
        if (npc.name == "Double")
        {
            TriggerEvent1();
        }
        else
        {
            TriggerEvent2();
        }
        
        // Trigger random event
        // TriggerRandomEvent();
        
        // Trigger death animation on the shot NPC
        Animator npcAnimator = npc.GetComponent<Animator>();
        if (npcAnimator != null)
        {
            npcAnimator.SetTrigger("Death");
            
            // Disable NPC behavior
            MonoBehaviour[] npcBehaviors = npc.GetComponents<MonoBehaviour>();
            foreach (var behavior in npcBehaviors)
            {
                if (behavior != npcAnimator && behavior != this)
                {
                    behavior.enabled = false;
                }
            }
            
            // Disable collider so raycast doesn't hit dead NPC
            Collider npcCollider = npc.GetComponent<Collider>();
            if (npcCollider != null)
            {
                StartCoroutine(DisableColliderAfterDeath(npcCollider));
            }
        }
        
        // Trigger reaction animations on nearby NPCs
        TriggerNearbyNPCReactions(npc.transform.position);
    }
    
    void TriggerRandomEvent()
    {
        // Randomly choose between two events (50/50 chance)
        int randomChoice = Random.Range(0, 2); // Returns 0 or 1
        
        if (randomChoice == 0)
        {
            TriggerEvent1();
        }
        else
        {
            TriggerEvent2();
        }
    }
    
    void TriggerEvent1()
    {
        Debug.Log($"Event Triggered: {event1Name}");
        
        // Add your custom event 1 logic here
        eventTrigger.BranchOne();
    }
    
    void TriggerEvent2()
    {
        Debug.Log($"Event Triggered: {event2Name}");
        
        // Add your custom event 2 logic here
        eventTrigger.BranchTwo();
    }
    
    void UpdateBulletStatusUI()
    {
        if (bulletStatusText != null)
        {
            bulletStatusText.text = hasBullet ? "Bullet: 1" : "Bullet: 0";
            bulletStatusText.color = hasBullet ? Color.white : Color.red;
        }
    }
    
    void TriggerNearbyNPCReactions(Vector3 shotOrigin)
    {
        Collider[] nearbyNPCs = Physics.OverlapSphere(shotOrigin, npcReactionRadius, npcLayerMask);
        
        foreach (Collider npcCollider in nearbyNPCs)
        {
            GameObject npc = npcCollider.gameObject;
            Animator nearbyAnimator = npc.GetComponent<Animator>();
            
            if (nearbyAnimator != null)
            {
                // Check if this NPC is the one that was shot
                bool wasShot = Physics.Raycast(
                    playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)),
                    out RaycastHit hit,
                    interactRange
                ) && hit.collider.gameObject == npc;
                
                if (!wasShot)
                {
                    // Trigger reaction animation on nearby NPCs
                    nearbyAnimator.SetTrigger("Reaction");
                    
                    // Make NPCs look at the shot location
                    StartCoroutine(LookAtShotLocation(npc.transform, shotOrigin));
                }
            }
        }
    }
    
    IEnumerator LookAtShotLocation(Transform npcTransform, Vector3 shotPosition)
    {
        // Store original rotation
        Quaternion originalRotation = npcTransform.rotation;
        
        // Calculate direction to look
        Vector3 lookDirection = shotPosition - npcTransform.position;
        lookDirection.y = 0; // Keep upright
        
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            float elapsedTime = 0f;
            float rotationTime = 0.5f;
            
            // Smoothly rotate towards shot location
            while (elapsedTime < rotationTime)
            {
                npcTransform.rotation = Quaternion.Slerp(
                    originalRotation, 
                    targetRotation, 
                    elapsedTime / rotationTime
                );
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            
            // Hold for a moment
            yield return new WaitForSeconds(1f);
            
            // Smoothly return to original rotation
            elapsedTime = 0f;
            while (elapsedTime < rotationTime)
            {
                npcTransform.rotation = Quaternion.Slerp(
                    targetRotation, 
                    originalRotation, 
                    elapsedTime / rotationTime
                );
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
    }
    
    IEnumerator DisableColliderAfterDeath(Collider collider)
    {
        yield return new WaitForSeconds(0.5f); // Wait for death animation to start
        collider.enabled = false;
    }
    
    void ShowPrompt(string message)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(true);
            if (promptText != null) promptText.text = message;
        }
    }
    
    void HidePrompt()
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }
    
    void InteractWithObject(GameObject obj)
    {
        Debug.Log($"Interacted with: {obj.name}");
        if (obj.name == "Letter") letterContent.SetActive(true);
        
        StartCoroutine(Wait(1f));
        obj.SetActive(!obj.activeSelf);
    }
    
    IEnumerator Wait(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
    }
    
    // Public method to check bullet status (optional, for other scripts)
    public bool HasBullet()
    {
        return hasBullet;
    }
    
    // Visualize the interaction ray in editor
    void OnDrawGizmosSelected()
    {
        if (playerCam != null)
        {
            Gizmos.color = Color.green;
            Vector3 rayOrigin = playerCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));
            Gizmos.DrawRay(rayOrigin, playerCam.transform.forward * interactRange);
        }
    }
}