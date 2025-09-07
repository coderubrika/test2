using UnityEngine;

namespace Test2
{
    public class EnemyContext : MonoBehaviour, 
        IRotationData, 
        IMoveDirectionData, 
        ITargetData, 
        IHealthData,
        ITargetDistanceData
    {
        [SerializeField] private ResetMono[] resets;
        
        Quaternion IRotationData.Value { get; set; }

        Vector3 IMoveDirectionData.Value { get; set; }
        
        Transform ITargetData.Value { get; set; }
        
        float IHealthData.Value { get; set; }

        float ITargetDistanceData.Value { get; set; }

        public void Init()
        {
            foreach (var reset in resets)
                reset.ResetState();
        }
    }
}