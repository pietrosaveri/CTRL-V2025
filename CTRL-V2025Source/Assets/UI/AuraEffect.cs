using UnityEngine;

public class AuraEffect : MonoBehaviour
{
    [SerializeField] private Color auraColor = new Color(0.5f, 1f, 0.5f);
    [SerializeField] private float auraScale = 1.15f;
    [SerializeField] private int auraSortingOffset = -1;

    private SpriteRenderer _mainRenderer;
    private GameObject _auraObject;
    private SpriteRenderer _auraRenderer;

    void Awake()
    {
        _mainRenderer = GetComponent<SpriteRenderer>();
        if (_mainRenderer == null)
        {
            Debug.LogWarning("AuraEffect requires a SpriteRenderer on the same GameObject!");
            return;
        }

        // Reuse existing Aura child if present; remove duplicates
        Transform firstAura = null;
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            if (child.name == "Aura")
            {
                if (firstAura == null) firstAura = child; else Destroy(child.gameObject);
            }
        }

        if (firstAura != null)
        {
            _auraObject = firstAura.gameObject;
        }
        else
        {
            _auraObject = new GameObject("Aura");
            _auraObject.transform.SetParent(transform);
            _auraObject.transform.localPosition = Vector3.zero;
        }

        _auraObject.transform.localScale = Vector3.one * auraScale;
        _auraObject.layer = LayerMask.NameToLayer("Copyable");

        _auraRenderer = _auraObject.GetComponent<SpriteRenderer>();
        if (_auraRenderer == null) _auraRenderer = _auraObject.AddComponent<SpriteRenderer>();
        _auraRenderer.sprite = _mainRenderer.sprite;
        _auraRenderer.color = auraColor;
        _auraRenderer.sortingLayerID = _mainRenderer.sortingLayerID;
        _auraRenderer.sortingOrder = _mainRenderer.sortingOrder + auraSortingOffset;
        _auraRenderer.material = new Material(Shader.Find("Sprites/Default"));
        // hidden by default, shown only when highlighted
        _auraObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (_auraObject != null)
            Destroy(_auraObject);
    }

    // Optional API for dynamic control
    public void SetVisible(bool visible)
    {
        if (_auraObject != null)
            _auraObject.SetActive(visible);
    }

    public void SetColor(Color color)
    {
        if (_auraRenderer != null)
            _auraRenderer.color = color;
    }
}