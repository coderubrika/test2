using UnityEngine;

namespace Test2
{
    public class EnemyTouchAttack : ResetMono
    {
        [SerializeField] private float minDistance;
        [SerializeField] private float attackTimeRate;
        [SerializeField] private float damage;
        
        private ITargetDistanceData targetDistanceData;
        private IHealthData targetHealthData;
        private float currentAttackTimer;
        
        private void Awake()
        {
            targetDistanceData = this.GetInParent<ITargetDistanceData>();
        }
        
        public void SetTargetHealthData(IHealthData data)
        {
            targetHealthData = data;
        }

        private void Update()
        {
            if (targetHealthData == null)
            {
                return;    
            }
            
            
            currentAttackTimer += Time.deltaTime;
            if (currentAttackTimer >= attackTimeRate)
            {
                currentAttackTimer = 0;
                if (targetDistanceData.Value <= minDistance)
                    targetHealthData.Value -= damage;
            }
        }

        public override void ResetState()
        {
            currentAttackTimer = 0;
        }
    }
}