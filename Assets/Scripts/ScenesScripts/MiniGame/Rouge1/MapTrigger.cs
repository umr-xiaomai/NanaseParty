using UnityEngine;
namespace ScenesScripts.MiniGame.Rouge1
{
    public class MapTrigger : MonoBehaviour
    {
        public InfiniteMap mapManager;

        void OnTriggerEnter (Collider other)
        {
            if (other.CompareTag("Player"))
            {
                mapManager.GenerateNextMap(); // 玩家触发生成新地图
            }
        }
    }
}