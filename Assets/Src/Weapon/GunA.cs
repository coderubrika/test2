using UnityEngine;

namespace Test2
{
    public class GunA : MonoBehaviour
    {
        [SerializeField] private float shootRate;
        [SerializeField] private Transform shootTransform;
        
        private MonoPool<Bullet> bulletsPool;
        private float shootTimer;
        
        private void Awake()
        {
            bulletsPool = Store.Instance.BulletsPool;
        }

        private void OnEnable()
        {
            shootTimer = 0;
            Shoot();
        }

        private void Update()
        {
            shootTimer += Time.deltaTime;

            if (shootTimer >= shootRate)
            {
                shootTimer = 0;

                Shoot();
            }
        }

        private void Shoot()
        {
            Bullet bullet = bulletsPool.Spawn();
            
            bullet.OnImpact.AddListener(() =>
            {
                bullet.OnImpact.RemoveAllListeners();
                bulletsPool.Despawn(bullet);
            });
            
            bullet.transform.position = shootTransform.position;
            bullet.transform.rotation = shootTransform.rotation;
            bullet.SetStartPosition(bullet.transform.position);
            bullet.gameObject.SetActive(true);
        }
    }
}