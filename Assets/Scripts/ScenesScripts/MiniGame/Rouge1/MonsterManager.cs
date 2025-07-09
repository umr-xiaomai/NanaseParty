using Common;
using System.Collections;
using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;
namespace ScenesScripts.MiniGame.Rouge1
{
    public class MonsterManager : MonoBehaviour
    {
        [Title("宝箱预制体")]
        public GameObject baoXiangPrefab;

        [Title("新怪兽Z轴位置")]
        public float newMonsterZ = 3.5f;

        public List<GameObject> ordinaryMonsterList;
        public List<GameObject> BossMonsterList;
        [Title("下一个boss怪物 ")]
        public int nextBoss = 8;
        /// <summary>
        /// 怪兽血量等级 
        /// </summary>
        public long bloodLevel = 1;
        public void StartGame ()
        {
            nextBoss = GameAPI.GetRandomInAB(8, 15);
            StartCoroutine(UpdateMonsterBloodCall());
        }

        public void GenerateMonster (Vector3 position, Quaternion rotation, Transform parent)
        {
            if (nextBoss > 0)//普通怪物
            {
                System.Numerics.BigInteger bloodVolume = GameAPI.GetRandomInAB(3, 7) * bloodLevel;
                var _monster = GetRandomItem(ordinaryMonsterList);
                Debug.Log(_monster.name);
                position.z = newMonsterZ;
                newMonsterZ = -newMonsterZ;
                var _obj = Instantiate(_monster, position, rotation);
                _obj.tag = "Monster";
                _obj.transform.SetParent(parent);
                _obj.GetComponent<MonstersController>().bloodVolume = bloodVolume;
                nextBoss--;
            }
            else //boss
            {
                System.Numerics.BigInteger bloodVolume = GameAPI.GetRandomInAB(70, 100) * bloodLevel;
                var _monster = GetRandomItem(BossMonsterList);
                Debug.Log(_monster.name);
                var _obj = Instantiate(_monster, position, rotation);
                _obj.tag = "Monster";
                _obj.transform.SetParent(parent);
                _obj.GetComponent<MonstersController>().bloodVolume = bloodVolume;
                nextBoss = GameAPI.GetRandomInAB(6, 10);
            }

        }
        public void GenerateBaoXiang (Vector3 position, Quaternion rotation, Transform parent)
        {
            Instantiate(baoXiangPrefab, position, rotation).transform.SetParent(parent);
        }
        public GameObject GetRandomItem (List<GameObject> list)
        {
            var _index = GameAPI.GetRandomInAB(0, list.Count - 1);
            return list[_index];
        }
        private IEnumerator UpdateMonsterBloodCall ()
        {
            while (true)
            {
                yield return new WaitForSeconds(10);
                bloodLevel++;
            }
        }
        private void Update ()
        {
            if (!Rouge1GameManager.isPlaying)
            {
                StopAllCoroutines();
                return;
            }
        }
    }
}