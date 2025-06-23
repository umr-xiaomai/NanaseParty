using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScenesScripts.Lobby.Bag
{
    public class BagItemController : MonoBehaviour
    {
        /// <summary>
        /// 就是ID
        /// </summary>
        public static string selectID;

        /// <summary>
        ///     图标地址
        /// </summary>
        public string path;

        /// <summary>
        ///     数量
        /// </summary>
        public int num;

        /// <summary>
        ///     显示标题
        /// </summary>
        public string title;

        public Text text;

        public Image image;

        public TextMeshProUGUI text_num;

        public GameObject image_focus;

        private void Update ()
        {
            if (gameObject.name != selectID)
                image_focus.SetActive(false);
            else
                image_focus.SetActive(true);
        }

        public void Init ()
        {
            text.text = title;
            image.sprite = Resources.Load<Sprite>(path);
            text_num.text = num.ToString();
        }
        public void Button_Click_Select ()
        {
            selectID = this.gameObject.name;

        }
    }
}