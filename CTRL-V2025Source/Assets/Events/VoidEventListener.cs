using UnityEngine;
using UnityEngine.Events;

namespace Events
{
    public class VoidEventListener : MonoBehaviour
    {
        [SerializeField] private VoidEventChannelSO eventChannel;
        [SerializeField] private UnityEvent response;

        private void OnEnable() => eventChannel.OnEventRaised += Respond;
        private void OnDisable() => eventChannel.OnEventRaised -= Respond;

        private void Respond() => response?.Invoke();
    }
}