using GameManager;
using Newtonsoft.Json;
using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;
namespace ScenesScripts.Lobby.Pet
{
    public class PetManager : MonoBehaviour
    {
        public List<GameObject> petInfos = new();
        private const string animateString = "animation";
        private bool isPlaying;
        [Title("时间管理器")]
        public LobbyLightManager lobbyLightManager;
        public void UpdatePetStatus ()
        {
            Debug.Log($"Pet info：{JsonConvert.SerializeObject(GameDataManager.GameData.UserPetInfo)}");
            //领养了宠物，但是没有加载出来，需要初始化
            if (petInfos.Count == 0 && GameDataManager.GameData.UserPetInfo.Count != 0)
            {
                foreach (var item in GameDataManager.GameData.UserPetInfo)
                {
                    //Assets/Resources/GameObject/Scene/UIMain/Pet/Dog Variant.prefab
                    var _pet = Instantiate(Resources.Load<GameObject>($"GameObject/Scene/UIMain/Pet/{item.PetSelect}"), GameObject.Find("Pet").GetComponent<Transform>());
                    _pet.transform.localPosition = new Vector3(0.559000015f, 2.47399998f, -4.75199986f);
                    _pet.transform.localRotation = Quaternion.Euler(new Vector3(0f, 215.570007f, 0f));
                    _pet.transform.localScale = new Vector3(2, 2, 2);
                    _pet.name = item.PetName;
                    _pet.AddComponent<PetClickController>();
                    petInfos.Add(_pet);
                    Debug.Log($"Load Pet：{item.PetName}");
                }
            }
        }
        public void Start ()
        {
            UpdatePetStatus();
        }
        /// <summary>
        /// 每一次进入宠物页面
        /// </summary>
        public void GetInPetPage ()
        {
            if (lobbyLightManager.IsNightTime())
            {
                SetSleep();
                return;
            }
            foreach (var item in petInfos)
            {

                item.GetComponent<Animator>().Play("Damage");
            }
        }
        private void FixedUpdate ()
        {
            if (lobbyLightManager.IsNightTime())
            {
                SetSleep();
                return;
            }
        }

        private void SetSleep ()
        {
            foreach (var item in petInfos)
            {

                item.GetComponent<Animator>().SetInteger(animateString, 5);
            }
        }

    }
}
