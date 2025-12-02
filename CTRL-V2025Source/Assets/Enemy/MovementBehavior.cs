using UnityEngine;

namespace Enemy
{
    public abstract class MovementBehavior : MonoBehaviour
    {
        public abstract void Patrol();
        public abstract void MoveTowards(Vector2 target);
    }
}