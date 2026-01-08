using UnityEngine;
using Zenject;
using ZombieSurvivors.Gameplay.Items;

namespace ZombieSurvivors.Gameplay.Player
{
    public class ExperienceCollector : MonoBehaviour
    {
        [SerializeField] private float _collectionRadius = 3f;
        [Inject] private PlayerStats _stats;

        private void Start()
        {
            _stats.OnExpRadiusChanged += (bonus) => _collectionRadius += bonus;
        }
        private void Update()
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, _collectionRadius);
            
            foreach (var hit in colliders)
            {
                if (hit.TryGetComponent(out ExperienceGem gem))
                {
                    gem.Collect(transform);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, _collectionRadius);
        }
    }
}