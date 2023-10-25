using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequentialAnim : StateMachineBehaviour
{
    public StoreManager storeManager;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetTrigger("taken");
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("taken");
        animator.SetBool("leave", true);

        if (animator.GetBool("leave") == true)
        {
            storeManager = GameObject.Find("GameManager").GetComponent<StoreManager>();
            storeManager.AddedGameObject(animator.gameObject, storeManager.index_for_use);
            storeManager.index_for_use = 0;
            storeManager.loadPlayerStats();

            animator.SetBool("inactivate", true);

            //animator.gameObject.SetActive(false);
        }

        //animator.gameObject.SetActive(false);
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
