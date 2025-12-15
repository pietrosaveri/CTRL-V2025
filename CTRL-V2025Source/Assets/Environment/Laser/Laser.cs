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
        [SerializeField] private float laserWidth = 1f; // larghezza/altezza del quadrato
        [SerializeField] private LaserDirection direction = LaserDirection.Right;

        [Header("Timing")]
        [SerializeField] private float holdTime = 0.6f;    // tempo ON
        [SerializeField] private float offTime = 1.2f;     // tempo OFF
        [SerializeField] private float initialDelay = 0f;  // ritardo iniziale

        [Header("Collision")]
        [SerializeField] private LayerMask solidMask; // layer dei muri / blocchi piazzabili

        private Transform body;
        private BoxCollider2D col;
        private SpriteRenderer sr;

        void Awake()
        {
            // il primo figlio deve essere il LaserBody
            body = transform.GetChild(0);
            col = body.GetComponent<BoxCollider2D>();
            sr = body.GetComponent<SpriteRenderer>();

            col.enabled = false;
            sr.enabled = false;
        }

        void Start()
        {
            StartCoroutine(LaserLoop());
        }

        IEnumerator LaserLoop()
        {
            // applica ritardo iniziale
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
            float currentLength = 0f;
            float timer = 0f;

            col.enabled = true;
            sr.enabled = true;

            while (timer < holdTime)
            {
                timer += Time.deltaTime;

                // Calcola targetLength usando due raycast ai bordi del laser
                Vector2 dirVector = DirectionToVector(direction);
                Vector2 perpOffset;

                if (direction == LaserDirection.Right || direction == LaserDirection.Left)
                    perpOffset = new Vector2(0f, laserWidth / 2f); // verticale
                else
                    perpOffset = new Vector2(laserWidth / 2f, 0f); // orizzontale

                Vector2 origin1 = (Vector2)transform.position + perpOffset;
                Vector2 origin2 = (Vector2)transform.position - perpOffset;

                RaycastHit2D hit1 = Physics2D.Raycast(origin1, dirVector, maxLength, solidMask);
                RaycastHit2D hit2 = Physics2D.Raycast(origin2, dirVector, maxLength, solidMask);

                float targetLength = maxLength;
                if (hit1) targetLength = Mathf.Min(targetLength, hit1.distance);
                if (hit2) targetLength = Mathf.Min(targetLength, hit2.distance);

                // Cresce gradualmente
                currentLength = Mathf.MoveTowards(currentLength, targetLength, growSpeed * Time.deltaTime);

                // Aggiorna sprite e collider
                UpdateLaser(currentLength);

                yield return null;
            }

            col.enabled = false;
            sr.enabled = false;
        }

        void UpdateLaser(float currentLength)
        {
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
                case LaserDirection.Left: return Vector2.left;
                case LaserDirection.Up: return Vector2.up;
                case LaserDirection.Down: return Vector2.down;
                default: return Vector2.right;
            }
        }
    }
}