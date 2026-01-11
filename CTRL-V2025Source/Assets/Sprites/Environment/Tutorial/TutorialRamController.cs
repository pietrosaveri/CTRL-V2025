// TutorialRamController.cs
using UnityEngine;
using ActionController.Scripts;
using System.Reflection;

public class TutorialRamController : MonoBehaviour
{
    private RamSystem ramSystem;
    private bool isControlled = false;
    
    // Reflection fields to access private members
    private FieldInfo blocksField;
    private FieldInfo timersField;
    private PropertyInfo usedBlocksProperty;
    private FieldInfo isCriticalField;
    private FieldInfo totalBlocksField;
    private float blockLifetime = 5f;
    
    void Start()
    {
        ramSystem = FindAnyObjectByType<RamSystem>();
        
        if (ramSystem == null)
        {
            Debug.LogError("TutorialRamController: RamSystem not found!");
            return;
        }
        
        // Setup reflection to access private fields
        System.Type ramType = ramSystem.GetType();
        blocksField = ramType.GetField("blocks", BindingFlags.NonPublic | BindingFlags.Instance);
        timersField = ramType.GetField("timers", BindingFlags.NonPublic | BindingFlags.Instance);
        usedBlocksProperty = ramType.GetProperty("UsedBlocks", BindingFlags.Public | BindingFlags.Instance);
        isCriticalField = ramType.GetField("<IsCritical>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        totalBlocksField = ramType.GetField("totalBlocks", BindingFlags.NonPublic | BindingFlags.Instance);

        
        // Get blockLifetime from field
        FieldInfo lifetimeField = ramType.GetField("blockLifetime", BindingFlags.NonPublic | BindingFlags.Instance);
        if (lifetimeField != null)
        {
            blockLifetime = (float)lifetimeField.GetValue(ramSystem);
        }
    }
    
    public void TakeControl()
    {
        isControlled = true;
        
        // Disable RamSystem's Update to prevent automatic decay
        if (ramSystem != null)
        {
            ramSystem.enabled = false;
        }
    }
    
    public void ReleaseControl()
    {
        isControlled = false;
        
        // Re-enable RamSystem
        if (ramSystem != null)
        {
            ramSystem.enabled = true;
        }
    }
    
    public void SetRamBlocks(int numBlocks)
    {

        if (ramSystem == null)
        {
            Debug.LogError("[TutorialRamController] ramSystem is NULL.");
            return;
        }

        if (blocksField == null || timersField == null || totalBlocksField == null)
        {
            Debug.LogError(
                "[TutorialRamController] Missing reflection fields:\n" +
                $"blocksField: {blocksField != null}\n" +
                $"timersField: {timersField != null}\n" +
                $"totalBlocksField: {totalBlocksField != null}"
            );
            return;
        }

        
        if (!isControlled || ramSystem == null) return;
        
        // Get the arrays
        bool[] blocks = (bool[])blocksField.GetValue(ramSystem);
        float[] timers = (float[])timersField.GetValue(ramSystem);

        if (blocks == null || timers == null)
        {
            Debug.LogError(
                "[TutorialRamController] RAM arrays are NULL.\n" +
                $"blocks null: {blocks == null}\n" +
                $"timers null: {timers == null}"
            );
            return;
        }

        
        int totalBlocks = (int)totalBlocksField.GetValue(ramSystem);
        
        numBlocks = Mathf.Clamp(numBlocks, 0, totalBlocks);
        
        // Set blocks
        for (int i = 0; i < totalBlocks; i++)
        {
            if (i < numBlocks)
            {
                blocks[i] = true;
                timers[i] = blockLifetime; // Reset timer to prevent decay
            }
            else
            {
                blocks[i] = false;
                timers[i] = 0f;
            }
        }
        
        // Update UsedBlocks
        if (usedBlocksProperty != null)
        {
            usedBlocksProperty.SetValue(ramSystem, numBlocks);
        }
        
        // Update IsCritical based on capacity
        float capacity = (numBlocks / (float)totalBlocks) * 100f;
        
        // Get critical threshold from settings
        var settingsField = ramSystem.GetType().GetField("settings", BindingFlags.NonPublic | BindingFlags.Instance);
        var settings = settingsField.GetValue(ramSystem);
        var thresholdField = settings.GetType().GetField("criticalThreshold");
        float criticalThreshold = (float)thresholdField.GetValue(settings);
        
        bool isCritical = capacity >= criticalThreshold;
        isCriticalField.SetValue(ramSystem, isCritical);
        
        // Manually trigger the RAM overload visual
        var ramOverloadField = ramSystem.GetType().GetField("ramOverloadedObject", BindingFlags.NonPublic | BindingFlags.Instance);
        GameObject ramOverloadObj = (GameObject)ramOverloadField.GetValue(ramSystem);
        
        if (ramOverloadObj != null)
        {
            ramOverloadObj.SetActive(isCritical);
        }
    }
}