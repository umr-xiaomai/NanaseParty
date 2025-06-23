using Common;
using DG.Tweening;
using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;
namespace ScenesScripts.Lobby.Menherachan
{
    public class MenherachanManager : MonoBehaviour
    {
        [Title("时间管理器")]
        public LobbyLightManager lobbyLightManager;

        [Title("胡桃的animator")]
        public Animator menhera_Animator;

        [Title("头")]
        public Transform menhera_Head;

        [Title("胡桃对话框")]
        public MenheraSayController menheraSayController;
        private List<string> menhera_animates = new();

        public static string menhera_Trigger;
        private void Start ()
        {
            menhera_animates.Add("triggerAction_1");
        }
        private void FixedUpdate ()
        {
            if (lobbyLightManager.IsNightTime())
            {
                menhera_Animator.SetBool("needSleep", true);
            }
            else
            {

                if (LobbyCameraManager.CameraIndex == 0 && !LobbyCameraManager.animatingTweener.IsPlaying())
                    menhera_Head.LookAt(Camera.main.transform);
                menhera_Animator.SetBool("needSleep", false);
            }
        }
        public void Button_Click_Trigger ()
        {
            //点击角色，触发动作
            Debug.Log("Click on the character to trigger an action");
            menhera_Trigger = menhera_animates[GameAPI.GetRandomInAB(0, menhera_animates.Count - 1)]; ;
            menhera_Animator.SetBool(menhera_Trigger, true);
            if (lobbyLightManager.IsNightTime())
            {
                menheraSayController.ShowText("Zzz...");
            }
            else { menheraSayController.ShowText("?..."); }

        }

    }
}
