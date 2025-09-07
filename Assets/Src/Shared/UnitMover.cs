using System;
using UnityEngine;

namespace Test2
{
    public class UnitMover : MonoBehaviour
    {
        [SerializeField] private float movementSpeed;
        [SerializeField] private CharacterController characterController;

        private IMoveDirectionProvider moveDirectionProvider;
        private IMoveDirectionData moveDirectionData;
        
        private void Awake()
        {
            moveDirectionProvider = this.GetInParent<IMoveDirectionProvider>();
            moveDirectionData = this.GetInParent<IMoveDirectionData>();
        }

        private void Update()
        {
            moveDirectionProvider.UpdateMoveDirection();
            Vector3 direction = moveDirectionData.Value;
            characterController.Move(direction * (movementSpeed * Time.deltaTime));
        }
    }
}