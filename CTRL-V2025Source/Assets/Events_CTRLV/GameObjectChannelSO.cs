using UnityEngine;
using UnityEngine.Events;

namespace Events_CTRLV
{
    [CreateAssetMenu(menuName = "Events/GameObject Event Channel")]
    public class GameObjectEventChannelSO : ScriptableObject
    {
        public UnityAction<GameObject> OnEventRaised;

        public void RaiseEvent(GameObject obj)
        {
            OnEventRaised?.Invoke(obj);
        }
    }
}