using UnityEngine;
using ActionController.Settings;

public class RamSystem : MonoBehaviour
{
    [SerializeField] private RamSettings settings;
    [SerializeField] private float initialRamCapacity = 0f;
    
    // The RAM bar
    private float ramCapacity;
    
    // A boolean value that signals whether or not the RAM is in the CRYTICAL STATE
    public bool isCritical { get; private set; }

    void Start()
    {
        // Initializes the RAM to the specified initial value
        if (0 < initialRamCapacity && initialRamCapacity < 100f)
        {
            ramCapacity = initialRamCapacity;
        }
        else
        {
            print("Invalid value for initial capacity: " + initialRamCapacity);
        }
    }

    void Update()
    {
        // Decrements the RAM at each frame
        ramCapacity -= settings.decreasePerSecond * Time.deltaTime;
        ramCapacity = Mathf.Clamp(ramCapacity, 0f, 100f);
        
        // Checks if it's in the CRYTICAL STATE
        isCritical = ramCapacity >= settings.criticalThreshold;
    }
    
    public enum AbilityIncrement
    {
        Copy,
        Paste,
        Cut,
        Undo
    }

    /// <summary>
    /// Increases the RAM by the amount associated to the Ability passed as parameter
    /// </summary>
    /// <param name="type">The Ability that caused the increment</param>
    public void IncrementRam(AbilityIncrement type)
    {
        switch (type)
        {
            case AbilityIncrement.Copy: ramCapacity += settings.copyCost; break;
            case AbilityIncrement.Paste: ramCapacity += settings.pasteCost; break;
            case AbilityIncrement.Cut: ramCapacity += settings.cutCost;  break;
            case AbilityIncrement.Undo: ramCapacity += settings.undoCost;  break;
        }
        
        // Make sure RAM doesn't go beyond 100%
        ramCapacity = Mathf.Clamp(ramCapacity, 0f, 100f);
    }
}
