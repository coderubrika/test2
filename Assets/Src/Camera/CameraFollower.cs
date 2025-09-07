using UnityEngine;

namespace Test2
{
    public class CameraFollower : MonoBehaviour
    {
        [SerializeField] private Vector3 offset;
        [SerializeField] private float smooth;
        [SerializeField] private Transform selfTransform;
        
        private ITargetData targetData;
        
        private void Awake()
        {
            targetData = this.GetInParent<ITargetData>();
        }

        private void Update()
        {
            selfTransform.position = Vector3.Lerp(selfTransform.position, targetData.Value.position + offset, smooth * Time.deltaTime);
        }
    }
}