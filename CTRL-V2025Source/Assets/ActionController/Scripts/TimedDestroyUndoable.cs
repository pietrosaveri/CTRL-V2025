using UnityEngine;
using System.Collections;

public class TimedDestroyUndoable : MonoBehaviour
{
    [SerializeField] private Material hologramMaterial;

    private SpriteRenderer spriteRenderer;
    private Material runtimeMat;

    private Coroutine destroyCoroutine;
    private float duration;

    private void Awake()
    {
        hologramMaterial = new Material(Resources.Load<Material>("Holographic"));
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // 🔹 CHIAMALA OGNI VOLTA CHE FAI PASTE / UNDO
    private void ApplyHologram()
    {
        if (spriteRenderer == null || hologramMaterial == null)
            return;

        // Materiale unico per questa istanza
        runtimeMat = Instantiate(hologramMaterial);
        spriteRenderer.material = runtimeMat;

        // Reset parametri shader
        runtimeMat.SetFloat("_Alpha", 1f);
    }

    public void StartTimer(float time)
    {
        duration = time;

        ApplyHologram(); // 👈 FONDAMENTALE

        if (destroyCoroutine != null)
            StopCoroutine(destroyCoroutine);

        destroyCoroutine = StartCoroutine(DestroyRoutine());
    }

    public void ResetTimer()
    {
        StartTimer(duration);
    }

    public void CancelDestroy()
    {
        if (destroyCoroutine != null)
        {
            StopCoroutine(destroyCoroutine);
            destroyCoroutine = null;
        }

        if (runtimeMat != null)
            runtimeMat.SetFloat("_Alpha", 1f);
    }

    private IEnumerator DestroyRoutine()
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = 1f - (t / duration);

            if (runtimeMat != null)
                runtimeMat.SetFloat("_Alpha", alpha);

            yield return null;
        }

        Destroy(gameObject);
    }
}
