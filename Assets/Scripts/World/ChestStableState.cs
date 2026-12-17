using UnityEngine;

public sealed class ChestStableState : StateMachineBehaviour
{
    public bool isOpenState;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponent<Chest>()?.OnStableStateReached(isOpenState);
    }
}
