using UnityEngine;

public class SurfaceColor : MonoBehaviour
{
    [SerializeField] private Color color = Color.white;

    public Color Color => color;
}