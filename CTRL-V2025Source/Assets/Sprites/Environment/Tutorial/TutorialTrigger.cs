// TutorialTrigger.cs
using UnityEngine;
using ActionController.Scripts;

public class TutorialTrigger : MonoBehaviour
{
    [Header("Tutorial Settings")]
    [SerializeField] private bool isTutorialLevel = true;
    
    [Header("References")]
    [SerializeField] private GameObject tutorialContainer; // The ClipboardTutorial parent GameObject
    [SerializeField] private TutorialPopup tutorialPopup; // The BubbleBackground GameObject with TutorialPopup script
    
    private ClipboardSystem clipboardSystem;
    private bool wasClipboardEmpty = true;
    
    void Start()
    {
        clipboardSystem = FindObjectOfType<ClipboardSystem>();
        
        if (clipboardSystem == null)
        {
            Debug.LogError("TutorialTrigger: ClipboardSystem not found!");
        }
        
        // Make sure the entire tutorial container is hidden at start
        if (tutorialContainer != null)
        {
            tutorialContainer.SetActive(false);
        }
    }
    
    void Update()
    {
        if (!isTutorialLevel) return;

        // NEW: If permanently disabled, never show again
        if (TutorialManager.Instance != null && TutorialManager.Instance.IsTutorialPermanentlyDisabled())
            return;

        if (TutorialManager.Instance != null && TutorialManager.Instance.HasShownClipboardTutorial())
            return;

        bool isClipboardEmpty = clipboardSystem == null || clipboardSystem.CopiedObject == null;

        if (wasClipboardEmpty && !isClipboardEmpty)
            ShowTutorial();

        wasClipboardEmpty = isClipboardEmpty;
    }

    
    private bool IsClipboardEmpty()
    {
        if (clipboardSystem == null) return true;
        return clipboardSystem.CopiedObject == null;
    }
    
    private void ShowTutorial()
    {
        FreezeState.TutorialActive = true;
        FreezeState.UpdateTimeScale();
        
        // Activate the entire container
        if (tutorialContainer != null)
        {
            tutorialContainer.SetActive(true);
        }
        
        // Start the tutorial sequence
        if (tutorialPopup != null)
        {
            tutorialPopup.StartTutorial();
        }
        
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.SetClipboardTutorialShown();
        
        Debug.Log("Clipboard/RAM Tutorial started!");
    }
    
    public void OnTutorialComplete()
    {
        // Hide the entire container
        if (tutorialContainer != null)
        {
            tutorialContainer.SetActive(false);
        }
        
        FreezeState.TutorialActive = false; 
        FreezeState.UpdateTimeScale();
    }
}