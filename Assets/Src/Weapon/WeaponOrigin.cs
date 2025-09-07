using UnityEngine;

namespace Test2
{
    public class WeaponOrigin : MonoBehaviour
    {
        [SerializeField] private Transform weaponOrigin;

        public Transform Origin => weaponOrigin;
    }
}