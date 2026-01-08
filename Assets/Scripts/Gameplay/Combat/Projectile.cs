using UnityEngine;

namespace ZombieSurvivors.Gameplay.Combat
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float _speed = 25f;
        [SerializeField] private float _damage = 5f;
        [SerializeField] private float _lifeTime = 3f;
        
        private Vector3 _direction;

        public void SetDirection(Vector3 direction)
        {
            _direction = direction;
            transform.forward = _direction;
            Destroy(gameObject, _lifeTime);
        }

        private void Update()
        {
            transform.position += _direction * _speed * Time.deltaTime;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}