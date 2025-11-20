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

        private float _nextFireTime = 0f;
        private Transform _player;

        private void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        private void Update()
        {
            if (_player == null) return;

            float distance = Vector2.Distance(transform.position, _player.position);
            if (distance <= detectionRadius && Time.time >= _nextFireTime)
            {
                Shoot();
                _nextFireTime = Time.time + fireRate;
            }
        }

        private void Shoot()
        {
            Vector2 direction = (_player.position - firePoint.position).normalized;
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            proj.GetComponent<Projectile>().Initialize(direction, projectileSpeed);
        }
    }
}