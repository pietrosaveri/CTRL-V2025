using UnityEngine;
using ActionController.Settings;

namespace ActionController.Scripts
{
    public class RamSystem : MonoBehaviour
    {
        [SerializeField] private RamSettings settings;

        // The RAM bar
        public float RamCapacity { get; private set; }

        // A boolean value that signals whether the RAM is in the CRITICAL STATE
        public bool IsCritical { get; private set; }

        void Start()
        {
            // Initializes the RAM to the specified initial value
            RamCapacity = settings.initialRam;
        }

        void Update()
        {
            // Decrements the RAM at each frame
            RamCapacity -= settings.decreasePerSecond * Time.deltaTime;
            RamCapacity = Mathf.Clamp(RamCapacity, 0f, 100f);

            // Checks if it's in the CRITICAL STATE
            IsCritical = RamCapacity >= settings.criticalThreshold;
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
                case Ability.Copy: RamCapacity += settings.copyCost; break;
                case Ability.Paste: RamCapacity += settings.pasteCost; break;
                case Ability.Cut: RamCapacity += settings.cutCost; break;
                case Ability.Undo: RamCapacity += settings.undoCost; break;
            }

            // Make sure RAM doesn't go beyond 100%
            RamCapacity = Mathf.Clamp(RamCapacity, 0f, 100f);
        }
    }
}
