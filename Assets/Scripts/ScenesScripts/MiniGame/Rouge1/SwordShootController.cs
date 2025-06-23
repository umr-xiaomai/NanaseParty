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




        public void Start ()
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
                var _sw = Instantiate(defaultSword, _positon, Quaternion.Euler(new Vector3(90, 0, -90)));
                _sw.AddComponent<SwordProjectile>();
                yield return new WaitForSeconds(1f / spawnInterval);
            }
        }


    }
}