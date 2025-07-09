using Common;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class EnhancementItem_AttackSpeed : EnhancementItem
    {
        public override void Creat ()
        {
            title = "攻击频率";
            description = "增加攻击频率";
            num = GameAPI.GetRandomInAB(1, 3);
        }
        public override void Use ()
        {
            GameObject.Find("Menherachan").GetComponent<SwordShootController>().spawnInterval += num;
        }
    }
}