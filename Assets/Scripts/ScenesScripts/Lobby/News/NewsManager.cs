using Common.Network;
using Common.UI;
using DG.Tweening;
using Newtonsoft.Json;
using System;
using System.Linq;
using UnityEngine;
namespace ScenesScripts.Lobby.News
{
    public class NewsManager : MonoBehaviour
    {


        public RectTransform mainPopup;
        public Transform contentPopup;
        private GameObject newsItem;
        public static Color colorUpdate;
        public static Color colorEvent;
        public static Color colorAnnouncement;

        private async void Start ()
        {
            // 在构造函数中初始化颜色
            ColorUtility.TryParseHtmlString("#D381FF", out colorUpdate);
            ColorUtility.TryParseHtmlString("#FF636F", out colorEvent);
            ColorUtility.TryParseHtmlString("#FEC15B", out colorAnnouncement);
            var _loading = new ShowLoading();
            try
            {

                newsItem = Resources.Load<GameObject>("GameObject/Scene/UIMain/News/News_List_Item");
                var _json = JsonConvert.DeserializeObject<NewsHttpModel>(await NetworkHelp.GetAsync($"{GameConst.API_URL}/news/get"));
                if (_json.status != "success") throw new System.Exception("网络错误");

                var _needPinned = _json.msg.Where(e => e.IsPinned);
                foreach (var item in _needPinned)
                {
                    var _obj = Instantiate(newsItem, contentPopup).GetComponent<NewsItemController>();
                    _obj.Creat(item.Title, item.Content, item.Category, item.IsPinned);
                }
                _json.msg.RemoveAll(e => e.IsPinned);
                foreach (var item in _json.msg)
                {
                    var _obj = Instantiate(newsItem, contentPopup).GetComponent<NewsItemController>();
                    _obj.Creat(item.Title, item.Content, item.Category, item.IsPinned);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
            finally
            {
                _loading.KillLoading();
            }



        }
        public void Close ()
        {
            mainPopup.DOScale(Vector3.zero, 0.25f).OnComplete(() =>
            {
                Destroy(this.gameObject);
            });
        }

    }

}

