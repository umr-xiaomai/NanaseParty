using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScenesScripts.Lobby.News
{
    public class NewsItemController : MonoBehaviour
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI content;
        public Text category;
        public Image label;



        public void Creat (string _title, string _content, string _category, bool isPinned)
        {
            title.text = _title;
            content.text = _content;
            category.text = GetCategoryText(_category);

            // 根据分类设置标签颜色
            SetLabelColor(_category);
        }

        private void SetLabelColor (string categoryType)
        {
            if (label == null) return;

            switch (categoryType)
            {
                case "update":
                    label.color = NewsManager.colorUpdate;
                    break;
                case "event":
                    label.color = NewsManager.colorEvent;
                    break;
                case "announcement":
                    label.color = NewsManager.colorAnnouncement;
                    break;
                default:
                    label.color = Color.white; // 默认颜色
                    break;
            }
        }

        private string GetCategoryText (string text)
        {
            switch (text)
            {
                case "update":
                    return "更新";
                case "event":
                    return "活动";
                case "announcement":
                    return "公告";
                default:
                    return string.Empty;
            }
        }
        public void Button_Click_Open ()
        {


        }


    }
}