using UnityEngine;
using Random = UnityEngine.Random;

namespace Test2
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private float enemySpawnTimeRate;
        [SerializeField] private float spawnZoneRadius;
        [SerializeField] private int enemiesInWaveCount;
        [SerializeField] private float waveTimeRate;
        
        private float enemySpawnTimer;
        private MonoPool<EnemyContext>[] pools;
        private ICameraData cameraData;
        private int currentEnemiesSpawnedCount;
        private float currentWaveTimer;
        private int currentWave;
        private int enemiesInWaveCountByWave;

        private EnemyDeathCatcher enemyDeathCatcher;
        
        private void Awake()
        {
            enemyDeathCatcher = new();
            pools = Store.Instance.EnemiesPoolArray;
            cameraData = this.GetInParent<ICameraData>();
            UpdateEnemiesInWaveCountByWave();
        }

        private void Update()
        {
            enemySpawnTimer += Time.deltaTime;
            
            if (enemySpawnTimer >= enemySpawnTimeRate && currentEnemiesSpawnedCount < enemiesInWaveCountByWave)
            {
                enemySpawnTimer = 0;
                currentEnemiesSpawnedCount += 1;
                SpawnEnemy();
            }

            if (currentEnemiesSpawnedCount >= enemiesInWaveCountByWave)
            {
                currentWaveTimer += Time.deltaTime;

                if (currentWaveTimer >= waveTimeRate)
                {
                    currentWaveTimer = 0;
                    currentEnemiesSpawnedCount = 0;
                    currentWave += 1;
                    UpdateEnemiesInWaveCountByWave();
                }
            }
            
            enemyDeathCatcher.Check();
        }

        private void UpdateEnemiesInWaveCountByWave()
        {
            enemiesInWaveCountByWave = enemiesInWaveCount + currentWave * 2;
        }
        
        private void SpawnEnemy()
        {
            float len = Mathf.Clamp(currentWave, 0, pools.Length - 1);
            float place = Random.Range(0f, 1f);
            int idx = (int)Mathf.Round(len * place);
            
            EnemyContext enemyContext = pools[idx].Spawn();
            enemyContext.Init();
            enemyContext.transform.position = GetRandomPointOnCircle(spawnZoneRadius);
            enemyContext.gameObject.SetActive(true);
            enemyDeathCatcher.AddToCheck(enemyContext, idx);
        }
        
        private Vector3 GetScreenCenterToGroundIntersection()
        {
            Camera camera = cameraData.Value;
            Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
    
            return groundPlane.Raycast(ray, out float enter) 
                ? ray.GetPoint(enter) 
                : Vector3.zero;
        }
        
        private Vector3 GetRandomPointOnCircle(float radius)
        {
            Vector3 center = GetScreenCenterToGroundIntersection();
            
            Vector2 randomCircle = Random.insideUnitCircle.normalized * radius;
            return center + new Vector3(randomCircle.x, 0f, randomCircle.y);
        }
    }
}