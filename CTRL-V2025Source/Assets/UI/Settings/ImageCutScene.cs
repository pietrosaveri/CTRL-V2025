using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Cutscenes/Image Cutscene")]
public class ImageCutscene : ScriptableObject
{
    public List<Sprite> images;
    public float imageDuration = 2f;
    public float fadeDuration = 0.5f;
}
