using UnityEngine;
using Unity.Cinemachine; // This is the namespace for Cinemachine 3.x

public class ConfinerFix : MonoBehaviour
{
    // Assign your "CameraBounds" object here in the inspector
    public Collider2D boundsCollider; 

    void Start()
    {
        StartCoroutine(ForceConfinerUpdate());
    }

    System.Collections.IEnumerator ForceConfinerUpdate()
    {
        // Wait one frame to let the scene fully load
        yield return null; 

        var confiner = GetComponent<CinemachineConfiner2D>();

        if (confiner == null)
        {
            Debug.LogError("ConfinerFix: No CinemachineConfiner2D found on this object!");
            yield break;
        }

        // FIX: The property is now 'BoundingShape2D' (without m_)
        if (confiner.BoundingShape2D == null)
        {
            // Option A: Use the manual reference
            if (boundsCollider != null) 
            {
                confiner.BoundingShape2D = boundsCollider;
            }
            // Option B: Find automatically by name
            else 
            {
                GameObject boundsObj = GameObject.Find("CameraBounds");
                if (boundsObj != null)
                    confiner.BoundingShape2D = boundsObj.GetComponent<Collider2D>();
            }
        }

        // Force the recalculation
        if (confiner.BoundingShape2D != null)
        {
            confiner.InvalidateBoundingShapeCache();
        }
    }
}