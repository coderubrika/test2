using System.Linq;
using UnityEngine;

namespace Test2
{
    public class Startup : MonoBehaviour
    {
        [SerializeField] private Transform startTransform;
        [SerializeField] private PlayerContext playerContextPrefab;
        [SerializeField] private CameraContext cameraContextPrefab;
        [SerializeField] private Weapon[] weaponsPrefabs;
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private EnemyContext[] enemiesPrefabs;
        
        private void Awake()
        {
            Store.Instance.GameConfig = gameConfig;
            
            Store.Instance.Weapons = weaponsPrefabs.Select(prefab =>
            {
                Weapon weapon = Instantiate(prefab);
                weapon.Deactivate();
                weapon.gameObject.SetActive(false);
                return weapon;
            }).ToArray();
            
            Store.Instance.BulletsPool = new MonoPool<Bullet>(bulletPrefab, transform);
            
            PlayerContext playerContext = Instantiate(playerContextPrefab);
            playerContext.transform.position = startTransform.position;
            playerContext.transform.rotation = startTransform.rotation;
            playerContext.Init();
            Store.Instance.EnemiesPoolArray = enemiesPrefabs
                .Select(prefab => new MonoPool<EnemyContext>(
                    prefab, 
                    transform,
                    initializer: item =>
                    {
                        ITargetData data = item;
                        data.Value = playerContext.transform;
                        IHealthData playerHealthData = playerContext;
                        item.GetComponent<EnemyTouchAttack>().SetTargetHealthData(playerHealthData);
                    }))
                .ToArray();
            
            CameraContext cameraContext = Instantiate(cameraContextPrefab);
            ITargetData targetData = cameraContext;
            targetData.Value = playerContext.transform;
            
            ICameraData cameraData = cameraContext;
            cameraData.Value = cameraContext.GetComponent<Camera>();
        }
    }
}
