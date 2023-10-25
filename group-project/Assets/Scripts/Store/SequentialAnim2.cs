using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequentialAnim2 : StateMachineBehaviour
{
    public StoreManager storeManager;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.GetBool("inactivate") == true)
        {
            animator.gameObject.transform.localScale = new Vector3(1.3f, 1, 1);
            animator.SetBool("inactivate", false);
            animator.gameObject.SetActive(false);
            //animator.SetBool("inactivate", false);
            //animator.gameObject.SetActive(false);
            //animator.gameObject.transform.localScale = new Vector3(1.3f, 1, 1);
            //animator.SetBool("inactivate", false);
            //animator.gameObject.SetActive(false);
            //storeManager = GameObject.Find("GameManager").GetComponent<StoreManager>();
            //storeManager.AddedGameObject(animator.gameObject, storeManager.index_for_use);
            //storeManager.index_for_use = 0;
            //storeManager.loadPlayerStats();

            //animator.SetBool("inactivate",true);

            //animator.gameObject.SetActive(false);
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    if (animator.GetBool("inactivate") == true)
    //    {
    //        //animator.SetBool("inactivate", false);
    //        //animator.gameObject.SetActive(false);
    //        //animator.gameObject.transform.localScale = new Vector3(1.3f, 1, 1);
    //        //storeManager = GameObject.Find("GameManager").GetComponent<StoreManager>();
    //        //storeManager.AddedGameObject(animator.gameObject, storeManager.index_for_use);
    //        //storeManager.index_for_use = 0;
    //        //storeManager.loadPlayerStats();

    //        //animator.SetBool("inactivate",true);

    //        //animator.gameObject.SetActive(false);
    //    }
    //}

// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //if (animator.GetBool("inactivate") == true)
        //{
        //    animator.SetBool("inactivate", false);
        //    animator.gameObject.SetActive(false);
        //    //animator.gameObject.transform.localScale = new Vector3(1.3f, 1, 1);
        //    //storeManager = GameObject.Find("GameManager").GetComponent<StoreManager>();
        //    //storeManager.AddedGameObject(animator.gameObject, storeManager.index_for_use);
        //    //storeManager.index_for_use = 0;
        //    //storeManager.loadPlayerStats();

        //    //animator.SetBool("inactivate",true);

        //    //animator.gameObject.SetActive(false);
        //}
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
