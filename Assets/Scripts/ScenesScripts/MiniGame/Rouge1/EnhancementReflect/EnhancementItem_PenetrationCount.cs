using Common;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class EnhancementItem_PenetrationCount : EnhancementItem
    {
        public override void Creat ()
        {
            title = "攻击穿透";
            description = "增加攻击穿透";
            num = GameAPI.GetRandomInAB(1, 3);
        }
        public override void Use ()
        {
            GameObject.Find("Menherachan").GetComponent<SwordShootController>().penetrationCount += num;
        }
    }
}