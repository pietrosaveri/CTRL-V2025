using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioEventTrigger : MonoBehaviour
{
    [SerializeField] private AudioEventChannelSO audioEventChannelSO;

    void Awake()
    {
        audioEventChannelSO = Resources.Load<AudioEventChannelSO>("GameManagement/AudioManager/Events/SfxEventChannel");
    }
}
