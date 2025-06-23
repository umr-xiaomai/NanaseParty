using Common;
using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;
namespace ScenesScripts.MiniGame.Rouge1
{
    public class InfiniteMap : MonoBehaviour
    {
        [Title("玩家角色")]
        public Transform player;
        [Title("地图块预制体数组")]
        public GameObject[] mapPrefabs;
        [Title("预加载的地图块数量")]
        public int preloadCount = 3;
        [Title("销毁后方地图块的距离（X轴）")]
        public float destroyDistance = 50f;

        private Queue<GameObject> activeMaps = new Queue<GameObject>();

        [Title("下一个地图块的X轴起始位置")]
        private float nextXPos = 0;

        [Title("怪物生成器")]
        public MonsterManager monsterManager;



        private void Start ()
        {
            // 初始生成地图块
            for (int i = 0; i < preloadCount; i++)
            {
                GenerateNextMap();
            }
        }

        private void Update ()
        {
            // 销毁玩家后方的地图块（基于X轴距离）
            if (activeMaps.Count > 0)
            {
                GameObject oldestMap = activeMaps.Peek();
                if (player.position.x - oldestMap.transform.position.x > destroyDistance)
                {
                    Destroy(oldestMap);
                    activeMaps.Dequeue();
                }
            }


            // 动态生成前方地图块
            if (activeMaps.Count < preloadCount)
            {
                GenerateNextMap();
            }
        }

        public void GenerateNextMap ()
        {
            // 随机选择预制体并实例化
            var _position = new Vector3(nextXPos, 0, 0);
            GameObject map = Instantiate(
                mapPrefabs[GameAPI.GetRandomInAB(0, mapPrefabs.Length - 1)], _position
                ,    // X轴递增，Y和Z固定
                Quaternion.identity
            );
            monsterManager.GenerateMonster(_position, Quaternion.Euler(new Vector3(0, -90, 0)), map.transform);

            nextXPos += 50f;
            activeMaps.Enqueue(map);

            // 可选：自动添加右侧触发器
            AddTriggerToMapEnd(map);
        }

        // 在地图块右侧边缘添加触发器
        private void AddTriggerToMapEnd (GameObject map)
        {
            GameObject triggerObj = new GameObject("MapTrigger");
            triggerObj.transform.SetParent(map.transform);
            triggerObj.transform.localPosition = new Vector3(5f, 0, 0); // 假设地图块中心在原点，长度为10

            BoxCollider collider = triggerObj.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(0.1f, 5f, 10f); // 薄片触发器覆盖右侧边缘

            triggerObj.AddComponent<MapTrigger>().mapManager = this;
        }
    }

}
