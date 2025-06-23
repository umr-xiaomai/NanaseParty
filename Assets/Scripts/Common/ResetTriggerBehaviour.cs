using UnityEngine;
namespace Common
{
    public class ResetTriggerBehaviour : StateMachineBehaviour
    {
        public string triggerName;

        override public void OnStateExit (Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            animator.ResetTrigger(triggerName);
        }
    }
}
