using System.Collections.Generic;
using TetraCreations.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class PlayerController : MonoBehaviour
    {
        [Header("速度参数")]
        public float baseSpeed = 5f;          // 初始速度
        public float maxSpeedMultiplier = 1.5f; // 最大速度倍数（1.5倍）
        public float accelerationTime = 30f;  // 加速到最大速度所需时间（秒）

        [Header("滑动控制参数")]
        public float swipeSensitivity = 2f;   // 滑动灵敏度
        public float maxHorizontalSpeed = 8f; // 最大横向移动速度

        private float currentSpeed;           // 当前速度
        private float currentHorizontalSpeed; // 当前横向速度
        private float timer;                  // 计时器
        public Rigidbody rb;
        private Vector2 touchStartPos;        // 触摸起始位置
        private bool isTouching = false;      // 是否正在触摸

        public Transform bloodCanvas;

        [Title("血量")]
        public System.Numerics.BigInteger blood = 50;
        public TextMeshProUGUI bloodText;
        private void Start ()
        {
            currentSpeed = baseSpeed;
            timer = 0f;
        }

        private void Update ()
        {
            // 计时器更新（基于真实时间）
            timer += Time.deltaTime;

            // 计算速度插值比例（0到1之间）
            float lerpRatio = Mathf.Clamp01(timer / accelerationTime);

            // 线性加速（不超过1.5倍初始速度）
            currentSpeed = Mathf.Lerp(baseSpeed, baseSpeed * maxSpeedMultiplier, lerpRatio);

            // 处理滑动输入
            HandleSwipeInput();

            this.transform.rotation = Quaternion.Euler(0, 90, 0);

            bloodText.text = Rouge1Utils.FormatBigInteger(blood);
            //bloodCanvas.LookAt(Camera.main.transform);
        }

        private void FixedUpdate ()
        {
            // 合并前进和横向移动
            Vector3 movement = Vector3.right * currentSpeed * Time.fixedDeltaTime +
                           Vector3.forward * currentHorizontalSpeed * Time.fixedDeltaTime;

            rb.MovePosition(rb.position + movement);
        }

        private void HandleSwipeInput ()
        {
            // 检查是否点击在UI上
            if (EventSystem.current.IsPointerOverGameObject())
            {
                // 获取当前触摸/点击的UI元素
                PointerEventData pointerData = new PointerEventData(EventSystem.current);
                pointerData.position = Input.mousePosition;
                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, results);

                // 检查是否有tag为Player的UI元素被点击
                bool isPlayerUI = false;
                foreach (RaycastResult result in results)
                {
                    if (result.gameObject.tag == "Player")
                    {
                        isPlayerUI = true;
                        break;
                    }
                }

                // 如果不是Player UI，则忽略点击
                if (!isPlayerUI)
                {
                    return;
                }
            }
            // 处理触摸输入
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        touchStartPos = touch.position;
                        isTouching = true;
                        break;

                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        if (isTouching)
                        {
                            Vector2 touchDelta = touch.position - touchStartPos;
                            // Z轴增加为左移（对应屏幕左滑）
                            currentHorizontalSpeed = -touchDelta.x * swipeSensitivity * 0.01f;
                            // 限制最大横向速度
                            currentHorizontalSpeed = Mathf.Clamp(currentHorizontalSpeed, -maxHorizontalSpeed, maxHorizontalSpeed);
                        }
                        break;

                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        isTouching = false;
                        // 手指离开时逐渐减速
                        currentHorizontalSpeed = 0f;
                        break;
                }
            }
            // 处理鼠标输入（编辑器测试用）
            else if (Application.isEditor)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    touchStartPos = Input.mousePosition;
                    isTouching = true;
                }
                else if (Input.GetMouseButton(0) && isTouching)
                {
                    Vector2 touchDelta = (Vector2)Input.mousePosition - touchStartPos;
                    currentHorizontalSpeed = -touchDelta.x * swipeSensitivity * 0.01f;
                    currentHorizontalSpeed = Mathf.Clamp(currentHorizontalSpeed, -maxHorizontalSpeed, maxHorizontalSpeed);
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    isTouching = false;
                    currentHorizontalSpeed = 0f;
                }
            }
        }

        // 可选：调试显示当前速度
        private void OnGUI ()
        {
            GUI.Label(new Rect(10, 10, 200, 20), $"当前速度: {currentSpeed:F1}");
            GUI.Label(new Rect(10, 30, 200, 20), $"横向速度: {currentHorizontalSpeed:F1}");
            GUI.Label(new Rect(10, 50, 200, 20), $"灵敏度: {swipeSensitivity:F1}");
        }

        private void OnTriggerEnter (Collider other)
        {
            var _tag = other.gameObject.tag;
            Debug.Log("触发碰撞: " + other.gameObject.name);
            switch (_tag)
            {
                case "BaoXiang":
                {
                    CollisionType();
                    break;
                }
                default:
                    break;
            }
        }
        private void CollisionType ()
        {

        }

    }
}
