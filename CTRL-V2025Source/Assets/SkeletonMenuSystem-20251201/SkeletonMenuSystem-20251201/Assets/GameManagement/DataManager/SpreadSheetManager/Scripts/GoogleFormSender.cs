using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public struct GoogleFormData
{
    public Dictionary<string, string> Values;

    public GoogleFormData(Dictionary<string, string> values)
    {
        Values = values;
    }
}

// class to save data to a Google form from Unity
// from https://www.youtube.com/watch?v=WM7f4yN4ZHA
// also https://www.youtube.com/watch?v=2-tUwIQmBNE

public class GoogleFormSender : MonoBehaviour
{
    [SerializeField] GoogleFormSettingsSO settings;

    [SerializeField] private string onSuccessScene;
    
    private bool _completed = false;
    private bool _success = false;

    void Awake()
    {
        if (settings == null)
        {
            settings = Resources.Load<GoogleFormSettingsSO>(
                "GameManagement/DataManager/GoogleFormManager/Settings/CommentForm"
            );

            print(settings.Fields.Count);
        }
    }

    public void SubmitForm(GoogleFormData formData)
    {
        StartCoroutine(Post(formData));
    }

    IEnumerator Post(GoogleFormData formData)
    {
        WWWForm form = new WWWForm();

        // Loop over ScriptableObject fields
        foreach (var field in settings.Fields)
        {
            if (formData.Values.TryGetValue(field.label, out string value))
            {
                form.AddField(field.entryId, value);
            }
            else
            {
                Debug.LogWarning($"No data found for field: {field.label}");
            }
        }

        using (UnityWebRequest www = UnityWebRequest.Post(settings.Url, form))
        {
            Debug.Log("Start submission");
            _completed = false;

            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                _success = true;
                Debug.Log("Form Submitted");

                SceneManager.LoadScene(onSuccessScene);
            }
            else
            {
                _success = false;
                //Debug.LogError("Form Submission Error: " + www.error);
                SceneManager.LoadScene(onSuccessScene);
            }

            Debug.Log("End submission");
            _completed = true;
        }
    }

}
