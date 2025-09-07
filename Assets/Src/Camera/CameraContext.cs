using UnityEngine;

namespace Test2
{
    public class CameraContext : MonoBehaviour, ITargetData, ICameraData
    { 
        Transform ITargetData.Value { get; set; }
        Camera ICameraData.Value { get; set; }
    }
}