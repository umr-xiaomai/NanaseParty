using DG.Tweening;
using ScenesScripts.Lobby.Pet;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
namespace ScenesScripts.Lobby
{
    public class LobbyCameraManager : MonoBehaviour
    {
        public class PositionInfo
        {
            public string name { get; set; } = "";
            public Vector3 position { get; set; } = Vector3.zero;
            public Vector3 rotation { get; set; } = Vector3.zero;
            public UnityAction inCall { get; set; } = new(() => { });
            public UnityAction outCall { get; set; } = new(() => { });
        }
        public List<PositionInfo> PositionInfos = new();
        public AudioSource AudioPlayer_Effict;
        public static Tweener animatingTweener;
        public GameObject mainCanvas;
        /// <summary>
        /// 大厅摄像机位置索引
        /// </summary>
        public static int CameraIndex;

        private void Start ()
        {
            PositionInfos.Add(new PositionInfo
            {
                name = "AIChat",
                position = new Vector3(-0.657000005f, 0.907000005f, -1.171f),
                rotation = new Vector3(3.33399582f, 324.100983f, 0.107996315f),
                inCall = () =>
                {
                    // GameObject.Find("Menherachan").GetComponent<MenherachanManager>().menhera_Head.LookAt(Camera.main.transform);
                }
            });
            PositionInfos.Add(new PositionInfo
            {
                name = "Pet",
                position = new Vector3(5.32375431f, 0.820021152f, -1.10801721f),
                rotation = new Vector3(20.3354816f, 34.5373993f, 2.18525511e-05f),
                inCall = () => { Debug.Log("in pet");/* mainCanvas.SetActive(false);*/ },
                outCall = () => { Debug.Log("out pet");/* mainCanvas.SetActive(true);*/ }

            });
            animatingTweener = animatingTweener = this.gameObject.transform.DORotate(PositionInfos[0].rotation, 0.5f);
        }
        public void NextScene ()
        {
            if (animatingTweener.IsPlaying()) return;
            AudioPlayer_Effict.PlayOneShot(Resources.Load<AudioClip>("Audio/Effict/LobbyCameraMove"));
            PositionInfos[CameraIndex].outCall.Invoke();
            if (CameraIndex + 1 > PositionInfos.Count - 1)
            {
                CameraIndex = 0;
            }
            else
                CameraIndex++;
            animatingTweener = this.gameObject.transform.DOMove(PositionInfos[CameraIndex].position, 1f);
            animatingTweener = this.gameObject.transform.DORotate(PositionInfos[CameraIndex].rotation, 1f);
            PositionInfos[CameraIndex].inCall.Invoke();
        }
        public void BackScene ()
        {
            if (animatingTweener.IsPlaying()) return;
            AudioPlayer_Effict.PlayOneShot(Resources.Load<AudioClip>("Audio/Effict/LobbyCameraMove"));

            PositionInfos[CameraIndex].outCall.Invoke();
            if (CameraIndex - 1 < 0)
            {
                CameraIndex = PositionInfos.Count - 1;
            }
            else
                CameraIndex--;
            animatingTweener = this.gameObject.transform.DOMove(PositionInfos[CameraIndex].position, 1f);
            animatingTweener = this.gameObject.transform.DORotate(PositionInfos[CameraIndex].rotation, 1f);
            PositionInfos[CameraIndex].inCall.Invoke();
        }
        public void ToScene (string name)
        {
            if (animatingTweener.IsPlaying()) return;
            var _to = PositionInfos.FirstOrDefault(x => x.name == name);
            animatingTweener = this.gameObject.transform.DOMove(_to.position, 1f);
            animatingTweener = this.gameObject.transform.DORotate(_to.rotation, 1f);
            PositionInfos[CameraIndex].inCall.Invoke();
            CameraIndex = PositionInfos.IndexOf(_to);
        }
        public void InPet ()
        {
            GameObject.Find("Pet").GetComponent<PetManager>().GetInPetPage();
        }
    }
}

