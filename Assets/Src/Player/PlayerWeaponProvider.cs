using UnityEngine;

namespace Test2
{
    public class PlayerWeaponProvider : MonoBehaviour, IWeaponsProvider
    {
        public Weapon[] GetWeapons()
        {
            return Store.Instance.Weapons;
        }
    }
}