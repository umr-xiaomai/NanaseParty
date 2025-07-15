using Common;
using GameManager;
using System.Collections;
using System.Collections.Generic;
using TetraCreations.Attributes;
using UnityEngine;
using UnityEngine.UI;
namespace ScenesScripts.MiniGame.Rouge1
{
    public class Rouge1GameManager : MonoBehaviour
    {
        public static bool isPlaying;
        [Title("生成怪兽的控制器")]
        public MonsterManager monsterManager;
        [Title("角色控制器")]
        public PlayerController playerController;
        [Title("发射控制器")]
        public SwordShootController swordShootController;
        [Title("背景循环")]
        public AudioSource audioSource_backLoop;
        [Title("音效")]
        public AudioSource audioSource_effict;

        public List<AudioClip> audioClip_backloops = new();

        [Title("得分")]
        public Text text_grace;
        private long grace;

        private AudioClip audioClip_shoot;
        private AudioClip audioClip_die;

        private void Start ()
        {
            audioClip_shoot = Resources.Load<AudioClip>("Audio/Effict/Rouge1/shoot");
            audioClip_die = Resources.Load<AudioClip>("Audio/Effict/Rouge1/die");
            isPlaying = true;
            monsterManager.StartGame();
            swordShootController.StartGame();
            StartCoroutine(GraceEvent());
            StartCoroutine(WaitForAudioComplete());

        }


        // 协程：等待音频播放完成
        private IEnumerator WaitForAudioComplete ()
        {
            while (true)
            {
                yield return new WaitWhile(() => audioSource_backLoop.isPlaying);
                audioSource_backLoop.clip = audioClip_backloops[GameAPI.GetRandomInAB(0, audioClip_backloops.Count - 1)];
                audioSource_backLoop.Play();
            }


        }
        public void PlayShootEffict ()
        {
            audioSource_effict.PlayOneShot(audioClip_shoot);
        }
        public void PlayDieEffict ()
        {
            audioSource_effict.PlayOneShot(audioClip_die);
        }
        private IEnumerator GraceEvent ()
        {
            while (true)
            {
                if (!Rouge1GameManager.isPlaying)
                {
                    StopAllCoroutines();
                    yield break;

                }
                grace++;
                text_grace.text = $"得分：{grace}";

                yield return new WaitForSeconds(1);
            }
        }
        public void ReturnMainLobby ()
        {
            var _ = new LoadingSceneManager<string>("Game-Lobby");
        }

    }
}