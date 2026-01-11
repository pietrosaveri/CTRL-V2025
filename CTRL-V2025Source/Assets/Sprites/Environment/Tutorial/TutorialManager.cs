// TutorialManager.cs
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    private bool hasShownClipboardTutorial = false;
    private bool permanentlyDisableTutorial = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public bool HasShownClipboardTutorial() => hasShownClipboardTutorial;
    public void SetClipboardTutorialShown() => hasShownClipboardTutorial = true;

    public bool IsTutorialPermanentlyDisabled() => permanentlyDisableTutorial;
    public void DisableTutorialPermanently() => permanentlyDisableTutorial = true;

    public void ResetTutorialState()
    {
        hasShownClipboardTutorial = false;
        // DO NOT reset permanentlyDisableTutorial here
    }
}
