using UnityEngine;

namespace Test2
{
    public class PlayerShooter : MonoBehaviour
    {
        private Transform weaponOrigin;
        
        private int currentWeaponIdx;
        private Weapon[] weapons;
        private Weapon Weapon => weapons[currentWeaponIdx];
        
        private void Awake()
        {
            weapons = this.GetInParent<IWeaponsProvider>().GetWeapons();
            weaponOrigin = this.GetInParent<WeaponOrigin>().Origin;
            
            ApplyWeapon();
        }

        private void ApplyWeapon()
        {
            foreach (var weapon in weapons)
                weapon.gameObject.SetActive(false);
            
            Weapon.transform.SetParent(weaponOrigin);
            Weapon.transform.localPosition = Vector3.zero;
            Weapon.transform.localRotation = Quaternion.identity;
            Weapon.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
                Weapon.Activate();
            
            if (Input.GetMouseButtonUp(0))
                Weapon.Deactivate();

            if (Input.GetMouseButtonDown(1))
            {
                Weapon.Deactivate();
                currentWeaponIdx += 1;
                if (currentWeaponIdx >= weapons.Length)
                    currentWeaponIdx = 0;
                
                ApplyWeapon();
            }
        }
    }
}