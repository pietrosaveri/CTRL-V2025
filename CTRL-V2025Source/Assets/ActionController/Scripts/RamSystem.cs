using UnityEngine;
using ActionController.Settings;

namespace ActionController.Scripts
{
    public class RamSystem : MonoBehaviour
    {
        [SerializeField] private RamSettings settings;

        [Header("Block RAM Settings")]
        [SerializeField] private int totalBlocks = 10;
        [SerializeField] private float blockLifetime = 5f;
        
        [Header("Critical Animation")]
        [SerializeField] private GameObject ramOverloadedObject;

        private bool[] blocks;       // true = filled, false = empty
        private float[] timers;      // per-block decay

        public bool IsCritical { get; private set; }

        // UI-readable percentage
        public float RamCapacity => (UsedBlocks / (float)totalBlocks) * 100f;

        public int UsedBlocks { get; private set; }

        private void Start()
        {
            if (ramOverloadedObject == null)
            {
                ramOverloadedObject = GameObject.Find("UI/UICanvas/RamOverload");
        
                if (ramOverloadedObject == null)
                {
                    Debug.LogWarning("RamOverload GameObject not found in scene!");
                }
                else
                {
                    // Make sure it starts hidden
                    ramOverloadedObject.SetActive(false);
                }
            }
            
            blocks = new bool[totalBlocks];
            timers = new float[totalBlocks];

            // Convert initialRam (0–100) into filled blocks
            int startBlocks = Mathf.RoundToInt(settings.initialRam / (100f / totalBlocks));
            startBlocks = Mathf.Clamp(startBlocks, 0, totalBlocks);

            for (int i = 0; i < startBlocks; i++)
            {
                blocks[i] = true;
                timers[i] = blockLifetime;
            }

            UsedBlocks = startBlocks;
        }

        private void Update()
        {
            bool wasCritical = IsCritical;
    
            // Decay only full blocks with timers
            for (int i = 0; i < totalBlocks; i++)
            {
                if (!blocks[i]) continue;

                timers[i] -= Time.deltaTime;
                if (timers[i] <= 0f)
                {
                    blocks[i] = false;
                    UsedBlocks--;
                }
            }

            // Critical threshold uses percentage
            IsCritical = RamCapacity >= settings.criticalThreshold;
    
            if (IsCritical != wasCritical && ramOverloadedObject != null)
            {
                ramOverloadedObject.SetActive(IsCritical);
            }
        }

        public enum Ability
        {
            Copy,
            Paste,
            Cut,
            Undo
        }

        private int Cost(Ability ability)
        {
            switch (ability)
            {
                case Ability.Copy: return settings.copyCost;
                case Ability.Paste: return settings.pasteCost;
                case Ability.Cut: return settings.cutCost;
                case Ability.Undo: return settings.undoCost;
            }
            return 1;
        }

        public bool CanPerform(Ability ability)
        {
            int need = Cost(ability);
            return (totalBlocks - UsedBlocks) >= need;
        }

        public void IncrementRam(Ability ability)
        {
            int need = Cost(ability);

            for (int i = 0; i < totalBlocks && need > 0; i++)
            {
                if (!blocks[i])
                {
                    blocks[i] = true;
                    timers[i] = blockLifetime;
                    UsedBlocks++;
                    need--;
                }
            }
        }
    }
}
