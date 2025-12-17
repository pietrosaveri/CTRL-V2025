using UnityEngine;
using System.Collections;

public class TimedDestroyUndoable : MonoBehaviour
{
    private Coroutine destroyCoroutine;
    private float duration;
    
        private Animator animator;
    
        private static readonly int StartConsume = Animator.StringToHash("StartConsume");
        private static readonly int StopConsume  = Animator.StringToHash("StopConsume");

          private void Awake()
          {
              animator = GetComponentInChildren<Animator>();
          }
  
        
public void StartTimer(float time)
{
    duration = time;

    // fermiamo solo la coroutine, NON l'animazione
    if (destroyCoroutine != null)
    {
        StopCoroutine(destroyCoroutine);
        destroyCoroutine = null;
    }

    if (animator)
        animator.SetTrigger(StartConsume);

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
        
        if (animator) 
            animator.SetTrigger(StopConsume);
    }

    private IEnumerator DestroyRoutine()
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}
