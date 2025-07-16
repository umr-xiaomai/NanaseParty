using Common;
using GameManager;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using TetraCreations.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace ScenesScripts.Lobby
{
    public class LobbyManager : MonoBehaviour
    {
        [Title("时间管理器")]
        public LobbyLightManager lobbyLightManager;
        [Title("好感度进度标签")]
        public Text Text_LoveProgress;

        [Title("用户名")]
        public Text Text_UserName;

        [Title("好感度滑条")]
        public Slider Slider_Love;

        [Title("金钱标签")]
        public TextMeshProUGUI Text_Money;

        [Title("管理器_场景摄像机")]
        public LobbyCameraManager C_LobbyCamerManager;

        private void FixedUpdate ()
        {
            Text_Money.text = GameDataManager.GameData.Money.ToString();
            Slider_Love.value = GameDataManager.GameData.LoveLevel % 100 / 100;
            Text_LoveProgress.text = $"{GameDataManager.GameData.LoveLevel % 100}/100";

            var _level = Math.Clamp(Math.Floor((GameDataManager.GameData.LoveLevel / 100)), 1, 1000);
            Text_UserName.text = $"{GameDataManager.GameData.Name}  Lv<color=#FFA500>{_level}</color>";
        }
        private async void Start ()
        {
            Instantiate(Resources.Load<GameObject>("GameObject/UI/StartCanvas"));
            var _path = $"{Application.persistentDataPath}/gameData.json";
            if (!File.Exists(_path))
            {
                Instantiate(Resources.Load<GameObject>("GameObject/Scene/UIMain/NameSetCanvas")); return;
            }

            if (JsonConvert.DeserializeObject<JObject>(await File.ReadAllTextAsync(_path))["Name"].ToString() == string.Empty)
            {
                Instantiate(Resources.Load<GameObject>("GameObject/Scene/UIMain/NameSetCanvas"));
            }


            if (ServerManager.Config.GameCommonConfig.GetValue("Config", "HasShowedHelp") != "true")
            {
                Instantiate(Resources.Load<GameObject>("GameObject/UI/HelpCanvas"));
                ServerManager.Config.GameCommonConfig.SetValue("Config", "HasShowedHelp", "true");
            }

        }
        public void Button_Click_AIChat ()
        {
            if (lobbyLightManager.IsNightTime())
            {
                PopupManager.PopMessage("提醒", "胡桃已经睡着了哦，\n等白天的时候再来吧！");
                return;
            }
            Instantiate(Resources.Load<GameObject>("GameObject/Scene/UIMain/AI/AIChatCanvas"));
            if (LobbyCameraManager.CameraIndex != 0)
                GameObject.Find("Main Camera").GetComponent<LobbyCameraManager>().ToScene("AIChat");

        }
        public void Button_Click_Pet ()
        {
            if (GameDataManager.GameData.UserPetInfo.Count == 0)//没有宠物，需要领养
            {
                PopupManager.PopMessage("提示", "你暂时没有宠物，让我们去领养一个吧！");
                Instantiate(Resources.Load<GameObject>("GameObject/Scene/UIMain/Pet/PetSelect"));

                return;
            }
            if (LobbyCameraManager.CameraIndex == 1) return;
            GameObject.Find("Main Camera").GetComponent<LobbyCameraManager>().ToScene("Pet");

        }
        public void Button_Click_None ()
        {
            PopupManager.PopMessage("信息", "该功能当前版本暂未开放，请等待后续更新！");
        }
    }

}
