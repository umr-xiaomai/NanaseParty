

using Common;
using GameManager;
using UnityEngine;

namespace ItemHelper
{
    public class ItemHelper_01
    {
        public void Call_Use (string id)
        {
            Debug.Log($"Use:{nameof(ItemHelper_01)} from call back.");
            if (GameDataManager.UseBagItem(id))
            {
                GameDataManager.GameData.LoveLevel += 10;
            }
            else
            {
                PopupManager.PopMessage("错误", "使用错误，未拥有该物品。");
            }


        }
    }

}
