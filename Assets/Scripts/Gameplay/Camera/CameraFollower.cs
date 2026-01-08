using UnityEngine;
using Zenject;
using ZombieSurvivors.Gameplay.Player;

namespace ZombieSurvivors.Gameplay.Camera
{
    public class CameraFollower : MonoBehaviour
    {
        [SerializeField] private Vector3 _offset = new Vector3(0, 10, -5);
        [SerializeField] private float _smoothSpeed = 5f;

        private PlayerMovement _target;

        [Inject]
        public void Construct(PlayerMovement player)
        {
            _target = player;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 desiredPosition = _target.transform.position + _offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed * Time.deltaTime);
        }
    }
}