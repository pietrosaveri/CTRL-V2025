using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GoogleFormSubmitEventTrigger : MonoBehaviour
{
    [SerializeField] GoogleFormDataEventChannelSO formDataEventChannelSO;
    
    [SerializeField] private TextMeshProUGUI question1;
    [SerializeField] private TextMeshProUGUI question2;
    [SerializeField] private TextMeshProUGUI question3;
    
    [SerializeField] private string videogameName = "Space Invaders";
    
    private void Awake() 
    {
        if (formDataEventChannelSO == null)
        {
            formDataEventChannelSO = Resources.Load<GoogleFormDataEventChannelSO>("GameManagement/DataManager/GoogleFormManager/Events/SubmitCommentEvent");    
        }
    }

    public void OnSubmitButtonClicked()
    {
        var data = new Dictionary<string, string>
        {
            { "Question1", question1.text },
            { "Question2", question2.text },
            { "Question3", question3.text },
        };

        GoogleFormData formData = new GoogleFormData(data);
        formDataEventChannelSO.RaiseEvent(formData);
    }

}
