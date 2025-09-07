using UnityEngine;

namespace Test2
{
    public class UnitHealth : ResetMono
    {
        [SerializeField] private float health;

        private IHealthData healthData;

        private void Awake()
        {
            healthData = this.GetInParent<IHealthData>();
        }

        public override void ResetState()
        {
            healthData.Value = health;
        }

        public void SetDamage(float damage)
        {
            healthData.Value -= damage;
        }
    }
}