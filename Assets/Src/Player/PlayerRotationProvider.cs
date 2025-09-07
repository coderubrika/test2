using System;
using UnityEngine;

namespace Test2
{
    public class PlayerRotationProvider : MonoBehaviour, IRotationProvider
    {
        private IRotationData rotationData;
        
        private void Awake()
        {
            rotationData = this.GetInParent<IRotationData>();
        }

        public void UpdateRotation()
        {
            float angle = GetMouseAngle();
            rotationData.Value = AngleToQuaternion(angle);
        }
        
        private float GetMouseAngle()
        {
            Vector2 mousePosition = Input.mousePosition;
            Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
            Vector2 direction = mousePosition - screenCenter;
            
            direction = direction.normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
            return angle;
        }
        
        private Quaternion AngleToQuaternion(float angle)
        {
            float yRotation = angle - 90f;
            return Quaternion.Euler(0f, -yRotation, 0f);
        }
    }
}