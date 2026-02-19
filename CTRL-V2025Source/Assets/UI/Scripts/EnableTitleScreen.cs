using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnableTitleScreen : MonoBehaviour
{
    [Header("Objects to Enable")]
    [SerializeField] private List<GameObject> objectsToEnable = new List<GameObject>();

    [Header("Delay Before Enabling")]
    [SerializeField] private float delay = 1f;

    [Header("Disable On Start (Optional)")]
    [SerializeField] private bool disableOnStart = true;

    private void Start()
    {
        if (disableOnStart)
        {
            foreach (var obj in objectsToEnable)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        StartCoroutine(EnableAfterDelay());
    }

    private IEnumerator EnableAfterDelay()
    {
        yield return new WaitForSeconds(delay);

        foreach (var obj in objectsToEnable)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}