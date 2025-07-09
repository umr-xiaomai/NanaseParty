using System.Collections;
using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class SwordShootController : MonoBehaviour
    {
        [Title("默认剑")]
        public GameObject defaultSword;

        [Title("强化宝剑")]
        public List<GameObject> Enhancedsword;

        [Title("生成间隔")]
        public float spawnInterval = 1f;

        [Title("飞行速度")]
        public float swordSpeed = 30f;

        [Title("穿透次数")]
        public int penetrationCount = 0;

        [Title("射击举距离")]
        public float swordTime = 2f;

        public Rouge1GameManager gameManager;

        public System.Numerics.BigInteger strength = 3;

        public void StartGame ()
        {
            StartCoroutine(CreatSword());
        }
        private IEnumerator CreatSword ()
        {
            while (true)
            {
                var _positon = this.transform.position;
                _positon.y += 1.88f;
                _positon.x += 1.5f;
                var _sw = Instantiate(defaultSword, _positon, Quaternion.Euler(new Vector3(90, 0, -90))).AddComponent<SwordProjectile>();
                _sw.strength = strength;
                _sw.swordSpeed = swordSpeed;
                _sw.penetrationCount = penetrationCount;
                _sw.swordTime = swordTime;
                gameManager.PlayShootEffict();
                yield return new WaitForSeconds(1 / spawnInterval);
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