using System;
using UnityEngine;

namespace Test2
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour weaponHandler;

        private void Awake()
        {
            weaponHandler.gameObject.SetActive(false);
        }

        public void Activate()
        {
            weaponHandler.gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            weaponHandler.gameObject.SetActive(false);
        }
    }
}