using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectPropertyButton : MonoBehaviour
{
    private Button button;
    private SelectProperty selectProperty;
    public int index;

    public GameObject attribute_1;
    public GameObject attribute_2;
    public GameObject attribute_3;


    // Start is called before the first frame update
    void Start()
    {
        selectProperty = GameObject.Find("GameManager").GetComponent<SelectProperty>();
        button = GetComponent<Button>();
        button.onClick.AddListener(SetValue);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SetValue()
    {
        Debug.Log(gameObject.name + " was clicked");

        if (button.CompareTag("RefreshBtt"))
        {
            selectProperty.RefreshReduceGold();
        }
        else if (button.name == "Att1Btt")
        {
            Animator animator = attribute_1.GetComponent<Animator>();

            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");

            // Wait for the animation to finish
            //StartCoroutine(WaitForAnimationThenExecuteCode(animator, index));
        }
        else if (button.name == "Att2Btt")
        {
            Animator animator = attribute_2.GetComponent<Animator>();

            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");

            // Wait for the animation to finish
            //StartCoroutine(WaitForAnimationThenExecuteCode(animator, index));
        }
        else
        {
            Animator animator = attribute_3.GetComponent<Animator>();

            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");

            // Wait for the animation to finish
            //StartCoroutine(WaitForAnimationThenExecuteCode(animator, index));
        }

    }

    private IEnumerator WaitForAnimationThenExecuteCode(Animator animator, int index)
    {
        // Wait for the transition to end
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime <= 1.0f);

        // Now, execute the code that needs to wait for the animation

        if (index == 1)
        {
            selectProperty.att1Txt.text = selectProperty.ChangeShowTxt(selectProperty.att1Str) + ": +" + selectProperty.att1Val;
            selectProperty.changeBorder(selectProperty.border_1, selectProperty.Quality());
        }
        else if (index == 2)
        {
            selectProperty.att2Txt.text = selectProperty.ChangeShowTxt(selectProperty.att2Str) + ": +" + selectProperty.att2Val;
            selectProperty.changeBorder(selectProperty.border_2, selectProperty.Quality());
        }
        else
        {
            selectProperty.att3Txt.text = selectProperty.ChangeShowTxt(selectProperty.att3Str) + ": +" + selectProperty.att3Val;
            selectProperty.changeBorder(selectProperty.border_3, selectProperty.Quality());
        }

        selectProperty.UpdatePlayerValue(index);

        // You can also trigger the "used" animation here if needed
        animator.SetTrigger("used");
    }
}
