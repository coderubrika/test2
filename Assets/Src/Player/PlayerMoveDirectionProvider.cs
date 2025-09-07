using System;
using UnityEngine;

namespace Test2
{
    public class PlayerMoveDirectionProvider : MonoBehaviour, IMoveDirectionProvider
    {
        private IMoveDirectionData moveDirectionData;
        
        private void Awake()
        {
            moveDirectionData = this.GetInParent<IMoveDirectionData>();
        }

        public void UpdateMoveDirection()
        {
            Vector2 moveDirection2D = TakeMoveDirection2D();
            moveDirectionData.Value = TransformDirectionToMovement(moveDirection2D);
        }
        
        private Vector2 TakeMoveDirection2D()
        {
            Vector2 moveDirection = Vector2.zero;
            moveDirection.x = Input.GetAxisRaw("Horizontal");
            moveDirection.y = Input.GetAxisRaw("Vertical");
            moveDirection = moveDirection.normalized;
            return moveDirection;
        }
        
        private Vector3 TransformDirectionToMovement(Vector2 inputDirection)
        {
            Vector3 movement = Vector3.zero;
            movement.x = inputDirection.x;
            movement.z = inputDirection.y;
            movement.y = 0;
            return movement;
        }
    }
}