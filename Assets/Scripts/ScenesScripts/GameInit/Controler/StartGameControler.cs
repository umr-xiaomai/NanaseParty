using Common;
using GameManager;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ScenesScripts
{
    public class StartGameControler : MonoBehaviour
    {
        public Text GameVer;
        /// <summary>
        /// 游玩须知
        /// </summary>
        public static bool IsCanTouch = false;

        private void Start ()
        {
            GameVer.text = $"Ver ： {Application.version}";
            if (ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "IsReadInstructions") != "True")
            {
                Instantiate(Resources.Load<GameObject>("GameObject/Popup/Canvas_Popup_PlayInstructions"));
            }
            PopupManager.PopMessage("信息", "本包体为测试包体，不可用作发行。");
        }
        public void StartGame ()
        {
            if (GameInit.IsSp)//是不是特殊版本，不需要登录，强制本地游戏
            {
                ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "IsLogin", "True");
                ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "Type", "Local".ToString());
                ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "LoginType", "local");
                new LoadingSceneManager<string>("Game-Lobby");

                //仍需要return，否则会造成重复加载场景的问题。
                return;
            }
            if (!ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "IsLogin").Equals("True"))
            {
                Instantiate(Resources.Load<GameObject>("GameObject/Popup/Popup_SignIn"), GameObject.Find("Canvas").GetComponent<Transform>());
                return;
            }
            var _ = new LoadingSceneManager<string>("Game-Lobby");
        }

        private bool IsPointerOverUIObject ()
        {
            if (EventSystem.current == null)
                return false;
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            foreach (var item in results)
            {
                Debug.Log(item.gameObject.name);
                if (item.gameObject.GetComponent<Canvas>() != null)
                    return true;
            }
            return false;
        }
    }
}