using Common;
using Common.Network;
using Common.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameManager
{

    public static class ServerManager
    {
        public static class Network
        {
            public static AsyncTcpClient TcpClient_Game;
        }
        public static class Config
        {
            public static IniConfig GameCommonConfig;
            public static JObject CharacterInfo;
            public static JObject Department;
        }
        public static GameDataManager GameData;
        public static class Audio
        {
            public static UIAudioControl AudioControl;
        }
        /// <summary>
        /// 初始化ServerManager
        /// </summary>
        public static void Init ()
        {
            var _path_GameCommonConfig = $"{GameAPI.GetWritePath()}/Config/GameCommonConfig.ini";

            //Config
            Config.GameCommonConfig = new(_path_GameCommonConfig);
            Config.CharacterInfo = new(JsonConvert.DeserializeObject<JObject>(Resources.Load<TextAsset>("Config/CharacterInfo").text));
            Debug.Log(Config.CharacterInfo["C1"]["Name"].ToString());
            Config.Department = new(JsonConvert.DeserializeObject<JObject>(Resources.Load<TextAsset>("Config/Department").text));


            //Network
            Network.TcpClient_Game = new();

            Debug.Log("初始化完毕！");

        }
        public static async Task LoadScene (string name)
        {
            new ShowLoading("正在加载");
            await SceneManager.LoadSceneAsync(name);

        }

        /// <summary>
        /// 异步的扩展方法
        /// </summary>
        public static TaskAwaiter GetAwaiter (this AsyncOperation asyncOp)
        {
            var tcs = new TaskCompletionSource<object>();
            asyncOp.completed += obj => { tcs.SetResult(null); };
            return ((Task)tcs.Task).GetAwaiter();
        }
    }

}