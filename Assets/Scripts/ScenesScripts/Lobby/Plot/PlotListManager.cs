using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace ScenesScripts.Lobby
{
    public class PlotListManager : MonoBehaviour
    {
        public class _PlotInfo
        {
            public string title { get; set; }
            public string description { get; set; }
            public string id { get; set; }
            public string img { get; set; }
            /// <summary>
            /// 奖励
            /// </summary>
            public JToken Reward { get; set; }
            /// <summary>
            /// 解锁条件
            /// </summary>
            public JToken EnableCondition { get; set; }
        };

        public static List<_PlotInfo> PlotInfo = new();
        private GameObject PlotItem;

        private void Start ()
        {
            PlotItem = Resources.Load<GameObject>("GameObject/Scene/UIMain/Plot/StageList");

            // 加载并解析JSON
            string jsonText = Resources.Load<TextAsset>("Config/plots").text;
            JObject root = JObject.Parse(jsonText);
            JArray plots = (JArray)root["root"]["plot"];

            foreach (var plot in plots)
            {
                var _plotitem = new _PlotInfo
                {
                    title = (string)plot["title"],
                    description = (string)plot["description"],
                    img = $"Texture2D/Menhera/Plot/mask/{(string)plot["img"]}",
                    id = (string)plot["id"],
                    Reward = plot["reward"],
                    EnableCondition = plot["condition"]
                };

                PlotInfo.Add(_plotitem);

                var _obj = Instantiate(PlotItem, this.gameObject.transform).GetComponent<PlotItemController>();
                _obj.PlotText.text = _plotitem.title;
                _obj.ID = _plotitem.id;
                _obj.PlotImg.sprite = Resources.Load<Sprite>(_plotitem.img);
                _obj.Description = _plotitem.description;
                _obj.Reward = _plotitem.Reward;
                _obj.EnableCondition = _plotitem.EnableCondition;
            }

            Debug.Log($"剧情数：{PlotInfo.Count}");
        }
    }
}