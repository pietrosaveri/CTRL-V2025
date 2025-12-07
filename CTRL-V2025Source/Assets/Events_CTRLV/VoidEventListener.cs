using UnityEngine;
using UnityEngine.Events;

namespace Events_CTRLV
{
    public class VoidEventListener : MonoBehaviour
    {
        [SerializeField] private Events_CTRLV.VoidEventChannelSO eventChannel;
        [SerializeField] private UnityEvent response;

        private void OnEnable() => eventChannel.OnEventRaised += Respond;
        private void OnDisable() => eventChannel.OnEventRaised -= Respond;

        private void Respond() => response?.Invoke();
    }
}