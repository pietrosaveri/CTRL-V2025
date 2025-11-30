using UnityEngine;

namespace Enemy
{
    public class List : MonoBehaviour
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float fireRate = 2f;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float projectileSpeed = 5f;
        [SerializeField] private float detectionRadius = 8f;

        [SerializeField] private float distanceDebug = 0f;

        private float _nextFireTime = 0f;
        private Transform _playerPosition;
        private Collider2D _playerCollider;


        private void Start()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                _playerPosition = playerObj.transform;
                _playerCollider = playerObj.GetComponent<Collider2D>();
            }
        }


        private void Update()
        {
            if (_playerPosition == null) return;

            // When to shoot
            float distance = Vector2.Distance(transform.position, _playerPosition.position);
            distanceDebug = distance;
            if (distance <= detectionRadius && Time.time >= _nextFireTime)
            {
                Debug.Log("Detected");
                Shoot();
                _nextFireTime = Time.time + fireRate;
            }
        }

        // Shoot
        private void Shoot()
        {
            Debug.Log("Shoot!");
            // From base to center of the player
            Vector3 targetPos = _playerPosition.position;
            if (_playerCollider != null)
            {
                targetPos += new Vector3(0, _playerCollider.bounds.size.y / 2f, 0);
            }
            Vector2 direction = (targetPos - firePoint.position).normalized;
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            proj.GetComponent<Projectile>().Initialize(direction, projectileSpeed);
        }

        #region Gizmo
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);

            Gizmos.DrawSphere(transform.position, detectionRadius);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
        #endregion
    }
}