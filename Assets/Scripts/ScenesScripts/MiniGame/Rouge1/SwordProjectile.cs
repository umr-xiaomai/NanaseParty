
using TetraCreations.Attributes;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class SwordProjectile : MonoBehaviour
    {
        [Title("飞行速度")]
        public float swordSpeed = 30f;

        [Title("穿透次数")]
        public int penetrationCount = 0;

        [Title("射击举距离")]
        public float swordTime = 2f;

        public System.Numerics.BigInteger strength = System.Numerics.BigInteger.Zero;

        private int currentPenetrations = 0;
        private Rigidbody rb; // 假设使用2D物理系统
        public BoxCollider boxCollider;

        public void Start ()
        {
            boxCollider = GetComponent<BoxCollider>();
            rb = GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody>();
                rb.useGravity = false; // 禁用重力

            }

            // 设置初始速度（仅x轴）
            rb.velocity = new Vector2(swordSpeed, 0);
            Invoke(nameof(DestroyThis), swordTime);
        }

        public void OnTriggerEnter (Collider collision)
        {
            // 检查碰撞对象是否是应该被穿透的（根据你的游戏逻辑可能需要调整）
            if (collision.CompareTag("Monster"))
            {
                Debug.Log("击中");
                currentPenetrations++;

                // 如果穿透次数达到上限，销毁自身
                if (currentPenetrations > penetrationCount)
                {
                    DestroyThis();
                }
                collision.gameObject.GetComponent<MonstersController>().Attack(strength);
            }
        }
        private void DestroyThis ()
        {
            Destroy(gameObject);
        }

        // 或者如果你使用3D物理系统
        /*
        private Rigidbody rb;

        public void Start()
        {
            rb = GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody>();
                rb.useGravity = false;
            }

            rb.velocity = new Vector3(swordSpeed, 0, 0);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Enemy") || other.CompareTag("Obstacle"))
            {
                currentPenetrations++;

                if (currentPenetrations > penetrationCount)
                {
                    Destroy(gameObject);
                }
            }
        }
        */

        // 如果你不想使用物理系统，也可以用Transform直接移动
        /*
        public void Update()
        {
            // 仅沿x轴移动
            transform.Translate(swordSpeed * Time.deltaTime, 0, 0);
        }
        */
    }
}