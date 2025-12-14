using UnityEngine;
using UnityEngine.Events;

namespace Events_CTRLV
{
    public class GameObjectEventListener : MonoBehaviour
    {
        [Tooltip("Event to register with.")]
        [SerializeField] private GameObjectEventChannelSO Event;

        [Tooltip("Response to invoke when the event is raised.")]
        public UnityEvent<GameObject> Response;


        private void OnEnable()
        {
            if (Event != null)
                Event.OnEventRaised += OnEventRaised;
        }

        private void OnDisable()
        {
            if (Event != null)
                Event.OnEventRaised -= OnEventRaised;
        }

        private void OnEventRaised(GameObject go)
        {
            Response?.Invoke(go);
        }
    }
}