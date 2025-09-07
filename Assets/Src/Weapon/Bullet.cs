using UnityEngine;
using UnityEngine.Events;

namespace Test2
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private float damage;

        private float distanceSqrt;
        private Vector3 startPosition;
        
        public UnityEvent OnImpact { get; } = new();

        private void Awake()
        {
            distanceSqrt = Store.Instance.GameConfig.BulletDistance;
        }

        public void SetStartPosition(Vector3 startPosition)
        {
            this.startPosition = startPosition;
        }

        private void Update()
        {
            transform.position += transform.forward * (speed * Time.deltaTime);
            
            if ((startPosition - transform.position).sqrMagnitude >= distanceSqrt)
                OnImpact.Invoke();
        }

        private void OnTriggerEnter(Collider other)
        {
            UnitHealth health = other.gameObject.GetComponent<UnitHealth>();
            if (health == null)
                return;
            
            health.SetDamage(damage);
            OnImpact.Invoke();
        }
    }
}