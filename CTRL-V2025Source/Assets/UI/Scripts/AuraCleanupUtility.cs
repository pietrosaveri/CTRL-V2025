using UnityEngine;

namespace UI.Scripts
{
    /// <summary>
    /// Centralized utility for cleaning up AuraEffect components and Aura child GameObjects.
    /// Keeps all visual/UI concerns separate from core clipboard logic.
    /// </summary>
    public static class AuraCleanupUtility
    {
        /// <summary>
        /// Removes the AuraEffect component from a GameObject if present.
        /// Also ensures the Aura child GameObject is deactivated.
        /// </summary>
        private static void RemoveAuraFromGameObject(GameObject obj)
        {
            if (obj == null) return;

            // Remove the AuraEffect component
            var aura = obj.GetComponent<AuraEffect>();
            if (aura != null)
            {
                aura.SetVisible(false);
                Object.Destroy(aura);
            }

            // Also ensure any child named "Aura" is deactivated
            Transform auraChild = obj.transform.Find("Aura");
            if (auraChild != null)
            {
                auraChild.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Removes all AuraEffect components from a GameObject and its children.
        /// Also deactivates all child GameObjects named "Aura" in the hierarchy.
        /// </summary>
        public static void RemoveAuraFromHierarchy(GameObject obj)
        {
            if (obj == null) return;

            // Remove from root object
            RemoveAuraFromGameObject(obj);

            // Remove from all children
            foreach (Transform child in obj.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "Aura")
                {
                    child.gameObject.SetActive(false);
                }

                var childAura = child.GetComponent<AuraEffect>();
                if (childAura != null)
                {
                    childAura.SetVisible(false);
                    Object.Destroy(childAura);
                }
            }
        }

        /// <summary>
        /// Ensures an AuraEffect component and its visual children are hidden but not destroyed.
        /// Useful for prototypes that need to be kept for instantiation.
        /// </summary>
        public static void HideAuraInHierarchy(GameObject obj)
        {
            if (obj == null) return;

            // Hide on root object
            var aura = obj.GetComponent<AuraEffect>();
            if (aura != null)
            {
                aura.SetVisible(false);
            }

            // Hide in all children
            foreach (Transform child in obj.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "Aura")
                {
                    child.gameObject.SetActive(false);
                }

                var childAura = child.GetComponent<AuraEffect>();
                if (childAura != null)
                {
                    childAura.SetVisible(false);
                }
            }
        }
    }
}
