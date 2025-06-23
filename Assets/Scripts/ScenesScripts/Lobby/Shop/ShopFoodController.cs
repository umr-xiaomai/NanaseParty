using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TetraCreations.Attributes;
using UnityEngine;

namespace ScenesScripts.Lobby.Shop
{
    public class ShopFoodController : MonoBehaviour
    {
        [Title("显示商品 对象")] public List<GameObject> list_food = new();

        private void Start()
        {
            var _itemobj = Resources.Load<GameObject>("GameObject/Scene/UIMain/Shop/Item_Shop");
            var _json_text = Resources.Load<TextAsset>("Config/shop").text;
            Debug.Log(_json_text);
            var _json = JsonConvert.DeserializeObject<JArray>(_json_text);
            foreach (var item in _json)
            {
                if (item["type"].ToString() != "food") continue;
                var _obj = Instantiate(_itemobj, gameObject.transform);
                var _c = _obj.GetComponent<ShopItemController>();
                _c.id = item["id"].ToString();
                _c.type = item["type"].ToString();
                _c.title = item["title"].ToString();
                _c.description = item["describe"].ToString();
                _c.url = item["url"].ToString();
                _c.price = Convert.ToInt32(item["price"].ToString());
                _c.coin = item["coin"].ToString();
                _c.Init();
                list_food.Add(_obj);
            }
        }
    }
}