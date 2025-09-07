using UnityEngine;

namespace Test2
{
    public class PlayerDeath : MonoBehaviour
    {
        private IHealthData healthData;
        private GameObject playerGO;
        
        private void Awake()
        {
            healthData = this.GetInParent<IHealthData>();
            playerGO = this.GetInParent<PlayerContext>().gameObject;
        }

        private void Update()
        {
            if (healthData.Value <= 0)
            {
                playerGO.SetActive(false);
            }
        }
    }
}