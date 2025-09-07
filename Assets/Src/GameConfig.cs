using UnityEngine;

namespace Test2
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/Game Config", order = 1)]
    public class GameConfig : ScriptableObject
    {
        [SerializeField] private float bulletDistance;

        public float BulletDistance => bulletDistance;
    }
}