using ActionController.Settings;
using UnityEngine;

public static class DetectUtils
{
    /// <summary>
    /// Returns the nearest GameObject in view based on origin, look direction, and DetectSettings.
    /// </summary>
    public static GameObject FindCopyableInView(Vector3 origin, Vector2 lookDirection, DetectSettings settings)
    {
        if (settings == null) return null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, settings.viewDistance, settings.copyableMask);
        Debug.Log("Hits found: " + hits.Length);
        
        GameObject nearest = null;
        float bestDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            Vector2 dirToObj = (hit.transform.position - origin).normalized;
            float angle = Vector2.Angle(lookDirection, dirToObj);

            if (angle < settings.viewAngle / 2f)
            {
                float dist = Vector2.Distance(hit.transform.position, origin);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    nearest = hit.gameObject;
                }
            }
        }

        return nearest;
    }
}