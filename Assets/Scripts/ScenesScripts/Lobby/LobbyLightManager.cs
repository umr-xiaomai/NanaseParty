using System;
using System.Collections;
using TetraCreations.Attributes;
using UnityEngine;
namespace ScenesScripts.Lobby
{
    public class LobbyLightManager : MonoBehaviour
    {
        [Header("Skybox Materials")]
        public Material skyBox_Usually; // 白天
        public Material skyBox_Light;   // 早晨/黄昏
        public Material skyBox_Night;   // 夜晚

        [Header("Time Settings")]
        [Tooltip("UTC时差（整数小时），正数=比UTC晚，负数=比UTC早")]
        public int timeZoneOffset = 8; // 默认北京时间+8
        public bool useLocalTime = true;

        [Header("Time Transition")]
        [Title("晨光开始时间")]
        [Range(0, 12)]
        public float dawnStartHour = 6f;
        [Title("暮光开始时间")]
        [Range(12, 24)]
        public float duskStartHour = 19f;

        private DateTime currentTime;

        private string state;

        private void Awake () => StartCoroutine(UpdateSkybox());

        public IEnumerator UpdateSkybox ()
        {
            while (true)
            {
                currentTime = GetCurrentTime();
                float hour = currentTime.Hour + currentTime.Minute / 60f;

                if (IsTransitionTime(hour, dawnStartHour, 2f))
                {
                    // 晨光过渡 (夜晚->白天)
                    state = "night to day";
                    float lerpFactor = (hour - dawnStartHour) / 2f;
                    RenderSettings.skybox.Lerp(skyBox_Night, skyBox_Light, lerpFactor);
                    DynamicGI.UpdateEnvironment();
                }
                else if (IsTransitionTime(hour, duskStartHour, 2f))
                {
                    // 暮光过渡 (白天->夜晚)
                    state = "day to night";
                    float lerpFactor = (hour - duskStartHour) / 2f;
                    RenderSettings.skybox.Lerp(skyBox_Usually, skyBox_Light, lerpFactor);
                    DynamicGI.UpdateEnvironment();
                }
                else if (hour >= dawnStartHour + 2f && hour < duskStartHour)
                {
                    // 白天
                    state = "day";
                    RenderSettings.skybox = skyBox_Usually;
                    DynamicGI.UpdateEnvironment();
                }
                else
                {
                    // 夜晚
                    state = "night";
                    RenderSettings.skybox = skyBox_Night;
                    DynamicGI.UpdateEnvironment();
                }
                Debug.Log(state);
                yield return new WaitForSeconds(3);
            }
        }
        [Button(nameof(Get24State))]
        public void Get24State ()
        {
            for (int i = 0; i < 24; i++)
            {
                currentTime = new DateTime(2025, 6, 18, i, 0, 0);


                float hour = currentTime.Hour + currentTime.Minute / 60f;

                if (IsTransitionTime(hour, dawnStartHour, 2f))
                {
                    // 晨光过渡 (夜晚->白天)

                    state = "night to day";
                    float lerpFactor = (hour - dawnStartHour) / 2f;

                }
                else if (IsTransitionTime(hour, duskStartHour, 2f))
                {
                    // 暮光过渡 (白天->夜晚)
                    state = "day to night";
                    float lerpFactor = (hour - duskStartHour) / 2f;

                }
                else if (hour >= dawnStartHour + 2f && hour < duskStartHour)
                {
                    // 白天

                    state = "day";

                }
                else
                {
                    // 夜晚
                    state = "night";

                }
                Debug.Log($"hour:{i}  state:{state}");
            }
        }

        bool IsTransitionTime (float currentHour, float startHour, float duration)
        {
            return currentHour >= startHour && currentHour < startHour + duration;
        }

        DateTime GetCurrentTime ()
        {
            DateTime baseTime = useLocalTime ? DateTime.Now : DateTime.UtcNow;
            return baseTime.AddHours(timeZoneOffset);
        }

        // 编辑器快捷方法
        [ContextMenu("Apply Time Zone Offset")]
        public void ApplyTimeZoneOffset ()
        {
            UpdateSkybox();
            Debug.Log($"当前时区时间: {currentTime:yyyy-MM-dd HH:mm:ss} (UTC{(timeZoneOffset >= 0 ? "+" : "")}{timeZoneOffset})");
        }

        // 动态调整时差
        public void SetTimeZoneOffset (int offset)
        {
            timeZoneOffset = offset;
            UpdateSkybox();
        }
        public bool IsNightTime ()
        {
            Debug.Log(state);
            float hour = currentTime.Hour + currentTime.Minute / 60f;
            return (state != "day" && state != "day to night");
        }

        /// <summary>
        /// 静态方法：全局设置时区偏移（会影响所有LobbyLightManager实例）
        /// </summary>
        /// <param name="offset">新的时区偏移（整数小时）</param>
        public static void SetGlobalTimeZoneOffset (int offset)
        {
            // 获取场景中所有的LobbyLightManager实例
            LobbyLightManager[] managers = FindObjectsOfType<LobbyLightManager>();
            // 更新每个实例的时区偏移
            foreach (var manager in managers)
            {
                manager.timeZoneOffset = offset;
            }
            //PopupManager.PopMessage("修改成功", $"全局时区偏移已更新为: UTC{(offset >= 0 ? "+" : "")}{offset}");
        }

    }
}
