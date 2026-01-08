using UnityEngine;
using ZombieSurvivors.Gameplay.Player;

namespace ZombieSurvivors.Gameplay.Items
{
    public class ExperienceGem : MonoBehaviour
    {
        [SerializeField] private int _experienceAmount = 1;
        [SerializeField] private float _moveSpeed = 10f;

        private Transform _target;
        private bool _isFollowing;

        public void Collect(Transform player)
        {
            _target = player;
            _isFollowing = true;
        }

        private void Update()
        {
            if (!_isFollowing) return;

            transform.position = Vector3.MoveTowards(transform.position, _target.position, _moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _target.position) < 0.2f)
            {
                Debug.Log($"Collected {_experienceAmount} XP!");
                if (_target.TryGetComponent(out PlayerStats stats))
                {
                    stats.AddExperience(1);
                }
                Destroy(gameObject);
            }
        }
    }
}