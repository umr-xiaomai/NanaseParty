using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.UI
{
    /// <summary>
    /// 显示圆圈加载页面（带5秒自动关闭功能）
    /// </summary>
    public class ShowLoading : IDisposable
    {
        private GameObject _gameObjectLoading;
        private Coroutine _autoCloseCoroutine;
        private MonoBehaviour _coroutineRunner;

        /// <summary>
        /// 构造函数（自动创建隐藏式Coroutine运行器）
        /// </summary>
        public ShowLoading (string title = "")
        {
            // 创建隐藏的Coroutine运行器
            var runnerObj = new GameObject("LoadingCoroutineRunner");
            _coroutineRunner = runnerObj.AddComponent<MonoBehaviourProxy>();
            UnityEngine.Object.DontDestroyOnLoad(runnerObj);

            CreateLoadingObject(title);
            StartAutoCloseTimer();
        }

        private void CreateLoadingObject (string title)
        {
            _gameObjectLoading = UnityEngine.Object.Instantiate(
                Resources.Load<GameObject>("GameObject/Popup/WaitLoading"));

            if (!string.IsNullOrEmpty(title))
            {
                SetTitle(title);
            }
        }

        private void StartAutoCloseTimer ()
        {
            _autoCloseCoroutine = _coroutineRunner.StartCoroutine(AutoCloseAfterDelay(5f));
        }

        private IEnumerator AutoCloseAfterDelay (float seconds)
        {
            yield return new WaitForSeconds(seconds);
            KillLoading();
        }

        public void SetTitle (string title)
        {
            if (_gameObjectLoading == null) return;

            foreach (var t in _gameObjectLoading.GetComponentsInChildren<Transform>())
            {
                if (t.name == "title" && t.TryGetComponent(out Text text))
                {
                    text.text = title;
                    return;
                }
            }
        }

        /// <summary>
        /// 关闭加载界面（自动停止计时器）
        /// </summary>
        public bool KillLoading ()
        {
            try
            {
                if (_autoCloseCoroutine != null)
                {
                    _coroutineRunner.StopCoroutine(_autoCloseCoroutine);
                }

                if (_gameObjectLoading != null)
                {
                    UnityEngine.Object.Destroy(_gameObjectLoading);
                    _gameObjectLoading = null;
                }

                UnityEngine.Object.Destroy(_coroutineRunner.gameObject);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Dispose ()
        {
            KillLoading();
        }

        // 其他原有方法保持不变...

        /// <summary>
        /// 用于运行协程的代理MonoBehaviour
        /// </summary>
        private class MonoBehaviourProxy : MonoBehaviour { }
    }
}