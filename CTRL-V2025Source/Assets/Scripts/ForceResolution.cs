using UnityEngine;

/// <summary>
/// Forces the game to display at 1920x1080 with letterboxing/pillarboxing
/// for screens that don't match this aspect ratio.
/// Attach this to a GameObject in your first scene (or use DontDestroyOnLoad).
/// </summary>
public class ForceResolution : MonoBehaviour
{
    [Header("Target Resolution")]
    [SerializeField] private int targetWidth = 1920;
    [SerializeField] private int targetHeight = 1080;
    
    [Header("Settings")]
    [SerializeField] private bool fullscreen = true;
    [SerializeField] private Color letterboxColor = Color.black;

    private static ForceResolution _instance;
    private UnityEngine.Camera _mainCamera;
    private UnityEngine.Camera _letterboxCamera;

    private void Awake()
    {
        // Singleton pattern to persist across scenes
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        SetupResolution();
    }

    private void Start()
    {
        SetupLetterboxing();
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Re-apply letterboxing when a new scene loads
        SetupLetterboxing();
    }

    private void SetupResolution()
    {
        // Set the target resolution
        Screen.SetResolution(targetWidth, targetHeight, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
    }

    private void SetupLetterboxing()
    {
        // Find or create the letterbox camera
        if (_letterboxCamera == null)
        {
            GameObject letterboxCamObj = new GameObject("LetterboxCamera");
            letterboxCamObj.transform.SetParent(transform);
            _letterboxCamera = letterboxCamObj.AddComponent<UnityEngine.Camera>();
            _letterboxCamera.depth = -100; // Render first (behind everything)
            _letterboxCamera.clearFlags = CameraClearFlags.SolidColor;
            _letterboxCamera.backgroundColor = letterboxColor;
            _letterboxCamera.cullingMask = 0; // Don't render anything, just clear to black
        }

        // Calculate the target aspect ratio
        float targetAspect = (float)targetWidth / targetHeight;
        float screenAspect = (float)Screen.width / Screen.height;

        // Calculate the letterbox/pillarbox viewport
        Rect viewportRect;
        
        if (screenAspect > targetAspect)
        {
            // Screen is wider than target - add pillarbox (black bars on sides)
            float normalizedWidth = targetAspect / screenAspect;
            float barWidth = (1f - normalizedWidth) / 2f;
            viewportRect = new Rect(barWidth, 0f, normalizedWidth, 1f);
        }
        else if (screenAspect < targetAspect)
        {
            // Screen is taller than target - add letterbox (black bars on top/bottom)
            float normalizedHeight = screenAspect / targetAspect;
            float barHeight = (1f - normalizedHeight) / 2f;
            viewportRect = new Rect(0f, barHeight, 1f, normalizedHeight);
        }
        else
        {
            // Perfect match
            viewportRect = new Rect(0f, 0f, 1f, 1f);
        }

        // Apply viewport to all cameras except the letterbox camera
        UnityEngine.Camera[] allCameras = FindObjectsByType<UnityEngine.Camera>(FindObjectsSortMode.None);
        foreach (UnityEngine.Camera cam in allCameras)
        {
            if (cam != _letterboxCamera)
            {
                cam.rect = viewportRect;
            }
        }
    }

    // Call this if you add new cameras at runtime
    public void RefreshLetterboxing()
    {
        SetupLetterboxing();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Update in editor when values change
        if (Application.isPlaying && _letterboxCamera != null)
        {
            _letterboxCamera.backgroundColor = letterboxColor;
            SetupLetterboxing();
        }
    }
#endif
}
