using Common;
using TMPro;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{

    public class BaoXiangController : MonoBehaviour
    {
        public Canvas textCanvas;
        public Animator animator;
        public TextMeshProUGUI text;
        private EnhancementItem itemController;

        public void Start ()
        {
            itemController = EnhancementManager.enhancementItem[GameAPI.GetRandomInAB(0, EnhancementManager.enhancementItem.Count - 1)];
            itemController.Creat();
            SetAttribute(itemController.title, itemController.num);
            textCanvas.worldCamera = Camera.main;
        }

        public void SetAttribute (string title, int num)
        {
            text.text = $"{title}+{num}";
        }
        private void OnTriggerEnter (Collider other)
        {
            itemController.Use();
            Destroy(this.gameObject);
        }
    }
}