using Common;
using GameManager;
using TetraCreations.Attributes;
using UnityEngine;
namespace OBJScripts.SettingManager
{
    public class Setting_Usetting : MonoBehaviour
    {
        [Button(nameof(Button_Click_LogOut), "登出账号")]
        public void Button_Click_LogOut ()
        {
            ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "IsLogin", "False");
            ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "UID", "");
            ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "Token", "");
            ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "Type", "Local");
            ServerManager.Config.GameCommonConfig.SetValue("UserInfo", "LoginType", "Local");
            var _ = new LoadingSceneManager<string>("Game-Init");
        }
        public void Button_Click_LogExportToLocal ()
        {

            PopupManager.PopMessage("消息", $"日志已经保存在：{AppLogger.GetLoadFileName()}，文件路径已经复制到剪贴板。");
            GUIUtility.systemCopyBuffer = AppLogger.GetLoadFileName();
        }
        public void Button_Click_LogExportUpload ()
        {
            PopupManager.PopMessage("消息", $"日志已经保存在：{AppLogger.GetLoadFileName()}，文件路径已经复制到剪贴板，但上传失败。");
            GUIUtility.systemCopyBuffer = AppLogger.GetLoadFileName();
        }
    }

}
