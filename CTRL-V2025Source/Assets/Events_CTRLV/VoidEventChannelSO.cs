using System;
using UnityEngine;

namespace Events_CTRLV
{
    /// <summary>
    /// ScriptableObject event channel that broadcasts a simple "void" event.
    /// Listeners subscribe in OnEnable and unsubscribe in OnDisable.
    /// </summary>
    [CreateAssetMenu(menuName = "Events/Void Event Channel")]
    public class VoidEventChannelSO : ScriptableObject
    {
        public event Action OnEventRaised;
        
        // Raise the event to all registered listeners.
        public void RaiseEvent()
        {
            OnEventRaised?.Invoke();
        }
    }
}
