using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class EnhancementManager : MonoBehaviour
    {
        [Title("可强化项目")]
        public static List<EnhancementItem> enhancementItem = new();
        public void Awake ()
        {
            enhancementItem.Add(new EnhancementItem_AttackSpeed());
            enhancementItem.Add(new EnhancementItem_Hurt());
            enhancementItem.Add(new EnhancementItem_PenetrationCount());
            enhancementItem.Add(new EnhancementItem_SwordSpeed());
        }
    }
}