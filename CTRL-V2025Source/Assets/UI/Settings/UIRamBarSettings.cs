using UnityEngine;

[CreateAssetMenu(
    fileName = "UIRamBarSettings",
    menuName = "UI/UIRamBarSettings",
    order = 0
)]
public class UIRamBarSettings : ScriptableObject
{
    [Header("Animations speed")]
    
    [Tooltip("The speed in which the increment is animated")]
    public float incrementSpeed = 5f;
    
    [Tooltip("The speed in which the decrement is animated")]
    public float decrementSpeed = 1f;
    
    [Header("RAM Bar colors")]

    [Tooltip("Color to use for when the RAM bar is between 0% and 25%.")]
    public Color lowBarColor = Color.green;

    [Tooltip("Color to use for when the RAM bar is between 26% and 50%.")]
    public Color midLowBarColor = new Color(0.5f, 1f, 0f);

    [Tooltip("Color to use for when the RAM bar is between 51% and 75%.")]
    public Color midHighBarColor = new Color(0.8f, 0.8f, 0f);

    [Tooltip("Color to use for when the RAM bar is between 76% and 100%.")]
    public Color highBarColor = new Color(1f, 0.5f, 0f);

    [Tooltip("Color to use for when the RAM bar is in CRITICAL STATE (overrides any other color).")]
    public Color criticalBarColor = Color.red;
}