using GameManager;
using UnityEngine;
using UnityEngine.UI;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class OverPanelController : MonoBehaviour
    {

        public Text grace;
        public void Start ()
        {
            grace.text = GameObject.Find("EventSystem").GetComponent<Rouge1GameManager>().text_grace.text;
        }
        public void ResetGame ()
        {
            var _load = new LoadingSceneManager<string>("Rouge1");
        }
    }
}