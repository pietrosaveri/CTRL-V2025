using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Google Form Settings", menuName = "Data/Google Form Settings")]
public class GoogleFormSettingsSO : ScriptableObject
{
    [SerializeField] private string url;

    [SerializeField] 
    private List<GoogleFormField> fields = new List<GoogleFormField>();

    public string Url => url;
    public IReadOnlyList<GoogleFormField> Fields => fields;

#if UNITY_EDITOR
    [Multiline]
    public string Description = "";
#endif
}


[System.Serializable]
public class GoogleFormField
{
    public string label;      // e.g. "Age", "Score", "Feedback"
    public string entryId;    // e.g. entry.123456
}
