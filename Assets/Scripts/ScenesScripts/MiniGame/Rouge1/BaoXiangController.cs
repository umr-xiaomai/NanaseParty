using TMPro;
using UnityEngine;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class BaoXiangController : MonoBehaviour
    {
        public Canvas textCanvas;
        public Animator animator;
        public TextMeshProUGUI text;


        public void Start ()
        {
            textCanvas.worldCamera = Camera.main;
        }

        public void SetAttribute (string title, int num)
        {
            text.text = $"{title}+{num}";
        }
        private void OnTriggerEnter (Collider other)
        {
            Destroy(this.gameObject);
        }
    }
}