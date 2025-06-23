using Common;
using Common.Network;
using Common.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScenesScripts.GalPlot;
using ScenesScripts.Lobby.Pet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace GameManager
{
    public class GameDataManager : MonoBehaviour
    {
        public static JArray GameItems = new JArray();
        public static Model_UserInfo GameData = new();
        private static readonly object lockObject = new();

        /// <summary>
        ///     Json的游戏数据
        /// </summary>
        public static string JsonGameData;

        private static string Path;
        public static int ErrorTimes;
        private static ShowLoading Loading;

        private async void Awake ()
        {
            GameItems = JsonConvert.DeserializeObject<JArray>(Resources.Load<TextAsset>("Config/item").text);
            await StartLoad();
        }

        public async Task StartLoad ()
        {
            ServerManager.Config.GameCommonConfig.SetValue("Test", "Now", DateTime.Now.ToString());
            try
            {
                Path = $"{Application.persistentDataPath}/gameData.json";
                if (File.Exists(Path)) //如果本地已经有数据了
                {
                    var _data_json = File.ReadAllText(Path);
                    var _data_local = JsonConvert.DeserializeObject<Model_UserInfo>(_data_json);
                    if (ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "LoginType") == "account" &&
                        ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "IsLogin") == "True")
                    {
                        //本地有数据，并且已经登录

                        //先从服务器拿到数据，但先不同步   
                        var _server_json = JsonConvert.DeserializeObject<JObject>(await GetServerData());

                        if (_server_json["status"].ToString() == "success")
                        {
                            var _server_data =
                                JsonConvert.DeserializeObject<Model_UserInfo>(_server_json["value"].ToString());

                            //服务器上的数据比本地的要时间要晚，此时本地是最新的
                            //但是有一个特殊情况，本地数据可能为空的最新的
                            if (_server_data != null && _server_data.DataTime > _data_local.DataTime)
                                GameData = _server_data;

                            else
                                GameData = _data_local;
                        }
                        else
                        {
                            throw new Exception("服务器异常，API返回值非success。");
                        }
                    }
                    else
                    {
                        //未登录或者本地登录
                        //使用本地数据
                        GameData = _data_local;
                        // Debug.Log("时差:" + _data_local.GlobalTimeZoneOffset);
                    }
                }
                else
                {
                    await NoLocalData();
                }
            }
            catch (Exception ex)
            {
                PopupManager.PopMessage("错误", $"加载数据错误，请截屏发送至客服。将使用本地数据。行号：{ex.StackTrace} 错误信息:{ex.Message}");
            }
            finally
            {
                StartCoroutine(SynchronizationData()); //同步数据轮询
                Loading = new ShowLoading();
                Loading.KillLoading();
            }
        }

        public static async Task NoLocalData ()
        {
            var _json = await GetServerData();
            if (IsValidJson(_json))
            {
                var _data = JsonConvert.DeserializeObject<JObject>(_json);
                if (_data["status"].ToString() == "success")
                {
                    GameData = JsonConvert.DeserializeObject<Model_UserInfo>(_data["value"].ToString());
                    PopupManager.PopMessage("同步成功", "成功同步数据。");
                }
                else
                {
                    if (ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "LoginType") == "account" &&
                        ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "IsLogin") == "True")
                        //已经登录
                        throw new Exception("服务器异常");
                    GameData = new Model_UserInfo();
                }
            }
            else //说明没登录并且本地也没数据，可能换设备了，等待登录后重新执行本函数。
            {
                //需要处理没登录的情况
                //如果没登录，但是服务器有新的数据，直接用本地的并上传会导致服务器进度被覆盖
                //等待登录
                GameData = new Model_UserInfo();
            }
        }

        public static async Task<string> GetServerData ()
        {
            try
            {
                return await NetworkHelp.Post($"{GameConst.API_URL}/player/GetUserData",
                    new
                    {
                        token = ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "Token"),
                        key = "GameUserJsonData"
                    });
            }
            catch
            {
                return JsonConvert.SerializeObject(new { status = "failure" });
            }
        }

        /// <summary>
        ///     数组去重
        /// </summary>
        /// <returns></returns>
        public static void RemoveDuplicatePlots ()
        {
            var uniquePlotDataById = new Dictionary<string, GalManager.Model_PlotSatus>();

            foreach (var plot in GameData.PlotData)
                if (!uniquePlotDataById.ContainsKey(plot.id))
                {
                    uniquePlotDataById[plot.id] = plot;
                }
                else
                {
                    if (plot.isDone) uniquePlotDataById[plot.id] = plot;
                }

            GameData.PlotData = uniquePlotDataById.Values.ToList();
        }

        /// <summary>
        ///     将内存中的游戏数据保存到本地文件，不检查数据新旧
        /// </summary>
        /// <returns></returns>
        public static void SaveDataToFile ()
        {
            RemoveDuplicatePlots();
            GameData.DataTime = DateTime.UtcNow;
            JsonGameData = JsonConvert.SerializeObject(GameData);
            var _file = FileManager.CreatTextFile(Path);
            _file.Write(JsonGameData);
            _file.Dispose();
        }

        /// <summary>
        ///     单纯向服务器发送数据
        /// </summary>
        /// <returns></returns>
        private IEnumerator SynchronizationData ()
        {
            while (true)
            {
                yield return new WaitForSeconds(1.5f);
                //只有登录了才保存到文件数据，不管本地登录还是账号登录都算登录
                if (ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "IsLogin") != "True") continue;
                SaveDataToFile();
                Loading.KillLoading();
                var _token = ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "Token");
                if (!(ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "LoginType") == "account" &&
                      ServerManager.Config.GameCommonConfig.GetValue("UserInfo", "IsLogin") == "True")) continue;

                var _data = "";
                var form = new WWWForm();
                form.AddField("token", _token);
                form.AddField("key", "GameUserJsonData");
                form.AddField("value", Encrypt(JsonGameData, _token));
                using var www = UnityWebRequest.Post($"{GameConst.API_URL}/player/SynchronizeData", form);
                yield return www.SendWebRequest();
                try
                {
                    if (www.result == UnityWebRequest.Result.Success)
                    {
                        _data = www.downloadHandler.text;
                        if (JsonConvert.DeserializeObject<JObject>(_data)["status"].ToString() != "success")
                            throw new Exception("登录信息失效！");
                    }
                    else
                    {
                        throw new Exception("请求失败。");
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.Log(ex.Message, "error");
                    ErrorTimes++;
                    Loading.KillLoading();

                    if (ErrorTimes >= 5)
                    {
                        PopupManager.PopMessage("错误", "与服务器通讯失败！同步存档将失效。请登出账号重新登录。错误信息：" + ex.Message);
                        ErrorTimes = 0;
                        break;
                    }
                }

                Debug.Log("同步结果:" + _data);
            }
        }

        /// <summary>
        ///     文本_加密
        /// </summary>
        /// <param name="str">待加密的文本</param>
        /// <param name="pass">加密的密码</param>
        /// <returns></returns>
        public static string Encrypt (string str, string pass, Encoding encoding = null)
        {
            encoding ??= Encoding.UTF8;

            var bin = encoding.GetBytes(str);
            List<byte> list = new();
            for (var i = 0; i < bin.Length; i++)
            {
                var ch = (byte)(bin[i] ^ 3600);
                list.Add(ch);
            }

            var md5 = ComputeMD5Hash(pass).Substring(2, 9);

            var hex = ByteToHex(list.ToArray());


            return hex + md5.ToUpper();
        }

        public static string ByteToHex (byte[] bytes)
        {
            var returnStr = "";
            if (bytes != null)
                for (var i = 0; i < bytes.Length; i++)
                    returnStr += bytes[i].ToString("X2");

            return returnStr;
        }

        public static string ComputeMD5Hash (string input)
        {
            //将字符串以UTF-8格式转为byte数组

            var resultBytes = Encoding.UTF8.GetBytes(input);

            //创建一个MD5的对象

            MD5 md5 = new MD5CryptoServiceProvider();

            //调用MD5的ComputeHash方法将字节数组加密

            var outPut = md5.ComputeHash(resultBytes);

            var hashString = new StringBuilder();

            //最后把加密后的字节数组转为字符串
            for (var i = 0; i < outPut.Length; i++) hashString.Append(Convert.ToString(outPut[i], 16).PadLeft(2, '0'));
            return hashString.ToString();
        }

        public static bool IsValidJson (string str)
        {
            try
            {
                JsonConvert.DeserializeObject<JObject>(str);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        ///     添加一个背包物品
        /// </summary>
        /// <param name="item"></param>
        public static void AddBagItem (UserBagModel item)
        {
            var _old = GameData.UserBagInfo.FirstOrDefault(e => e.ID == item.ID);
            var _newItem = item;
            if (_old != null)
            {
                _newItem.Num = _old.Num + item.Num;
                GameData.UserBagInfo[GameData.UserBagInfo.IndexOf(_old)].Num = _newItem.Num;
                return;
            }

            GameData.UserBagInfo.Add(_newItem);
        }

        public static bool UseBagItem (string id)
        {
            try
            {
                var _obj = GameData.UserBagInfo.FirstOrDefault(e => e.ID == id);
                if (_obj.Num < 0)
                {
                    throw new Exception();
                }
                if ((_obj.Num - 1) <= 0)
                {
                    GameDataManager.GameData.UserBagInfo.Remove(_obj);
                    return true;
                }
                else
                {
                    var index = GameDataManager.GameData.UserBagInfo.IndexOf(_obj);
                    _obj.Num -= 1;
                    Debug.Log(_obj.Num);
                    GameData.UserBagInfo[index] = _obj;

                }
                return true;
            }
            catch { return false; }


        }

        public class UserBagModel
        {
            public string ID { get; set; } = "";
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public int Num { get; set; }
            public string Type { get; set; } = "";
        }

        public class Model_UserInfo
        {
            /// <summary>
            ///     数据日期
            /// </summary>
            public DateTime DataTime { get; set; }

            /// <summary>
            ///     名称
            /// </summary>
            public string Name { get; set; } = string.Empty;

            /// <summary>
            ///     好感等级
            /// </summary>
            public float LoveLevel { get; set; } = 0f;

            /// <summary>
            ///     金币数量
            /// </summary>
            public long Money { get; set; } = 0;

            /// <summary>
            ///     剧情信息
            /// </summary>
            public List<GalManager.Model_PlotSatus> PlotData { get; set; } = new();

            /// <summary>
            ///     宠物系统信息
            /// </summary>
            public List<UserPetInfo> UserPetInfo { get; set; } = new();

            /// <summary>
            ///     用户背包信息
            /// </summary>
            public List<UserBagModel> UserBagInfo { get; set; } = new();

            /// <summary>
            /// 时差
            /// </summary>
            public int GlobalTimeZoneOffset { get; set; } = 0;
        }
    }
}