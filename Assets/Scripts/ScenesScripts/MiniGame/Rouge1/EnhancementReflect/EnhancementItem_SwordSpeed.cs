using Common;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class EnhancementItem_SwordSpeed : EnhancementItem
    {
        public override void Creat ()
        {
            title = "飞剑速度";
            description = "增加飞剑速度";
            num = GameAPI.GetRandomInAB(1, 3);
        }
        public override void Use ()
        {
            GameObject.Find("Menherachan").GetComponent<SwordShootController>().swordSpeed += num;
        }
    }
}