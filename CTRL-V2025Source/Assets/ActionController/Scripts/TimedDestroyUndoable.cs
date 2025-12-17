using UnityEngine;
using System.Collections;

public class TimedDestroyUndoable : MonoBehaviour
{
    private Coroutine destroyCoroutine;
    private float duration;

    public void StartTimer(float time)
    {
        duration = time;
        StopTimer();
        destroyCoroutine = StartCoroutine(DestroyRoutine());
    }

    public void ResetTimer()
    {
        StartTimer(duration);
    }

    public void CancelDestroy()
    {
        StopTimer();
    }

    private void StopTimer()
    {
        if (destroyCoroutine != null)
        {
            StopCoroutine(destroyCoroutine);
            destroyCoroutine = null;
        }
    }

    private IEnumerator DestroyRoutine()
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}
