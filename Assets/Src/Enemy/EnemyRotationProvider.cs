using UnityEngine;

namespace Test2
{
    public class EnemyRotationProvider : MonoBehaviour, IRotationProvider
    {
        private IMoveDirectionData moveDirectionData;
        private IRotationData rotationData;
        
        private void Awake()
        {
            moveDirectionData = this.GetInParent<IMoveDirectionData>();
            rotationData = this.GetInParent<IRotationData>();
        }
        
        public void UpdateRotation()
        {
            if (moveDirectionData.Value == Vector3.zero)
                return;
            rotationData.Value = Quaternion.LookRotation(moveDirectionData.Value);
        }
    }
}