using TMPro;
using UnityEngine;
namespace ScenesScripts.MiniGame.Rouge1
{
    [RequireComponent(typeof(BoxCollider))]
    public class MonstersController : MonoBehaviour
    {
        public System.Numerics.BigInteger bloodVolume;
        public Animator animator;
        public Transform canvas;
        public TextMeshProUGUI bloodText;
        public void Start ()
        {
            animator = GetComponent<Animator>();
        }
        private void OnTriggerEnter (Collider other)
        {
            if (!other.gameObject.CompareTag("Player"))
            {
                return;
            }
            GameObject.Find("EventSystem").GetComponent<MonsterManager>().GenerateBaoXiang(this.gameObject.transform.position, this.gameObject.transform.rotation, this.transform.parent.transform);
            other.gameObject.GetComponent<PlayerController>().MonsterTriggerCall(bloodVolume);
            Destroy(this.gameObject);
        }
        private void OnBecameVisible ()
        {
            animator.SetBool("attack", true);
        }
        private void Update ()
        {
            //canvas.transform.LookAt(Camera.main.transform);
            bloodText.text = Rouge1Utils.FormatBigInteger(bloodVolume);
            if (bloodVolume <= 0)
            {
                Die();
            }

        }
        public void Attack (System.Numerics.BigInteger hurt)
        {
            bloodVolume -= hurt;
        }
        public void Die ()
        {
            GameObject.Find("EventSystem").GetComponent<MonsterManager>().GenerateBaoXiang(this.gameObject.transform.position, this.gameObject.transform.rotation, this.transform.parent.transform);
            GameObject.Find("EventSystem").GetComponent<Rouge1GameManager>().PlayDieEffict();
            Destroy(this.gameObject);
        }

    }
}