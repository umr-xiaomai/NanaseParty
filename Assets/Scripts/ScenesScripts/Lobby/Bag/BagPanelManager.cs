using Common.SupperComponent;
using DG.Tweening;
using GameManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace ScenesScripts.Lobby.Bag
{
    public class BagPanelManager : MonoBehaviour
    {
        public List<SupperButton> bottomMenuButtons = new();
        public Transform itemContainer;

        /// <summary>
        ///     显示的类别
        /// </summary>
        public string selectedType;

        private GameObject bagItem;

        public RectTransform MainPopup;

        public GameObject labelNone;


        private void Start ()
        {
            selectedType = "food";
            bagItem = Resources.Load<GameObject>("GameObject/Scene/UIMain/Bag/BagItem");
            var _bagList = GameDataManager.GameData.UserBagInfo;

            for (int i = 0; i < itemContainer.transform.childCount; i++)
            {
                var transform = itemContainer.transform.GetChild(i);
                GameObject.Destroy(transform.gameObject);
            }
            Debug.Log($"User bag items count:{_bagList.Count}");
            labelNone.SetActive(_bagList.Count == 0);
            foreach (GameDataManager.UserBagModel userBagModel in _bagList.Where(e => e.Type == selectedType).ToList())
            {
                Debug.Log($"Instantiate：{userBagModel.ID}");
                var obj = Instantiate(bagItem, itemContainer).GetComponent<BagItemController>();
                var _obj_info = GameDataManager.GameItems.FirstOrDefault(e => e["id"].ToString() == userBagModel.ID);
                obj.num = userBagModel.Num;
                obj.title = userBagModel.Title;
                obj.path = _obj_info["url"].ToString();
                obj.gameObject.name = userBagModel.ID;
                obj.Init();
            }
        }

        public void Close ()
        {
            MainPopup.DOScale(Vector3.zero, 0.25f).OnComplete(() =>
            {
                Destroy(this.gameObject);
            });
        }
        public void Button_Click_Use ()
        {
            var _className = $"ItemHelper.ItemHelper_{BagItemController.selectID.Replace("#", "")}";
            Debug.Log($"Use:{_className} from use action");
            var _helper = Type.GetType(_className);
            var instance = Activator.CreateInstance(_helper);
            _helper.GetMethod("Call_Use", BindingFlags.Public | BindingFlags.Instance).Invoke(instance, new string[] { BagItemController.selectID });
            Start();
        }
    }
}