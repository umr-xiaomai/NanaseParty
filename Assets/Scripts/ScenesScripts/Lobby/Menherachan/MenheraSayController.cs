using TMPro;
using UnityEngine;
namespace ScenesScripts.Lobby.Menherachan
{
    public class MenheraSayController : MonoBehaviour
    {
        public TextMeshProUGUI textCharacterSay;
        private void FixedUpdate ()
        {
            this.gameObject.transform.LookAt(Camera.main.gameObject.transform);
        }
        public void ShowText (string text)
        {
            textCharacterSay.text = text;
            Invoke(nameof(Hide), 3f);
            this.gameObject?.SetActive(true);
        }
        public void Hide ()
        {
            this.gameObject?.SetActive(false);
        }
    }
}