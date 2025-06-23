using Common;
using GameManager;
using OBJScripts;
using TetraCreations.Attributes;
using TMPro;
using UnityEngine;

namespace ScenesScripts.Lobby.Shop
{
    public class ShopManager : AsideMenuManager
    {
        [Title("创建页面的内容空间")]
        public Transform Content;
        private GameObject PageItem;
        [Title("金币数标签")]
        /// <summary>
        /// 显示当前金币数
        /// </summary>
        public TextMeshProUGUI CoinText;
        private void Start ()
        {
            Button_Click_Switch("Button_Food");
            MenuComponentController.id = "Button_Food";

        }

        private void FixedUpdate ()
        {
            CoinText.text = GameDataManager.GameData.Money.ToString();
        }

        public override void Button_Click_Switch (string pageName)
        {
            for (int i = 0; i < Content.childCount; i++)
            {
                var transform = Content.GetChild(i);
                Destroy(transform.gameObject);
            }
            switch (pageName)
            {
                case "Button_Food":
                {
                    PageItem = Instantiate(Resources.Load<GameObject>("GameObject/Scene/UIMain/Shop/Conent-Food"), Content);
                    break;
                }

                default:
                {
                    PopupManager.PopMessage("警告", "意外错误");
                    AppLogger
                    .Log($"错误的页面切换:{pageName}");
                    break;
                }
            }
            // Content.GetComponent<RectTransform>().sizeDelta = new Vector2(Content.GetComponent<RectTransform>().sizeDelta.x, PageItem.GetComponent<RectTransform>().sizeDelta.y);

        }
    }

}
