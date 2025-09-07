using System.Collections.Generic;

namespace Test2
{
    public class EnemyDeathCatcher
    {
        private readonly HashSet<EnemyContext>[] enemyContexts;
        private readonly List<EnemyContext> enemyContextsTmp = new();
        
        public EnemyDeathCatcher()
        {
            enemyContexts = new HashSet<EnemyContext>[Store.Instance.EnemiesPoolArray.Length];
            for (int i = 0; i < enemyContexts.Length; i++)
                enemyContexts[i] = new HashSet<EnemyContext>();
        }
        
        public void AddToCheck(EnemyContext enemy, int poolIdx)
        {
            enemyContexts[poolIdx].Add(enemy);
        }

        public void Check()
        {
            for (int i = 0; i < enemyContexts.Length; i++)
            {
                var items = enemyContexts[i];
                foreach (var item in items)
                {
                    IHealthData healthData = item;
                    if (healthData.Value <= 0)
                        enemyContextsTmp.Add(item);
                }

                foreach (var item in enemyContextsTmp)
                {
                    items.Remove(item);
                    Store.Instance.EnemiesPoolArray[i].Despawn(item);
                }
                
                enemyContextsTmp.Clear();
            }
        }
    }
}