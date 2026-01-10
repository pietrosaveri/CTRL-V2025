using System.Collections;
using UnityEngine;

namespace Environment.Laser
{
    public enum LaserDirection
    {
        Right,
        Left,
        Up,
        Down
    }

    public class Laser : MonoBehaviour
    {
        [Header("Laser Settings")]
        [SerializeField] private float maxLength = 20f;
        [SerializeField] private float growSpeed = 30f;
        [SerializeField] private float laserWidth = 1f; // width/height of the square
        [SerializeField] private LaserDirection direction = LaserDirection.Right;
        
        [Header("Origin Offset")]
        [SerializeField] private float originOffset = 0.4f;

        [Header("Timing")]
        [SerializeField] private float holdTime = 0.6f;    // ON time
        [SerializeField] private float offTime = 1.2f;     // OFF time
        [SerializeField] private float initialDelay = 0f;  // initial delay

        [Header("Collision")]
        [SerializeField] private LayerMask solidMask; // layer of walls / placeable blocks

        [Header("Animation")]
        [SerializeField] private Animator animator; // optional animator for laser animations

        private Transform body;
        private BoxCollider2D col;
        private SpriteRenderer sr;

        private Transform laserBase;

        void Awake()
        {
            // the first child must be the LaserBody
            body = transform.GetChild(0);
            col = body.GetComponent<BoxCollider2D>();
            sr = body.GetChild(0).GetComponent<SpriteRenderer>();
            // Base of the laser
            laserBase = transform.GetChild(1).transform;
            
            switch (direction)
            {
                case LaserDirection.Right:
                    laserBase.rotation = Quaternion.Euler(0, 0, 270);
                    sr.transform.rotation = Quaternion.Euler(0, 0, 270);
                    break;
                case LaserDirection.Left:
                    laserBase.rotation = Quaternion.Euler(0, 0, 90);
                    sr.transform.rotation = Quaternion.Euler(0, 0, 90);
                    break;
                case LaserDirection.Up:
                    laserBase.rotation = Quaternion.Euler(0, 0, 0);
                    break;
                case LaserDirection.Down:
                    laserBase.rotation = Quaternion.Euler(0, 0, 180);
                    break;
            }

            col.enabled = false;
            sr.enabled = false;
        }

        void Start()
        {
            StartCoroutine(LaserLoop());
        }

        IEnumerator LaserLoop()
        {
            // apply initial delay
            if (initialDelay > 0f)
            {
                SetTriggerSafe("Activate");
                animator.SetFloat("Speed", 1 / initialDelay);
                
                yield return new WaitForSeconds(initialDelay);
                SetTriggerSafe("Firing");
            }
            
            while (true)
            {
                yield return FireLaser();
                
                SetTriggerSafe("Activate");
                animator.SetFloat("Speed", 1 / offTime);
                
                yield return new WaitForSeconds(offTime);
                SetTriggerSafe("Firing");
            }
        }

        IEnumerator FireLaser()
        {
            float currentLength = 0f;
            float timer = 0f;

            col.enabled = true;
            sr.enabled = true;

            while (timer < holdTime)
            {
                timer += Time.deltaTime;

                // Calculate targetLength using two raycasts at the laser edges
                Vector2 dirVector = DirectionToVector(direction);
                Vector2 perpOffset;

                if (direction == LaserDirection.Right || direction == LaserDirection.Left)
                    perpOffset = new Vector2(0f, laserWidth / 2f - 0.01f); // vertical
                else
                    perpOffset = new Vector2(laserWidth / 2f - 0.01f, 0f); // horizontal

                // Apply origin offset in opposite direction to growth to make it start from the base
                Vector2 originOffsetVec = Vector2.zero;
                switch (direction)
                {
                    case LaserDirection.Right: originOffsetVec = Vector2.left * originOffset; break;
                    case LaserDirection.Left:  originOffsetVec = Vector2.right * originOffset; break;
                    case LaserDirection.Up:    originOffsetVec = Vector2.down * originOffset; break;
                    case LaserDirection.Down:  originOffsetVec = Vector2.up * originOffset; break;
                }

                Vector2 origin1 = (Vector2)transform.position + perpOffset + originOffsetVec;
                Vector2 origin2 = (Vector2)transform.position - perpOffset + originOffsetVec;

                RaycastHit2D hit1 = Physics2D.Raycast(origin1, dirVector, maxLength, solidMask);
                RaycastHit2D hit2 = Physics2D.Raycast(origin2, dirVector, maxLength, solidMask);

                float targetLength = maxLength;
                if (hit1) targetLength = Mathf.Min(targetLength, hit1.distance);
                if (hit2) targetLength = Mathf.Min(targetLength, hit2.distance);

                // Gradually grow the laser
                currentLength = Mathf.MoveTowards(
                    currentLength,
                    targetLength,
                    growSpeed * Time.deltaTime
                );

                // Update sprite and collider
                UpdateLaser(currentLength);

                yield return null;
            }

            col.enabled = false;
            sr.enabled = false;
        }

        void UpdateLaser(float currentLength)
        {
            Vector3 offset = Vector3.zero;
            float half = currentLength / 2f;

            // offset in the opposite direction to make it start from the base
            switch (direction)
            {
                case LaserDirection.Right: offset = Vector3.left * originOffset; break;
                case LaserDirection.Left:  offset = Vector3.right * originOffset; break;
                case LaserDirection.Up:    offset = Vector3.down * originOffset; break;
                case LaserDirection.Down:  offset = Vector3.up * originOffset; break;
            }

            switch (direction)
            {
                case LaserDirection.Right:
                    body.localPosition = new Vector3(half, 0f, 0f) + offset;
                    body.localScale    = new Vector3(currentLength, 1f, 1f);
                    break;
                case LaserDirection.Left:
                    body.localPosition = new Vector3(-half, 0f, 0f) + offset;
                    body.localScale    = new Vector3(currentLength, 1f, 1f);
                    break;
                case LaserDirection.Up:
                    body.localPosition = new Vector3(0f, half, 0f) + offset;
                    body.localScale    = new Vector3(1f, currentLength, 1f);
                    break;
                case LaserDirection.Down:
                    body.localPosition = new Vector3(0f, -half, 0f) + offset;
                    body.localScale    = new Vector3(1f, currentLength, 1f);
                    break;
            }
        }

        // Used to change the direction of the laser
        Vector2 DirectionToVector(LaserDirection dir)
        {
            switch (dir)
            {
                case LaserDirection.Right: return Vector2.right;
                case LaserDirection.Left:  return Vector2.left;
                case LaserDirection.Up:    return Vector2.up;
                case LaserDirection.Down:  return Vector2.down;
                default:                   return Vector2.right;
            }
        }

        // =================================
        // Animator safe trigger wrapper
        // =================================
        private void SetTriggerSafe(string triggerName)
        {
            if (animator == null)
                return;

            // reset all triggers to avoid conflicts
            animator.ResetTrigger("Activate");
            animator.ResetTrigger("Firing");

            animator.SetTrigger(triggerName);
        }
    }
}
