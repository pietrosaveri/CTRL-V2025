// TutorialManager.cs
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }
    
    private bool hasShownClipboardTutorial = false;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public bool HasShownClipboardTutorial()
    {
        return hasShownClipboardTutorial;
    }
    
    public void SetClipboardTutorialShown()
    {
        hasShownClipboardTutorial = true;
    }

    public void ResetTutorialState()
    {
        hasShownClipboardTutorial = false;
    }
}