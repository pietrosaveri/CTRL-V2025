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

        private Transform startPoint;

        void Awake()
        {
            // the first child must be the LaserBody
            body = transform.GetChild(0);
            col = body.GetComponent<BoxCollider2D>();
            sr = body.GetChild(0).GetComponent<SpriteRenderer>();

            startPoint = transform.GetChild(1).transform;
            switch (direction)
            {
                case LaserDirection.Right:
                    startPoint.rotation = Quaternion.Euler(0, 0, 270);
                    sr.transform.rotation = Quaternion.Euler(0, 0, 90);
                    break;
                case LaserDirection.Left:
                    startPoint.rotation = Quaternion.Euler(0, 0, 90);
                    sr.transform.rotation = Quaternion.Euler(0, 0, 90);
                    break;
                case LaserDirection.Up:
                    startPoint.rotation = Quaternion.Euler(0, 0, 0);
                    break;
                case LaserDirection.Down:
                    startPoint.rotation = Quaternion.Euler(0, 0, 180);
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
                yield return new WaitForSeconds(initialDelay);

            while (true)
            {
                yield return FireLaser();
                yield return new WaitForSeconds(offTime);
            }
        }

        IEnumerator FireLaser()
        {
            // ---- ANIMATION: CHARGE ----
            SetTriggerSafe("Charge");

            float currentLength = 0f;
            float timer = 0f;

            col.enabled = true;
            sr.enabled = true;

            // ---- ANIMATION: FIRE ----
            SetTriggerSafe("Fire");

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

                Vector2 origin1 = (Vector2)transform.position + perpOffset;
                Vector2 origin2 = (Vector2)transform.position - perpOffset;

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

            // ---- ANIMATION: IDLE ----
            SetTriggerSafe("Idle");
        }

        void UpdateLaser(float currentLength)
        {
            // Adjust laser sprite and collider based on direction
            switch (direction)
            {
                case LaserDirection.Right:
                    body.localPosition = new Vector3(currentLength / 2f, 0f, 0f);
                    body.localScale = new Vector3(currentLength, 1f, 1f);
                    break;

                case LaserDirection.Left:
                    body.localPosition = new Vector3(-currentLength / 2f, 0f, 0f);
                    body.localScale = new Vector3(currentLength, 1f, 1f);
                    break;

                case LaserDirection.Up:
                    body.localPosition = new Vector3(0f, currentLength / 2f, 0f);
                    body.localScale = new Vector3(1f, currentLength, 1f);
                    break;

                case LaserDirection.Down:
                    body.localPosition = new Vector3(0f, -currentLength / 2f, 0f);
                    body.localScale = new Vector3(1f, currentLength, 1f);
                    break;
            }
        }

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
            animator.ResetTrigger("Idle");
            animator.ResetTrigger("Charge");
            animator.ResetTrigger("Fire");

            animator.SetTrigger(triggerName);
        }
    }
}
