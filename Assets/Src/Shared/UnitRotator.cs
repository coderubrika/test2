using UnityEngine;

namespace Test2
{
    public class UnitRotator : MonoBehaviour
    {
        [SerializeField] private Transform unitTransform;
        
        private IRotationProvider rotationProvider;
        private IRotationData rotationData;
        
        private void Awake()
        {
            rotationProvider = this.GetInParent<IRotationProvider>();
            rotationData = this.GetInParent<IRotationData>();
        }
        
        private void Update()
        {
            rotationProvider.UpdateRotation();
            unitTransform.rotation = rotationData.Value;
        }
    }
}