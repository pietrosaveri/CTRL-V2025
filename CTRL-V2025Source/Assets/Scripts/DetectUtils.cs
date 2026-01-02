using ActionController.Scripts;
using ActionController.Settings;
using UnityEngine;

public static class DetectUtils
{
    /// <summary>
    /// Returns the nearest GameObject in view based on origin, look direction, and DetectSettings.
    /// Detects objects even if only a small part of their collider enters the vision cone.
    /// </summary>
    public static GameObject FindCopyableInView(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
    {
        if (settings == null) return null;
        
        // Apply vertical offset
        origin.y += settings.detectionVerticalOffset;

        //Collider2D[] hits = Physics2D.OverlapCircleAll(origin, settings.viewDistance, settings.copyableMask);
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, settings.viewDistance);
        //Debug.Log("Hits found (in circle): " + hits.Length);

        GameObject nearest = null;
        float bestDist = Mathf.Infinity;
        //int countInView = 0;

        foreach (var hit in hits)
        {
            // Filter only object that can be copied, cut or undoed
            var cap = hit.GetComponent<ClipboardCapabilities>();
            if (cap == null || (!cap.canCopy && !cap.canCut))
                continue;
            
            // Use the closest point on the collider surface
            Vector2 closestPoint = hit.ClosestPoint(origin);
            Vector2 dirToPoint = (closestPoint - (Vector2)origin).normalized;
            float angle = Vector2.Angle(lookDirection, dirToPoint);

            if (angle < settings.viewAngle / 2f)
            {
                //countInView++;

                float dist = Vector2.Distance(origin, hit.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    nearest = hit.gameObject;
                }
            }
        }

        //Debug.Log("Objects in vision cone: " + countInView);
        return nearest;
    }
}