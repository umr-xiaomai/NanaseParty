using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScenesScripts.GalPlot;
using TetraCreations.Attributes;
using UnityEngine;
using UnityEngine.UI;
namespace ScenesScripts.Lobby
{
    public class PlotItemController : MonoBehaviour
    {
        /// <summary>
        /// by：张子健 2024年7月30日 16:29:41
        /// </summary>
        [Title("当前剧情item绑定的剧情ID，不建议手动输入")]
        public string ID;
        public Image PlotImg;
        public Text PlotText;
        public string Description;
        private static GameObject PlotInfo;
        /// <summary>
        /// 该剧情是否解锁
        /// </summary>
        public bool IsEnable = true;
        /// <summary>
        /// 奖励
        /// </summary>
        public JToken Reward;
        /// <summary>
        /// 解锁条件
        /// </summary>
        public JToken EnableCondition;
        /// <summary>

        private void Start ()
        {


            if (PlotInfo == null)
                PlotInfo = Resources.Load<GameObject>("GameObject/Scene/UIMain/Plot/PlotInfoCanvas");

        }
        private void Update ()
        {

        }
        public void Button_Click_Select ()
        {
            var _data = Instantiate(PlotInfo).GetComponent<PlotIStartterManager>();
            _data.Title.text = PlotText.text;
            _data.Description.text = Description;
            _data.PlotImg.sprite = PlotImg.sprite;
            PlotIStartterManager.ID = ID;
            GalManager.PlotData.XE_Reward = Reward;
            Debug.Log(JsonConvert.SerializeObject(Reward));


        }
    }
}
