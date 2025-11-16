using UnityEngine;
using ActionController.Settings;

public class RamSystem : MonoBehaviour
{
    [SerializeField] private RamSettings settings;
    
    // The RAM bar
    private float _ramCapacity;
    
    // A boolean value that signals whether the RAM is in the CRITICAL STATE
    public bool IsCritical { get; private set; }

    void Start()
    {
        // Initializes the RAM to the specified initial value
        _ramCapacity = settings.initialRam;
    }

    void Update()
    {
        // Decrements the RAM at each frame
        _ramCapacity -= settings.decreasePerSecond * Time.deltaTime;
        _ramCapacity = Mathf.Clamp(_ramCapacity, 0f, 100f);
        
        // Checks if it's in the CRITICAL STATE
        IsCritical = _ramCapacity >= settings.criticalThreshold;
    }
    
    public enum Ability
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
    public void IncrementRam(Ability type)
    {
        switch (type)
        {
            case Ability.Copy: _ramCapacity += settings.copyCost; break;
            case Ability.Paste: _ramCapacity += settings.pasteCost; break;
            case Ability.Cut: _ramCapacity += settings.cutCost;  break;
            case Ability.Undo: _ramCapacity += settings.undoCost;  break;
        }
        
        // Make sure RAM doesn't go beyond 100%
        _ramCapacity = Mathf.Clamp(_ramCapacity, 0f, 100f);
    }
}
