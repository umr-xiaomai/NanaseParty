using Common;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class EnhancementItem_Hurt : EnhancementItem
    {
        public override void Creat ()
        {
            title = "伤害";
            description = "增加攻击伤害";
            num = GameAPI.GetRandomInAB(1, 3);
        }
        public override void Use ()
        {
            GameObject.Find("Menherachan").GetComponent<SwordShootController>().strength += num;
        }
    }
}