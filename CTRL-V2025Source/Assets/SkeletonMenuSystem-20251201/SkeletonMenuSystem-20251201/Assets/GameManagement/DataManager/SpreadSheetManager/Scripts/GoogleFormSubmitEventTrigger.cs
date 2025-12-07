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
    [SerializeField] private TextMeshProUGUI question4;
    [SerializeField] private TextMeshProUGUI question5;
    [SerializeField] private TextMeshProUGUI question6;
    [SerializeField] private TextMeshProUGUI question7;
    [SerializeField] private TextMeshProUGUI question8;
    [SerializeField] private TextMeshProUGUI question9;
    [SerializeField] private TextMeshProUGUI question10;
    [SerializeField] private TextMeshProUGUI question11;
    [SerializeField] private TextMeshProUGUI question12;
    [SerializeField] private TextMeshProUGUI question13;
    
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
            { "Question4", question4.text },
            { "Question5", question5.text },
            { "Question6", question6.text },
            { "Question7", question7.text },
            { "Question8", question8.text },
            { "Question9", question9.text },
            { "Question10", question10.text },
            { "Question11", question11.text },
            { "Question12", question12.text },
            { "Question13", question13.text },
        };

        GoogleFormData formData = new GoogleFormData(data);
        formDataEventChannelSO.RaiseEvent(formData);
    }

}
