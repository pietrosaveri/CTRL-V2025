// TutorialPopup.cs (Interactive Version)
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UI.Scripts;

[System.Serializable]
public class TutorialStep
{
    [TextArea(3, 10)]
    public string message;
    
    [Header("Bubble Position")]
    public Vector2 anchoredPosition = Vector2.zero; // Position relative to canvas
    
    [Header("RAM Animation")]
    public bool hasRamAnimation = false;
    public RamAnimationType ramAnimationType = RamAnimationType.None;
}

public enum RamAnimationType
{
    None,
    FillAndEmptyCycle,  // Step 3: 1 to 8, three times
    FillToCritical,     // Step 4: Fill to 9 (critical)
    EmptyOut            // Step 5: Empty to 0
}

public class TutorialPopup : MonoBehaviour
{
    [Header("Tutorial Steps")]
    [SerializeField] private TutorialStep[] tutorialSteps = new TutorialStep[]

    {
        new TutorialStep 
        { 
            message = "It seems you have copied your first object!",
            anchoredPosition = new Vector2(0, 0) // Center
        },
        new TutorialStep 
        { 
            message = "When you copy an object, it'll go into your clipboard! Your clipboard holds the object you can paste at any given time.",
            anchoredPosition = new Vector2(-300, 200) // Near clipboard, left side
        },
        new TutorialStep 
        { 
            message = "Shortcuts take up different amounts of RAM, fill it up too much and...",
            anchoredPosition = new Vector2(300, 200), // Right side near RAM
            hasRamAnimation = true,
            ramAnimationType = RamAnimationType.FillAndEmptyCycle
        },
        new TutorialStep 
        { 
            message = "You'll be overloaded and frozen in place!",
            anchoredPosition = new Vector2(0, -50), // Center, slightly lower
            hasRamAnimation = true,
            ramAnimationType = RamAnimationType.FillToCritical
        },
        new TutorialStep 
        { 
            message = "Until it empties out",
            anchoredPosition = new Vector2(0, -50), // Same position
            hasRamAnimation = true,
            ramAnimationType = RamAnimationType.EmptyOut
        },
        new TutorialStep 
        { 
            message = "Try to make sure that doesn't happen, Good Luck!",
            anchoredPosition = new Vector2(0, 0) // Center
        }
    };
    
    [Header("Bubble References")]
    [SerializeField] private Image bubbleImage;
    [SerializeField] private TextMeshProUGUI tutorialText;
    
    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.2f;
    
    [Header("RAM Animation Settings")]
    [SerializeField] private float ramFillSpeed = 0.3f; // Time between each block change
    [SerializeField] private int ramCycleRepetitions = 3; // How many times to cycle in step 3
    
    private Coroutine ramAnimationCoroutine;
    private RamAnimationType currentRamAnimation;

    private TutorialTrigger tutorialTrigger;
    private TutorialRamController ramController;
    private RectTransform bubbleRect;
    private int currentStep = 0;
    private bool isAnimating = false;
    private bool tutorialActive = false;
    private bool isSetup = false;
    private bool waitingForRamAnimation = false;
    
    void Start()
    {
        tutorialTrigger = FindObjectOfType<TutorialTrigger>();
        ramController = FindObjectOfType<TutorialRamController>();
        
        if (ramController == null)
        {
            Debug.LogError("TutorialRamController not found! Add it to the scene.");
        }
    }
    
    void SetupBubbleLayout()
    {
        if (isSetup) return;
        
        if (bubbleImage == null || tutorialText == null)
        {
            Debug.LogError($"Cannot setup! bubbleImage: {bubbleImage != null}, tutorialText: {tutorialText != null}");
            return;
        }
        
        bubbleRect = bubbleImage.GetComponent<RectTransform>();
        
        GameObject bubbleGO = bubbleImage.gameObject;
        
        VerticalLayoutGroup layout = bubbleGO.GetComponent<VerticalLayoutGroup>();
        if (layout == null)
            layout = bubbleGO.AddComponent<VerticalLayoutGroup>();
        
        layout.padding = new RectOffset(20, 20, 30, 10);
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        
        ContentSizeFitter fitter = bubbleGO.GetComponent<ContentSizeFitter>();
        if (fitter == null)
            fitter = bubbleGO.AddComponent<ContentSizeFitter>();
        
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        
        bubbleImage.type = Image.Type.Sliced;
        
        RectTransform textRect = tutorialText.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(400, 0);
        
        tutorialText.fontSize = 28;
        tutorialText.color = Color.white;
        tutorialText.alignment = TextAlignmentOptions.Center;
        tutorialText.enableWordWrapping = true;
        
        isSetup = true;
    }
    
    void Update()
    {
        if (!tutorialActive || isAnimating) return;
        
        if (PauseManager.IsPaused) return; 
        // Ignore Tab
        if (Input.GetKeyDown(KeyCode.Tab)) return;
        
        if (Input.anyKeyDown)
        {
            if (waitingForRamAnimation)
            {
                SkipRamAnimation();
            }
            else
            {
                NextStep();
            }
        }
    }
    
    public void StartTutorial()
    {
        SetupBubbleLayout();
        
        currentStep = 0;
        tutorialActive = true;
        
        if (bubbleRect != null)
        {
            bubbleRect.localScale = Vector3.one;
        }
        
        // Take control of RAM
        if (ramController != null)
        {
            ramController.TakeControl();
        }
        
        ShowStep(currentStep);
    }
    
    private void NextStep()
    {
        currentStep++;
        
        if (currentStep >= tutorialSteps.Length)
        {
            EndTutorial();
        }
        else
        {
            StartCoroutine(TransitionToNextStep());
        }
    }
    
    private IEnumerator TransitionToNextStep()
    {
        isAnimating = true;
        
        // Scale out
        yield return StartCoroutine(ScaleBubble(1f, 0f));
        
        // Show next step
        ShowStep(currentStep);
        
        // Wait for layout
        yield return null;
        yield return null;
        
        // Scale in
        yield return StartCoroutine(ScaleBubble(0f, 1f));
        
        isAnimating = false;
        
        // If this step has RAM animation, start it
        if (currentStep < tutorialSteps.Length && tutorialSteps[currentStep].hasRamAnimation)
        {
            StartRamAnimation(tutorialSteps[currentStep].ramAnimationType);
        }
    }
    
    private void ShowStep(int stepIndex)
    {
        if (stepIndex < 0 || stepIndex >= tutorialSteps.Length) return;
        
        TutorialStep step = tutorialSteps[stepIndex];
        
        // Set text
        if (tutorialText != null)
        {
            tutorialText.text = step.message;
            Canvas.ForceUpdateCanvases();
        }
        
        // Move bubble to new position
        if (bubbleRect != null)
        {
            bubbleRect.anchoredPosition = step.anchoredPosition;
        }
        
        // If first step has RAM animation, start it
        if (stepIndex == 0 && step.hasRamAnimation)
        {
            StartRamAnimation(step.ramAnimationType);
        }
    }
    
    private void StartRamAnimation(RamAnimationType animType)
    {
        if (ramController == null) return;

        // Ensure RAM is under tutorial control
        ramController.TakeControl();

        waitingForRamAnimation = true;
        currentRamAnimation = animType;
        ramAnimationCoroutine = StartCoroutine(HandleRamAnimation(animType));
    }

    
    private IEnumerator HandleRamAnimation(RamAnimationType animType)
    {
        switch (animType)
        {
            case RamAnimationType.FillAndEmptyCycle:
                // Cycle 1-8 three times, then stay at 8
                while (true)
                {
                    // Fill from 1 to 8
                    for (int blocks = 1; blocks <= 9; blocks++)
                    {
                        ramController.SetRamBlocks(blocks);
                        yield return WaitWhileUnpaused(ramFillSpeed);

                    }
                    
                    for (int blocks = 9; blocks >= 1; blocks--)
                    {
                            ramController.SetRamBlocks(blocks);
                            yield return WaitWhileUnpaused(ramFillSpeed);

                    }
                }

                
            case RamAnimationType.FillToCritical:
                // Fill to 9 (critical)
                ramController.SetRamBlocks(10);
                yield return WaitWhileUnpaused(ramFillSpeed);

                break;
                
            case RamAnimationType.EmptyOut:
                // Empty from 9 to 0
                for (int blocks = 10; blocks >= 0; blocks--)
                {
                    ramController.SetRamBlocks(blocks);
                    yield return WaitWhileUnpaused(ramFillSpeed);

                }
                break;
        }
        
        waitingForRamAnimation = false;
    }
    
    private IEnumerator ScaleBubble(float from, float to)
    {
        float elapsed = 0f;
        
        while (elapsed < animationDuration)
        {
            float t = elapsed / animationDuration;
            float scale = Mathf.Lerp(from, to, t);
            bubbleRect.localScale = Vector3.one * scale;
            
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        
        bubbleRect.localScale = Vector3.one * to;
    }
    
    private void EndTutorial()
    {
        StartCoroutine(EndTutorialCoroutine());
    }
    
    private IEnumerator EndTutorialCoroutine()
    {
        isAnimating = true;
        tutorialActive = false;
        
        // Scale out
        yield return StartCoroutine(ScaleBubble(1f, 0f));
        
        bubbleRect.localScale = Vector3.one;
        
        // Release control of RAM
        if (ramController != null)
        {
            ramController.ReleaseControl();
        }
        
        if (tutorialTrigger != null)
            tutorialTrigger.OnTutorialComplete();
    }
    
    private void SkipRamAnimation()
    {
        // Stop the running animation coroutine
        if (ramAnimationCoroutine != null)
        {
            StopCoroutine(ramAnimationCoroutine);
            ramAnimationCoroutine = null;
        }

        // Snap RAM to the final state of this step
        switch (currentRamAnimation)
        {
            case RamAnimationType.FillAndEmptyCycle:
                // Step 3 final state: 8 blocks filled
                ramController.SetRamBlocks(8);
                break;

            case RamAnimationType.FillToCritical:
                // Step 4 final state: critical (9)
                ramController.SetRamBlocks(9);
                break;

            case RamAnimationType.EmptyOut:
                // Step 5 final state: empty
                ramController.SetRamBlocks(0);
                break;
        }

        waitingForRamAnimation = false;

        // Immediately advance to the next step
        NextStep();
    }
    
    private IEnumerator WaitWhileUnpaused(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // If paused, freeze here
            if (PauseManager.IsPaused)
            {
                yield return null;
                continue;
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }


}