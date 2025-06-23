using Common;
using Common.SupperComponent;
using TetraCreations.Attributes;
using Unity.VisualScripting;
using UnityEngine;
namespace ScenesScripts.Lobby.Pet
{
    public class PetClickController : MonoBehaviour
    {
        [Title("按钮触发")]
        public SupperButton touchButton;

        [Title("时间管理器")]
        public LobbyLightManager lobbyLightManager;

        private void Start ()
        {
            touchButton = this.AddComponent<SupperButton>();
            touchButton.onClick.AddListener(Button_Click_Touch);
            lobbyLightManager = GameObject.Find("EventSystem").GetComponent<LobbyLightManager>();
        }
        public void Button_Click_Touch ()
        {
            Debug.Log($"touch pet:{this.gameObject.name}");
            if (lobbyLightManager.IsNightTime())
            {
                PopupManager.PopDynamicIsland("提示", "宠物已经睡着了哦");
                return;
            }
        }
    }

}
