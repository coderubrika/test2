using UnityEngine;

namespace Test2
{
    public class EnemyMoveDirectionProvider : MonoBehaviour, IMoveDirectionProvider
    {
        [SerializeField] private Transform selfTransform;
        [SerializeField] private float minDistance;
        
        private ITargetData targetData;
        private IMoveDirectionData moveDirectionData;
        private ITargetDistanceData targetDistanceData;
        
        private void Awake()
        {
            targetDistanceData = this.GetInParent<ITargetDistanceData>();
            targetData = this.GetInParent<ITargetData>();
            moveDirectionData = this.GetInParent<IMoveDirectionData>();
        }

        public void UpdateMoveDirection()
        {
            Vector3 rawDirection = targetData.Value.position - selfTransform.position;
            float distance = rawDirection.magnitude;
            targetDistanceData.Value = distance;
            
            moveDirectionData.Value = distance <= minDistance 
                ? Vector3.zero 
                : rawDirection / distance;
        }
    }
}