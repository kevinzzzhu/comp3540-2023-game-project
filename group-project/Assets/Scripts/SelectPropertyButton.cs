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
            attribute_1.GetComponent<Animator>().SetTrigger("btnClicked");
            selectProperty.UpdatePlayerValue(index);
            attribute_1.GetComponent<Animator>().SetTrigger("used");
        }
        else if (button.name == "Att2Btt")
        {
            Animator animator = attribute_2.GetComponent<Animator>();

            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");

            // Wait for the animation to finish
            StartCoroutine(WaitForAnimationThenExecuteCode(animator, index));
        }
        else
        {
            attribute_3.GetComponent<Animator>().SetTrigger("btnClicked");
            selectProperty.UpdatePlayerValue(index);
            attribute_3.GetComponent<Animator>().SetTrigger("used");
        }

    }

    private IEnumerator WaitForAnimationThenExecuteCode(Animator animator, int index)
    {
        // Wait for the animation to finish
        yield return new WaitForSeconds(animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);

        // Now, execute the code that needs to wait for the animation
        selectProperty.UpdatePlayerValue(index);

        // You can also trigger the "used" animation here if needed
        animator.SetTrigger("used");
    }
}
