using UnityEngine;

namespace Events_CTRLV
{
    public class EnemyResetCollisionsOnAwake : MonoBehaviour
    {
        void Awake()
        {
            int playerLayer = LayerMask.NameToLayer("Player");
            int deadPixelLayer = LayerMask.NameToLayer("EnemyDeadPixel");
            int bugLayer = LayerMask.NameToLayer("EnemyBug");

            // Active collisions with all enemies
            Physics2D.IgnoreLayerCollision(playerLayer, deadPixelLayer, false);
            Physics2D.IgnoreLayerCollision(playerLayer, bugLayer, false);
        }

    }
}
