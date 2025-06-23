using GameManager;
using UnityEngine;

namespace OBJScripts
{
    public class ServerManagerInit : MonoBehaviour
    {
        private static bool isLoad = false;
        public void Awake ()
        {
            if (isLoad)
            {
                Destroy(this.gameObject);
                return;
            }
            Application.targetFrameRate = 60;
            ServerManager.Init();
            this.gameObject.AddComponent<GameDataManager>();
            isLoad = true;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}