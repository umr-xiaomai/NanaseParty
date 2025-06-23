using TetraCreations.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace ScenesScripts.Lobby.Shop
{
    public class ShopItemController : MonoBehaviour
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
        ///     图片地址
        /// </summary>
        [Title("图片地址")] public string url;

        /// <summary>
        ///     类型
        /// </summary>
        public string type;

        public Text text_c;
        public Text text_d;
        public Text text_p;
        public Image image;
        public Image coinImage;


        public void Init ()
        {
            text_c.text = title;
            image.sprite = Resources.Load<Sprite>(url);
            if (coin == "coin")
                coinImage.sprite = Resources.Load<Sprite>("Texture2D/Shop/Icon_ColorIcon_Coin_l");
            text_p.text = price.ToString();
        }

        public void Button_Click_Buy ()
        {
            var _obj = Instantiate(Resources.Load<GameObject>("GameObject/Scene/UIMain/Shop/Popup_BuyDislog"))
                .GetComponent<ShopBuyController>();
            _obj.title = title;
            _obj.description = description;
            _obj.price = price;
            _obj.coin = coin == "coin" ? "金币" : coin;
            _obj.id = id;
            _obj.type = type;
            _obj.Init();
        }
    }
}