using Common;
using DG.Tweening;
using GameManager;
using System;
using TetraCreations.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScenesScripts.Lobby.Shop
{
    public class ShopBuyController : MonoBehaviour
    {
        /// <summary>
        ///     商品ID
        /// </summary>
        [Title("商品ID")] public string id;

        /// <summary>
        ///     标题
        /// </summary>
        [Title("标题")] public string title;

        /// <summary>
        ///     描述
        /// </summary>
        [Title("描述")] public string description;

        /// <summary>
        ///     价格
        /// </summary>
        [Title("价格")] public int price;

        /// <summary>
        ///     货币类型
        /// </summary>
        [Title("货币类型")] public string coin;

        /// <summary>
        ///     类型
        /// </summary>
        public string type;


        public Text text_c;
        public Text text_d;
        public RectTransform MainPopup;
        public TMP_InputField numText;

        private void FixedUpdate ()
        {
            text_d.text = $"商品说明：{description}\n价格：{price * Convert.ToInt32(numText.text)} {coin}";
        }

        public void Init ()
        {
            text_c.text = $"购买 <color=#FFA500>{title}</color>";
        }

        public void Cancel ()
        {
            MainPopup.DOScale(Vector3.zero, 0.25f).OnComplete(() => { Destroy(gameObject); });
        }

        public void Button_Click_Buy ()
        {
            if (coin == "金币")
            {
                var _myCoin = GameDataManager.GameData.Money;
                var _fina_price = price * Convert.ToInt32(numText.text);
                if (_myCoin < _fina_price) //自己的钱不够价格，钱不够
                {
                    PopupManager.PopMessage("购买失败", $"您的金币不足，差{price - _myCoin}个金币哦。");
                    return;
                }

                GameDataManager.GameData.Money -= _fina_price; //扣除花费的钱
                GameDataManager.AddBagItem(new GameDataManager.UserBagModel
                {
                    ID = id,
                    Title = title,
                    Description = description,
                    Num = Convert.ToInt32(numText.text),
                    Type = type,

                });
                PopupManager.PopMessage("购买成功", $"购买{numText.text}个{title}");
            }
        }
    }
}