using UnityEngine;
namespace ScenesScripts.Lobby.Menherachan
{
    public class MenheraTrigger : MonoBehaviour
    {
        public void ResetTrigger ()
        {

            Debug.Log("清除trigger");
            this.GetComponent<Animator>().SetBool(MenherachanManager.menhera_Trigger, false);

        }
    }

}
