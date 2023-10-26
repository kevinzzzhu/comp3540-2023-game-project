using System.Collections;
using System.Collections.Generic;
using TMPro;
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

    public string selectedAttribute;
    public float selectedVal;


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
            Debug.Log(attribute_1);

            goldRefreshReductionAnime();
            selectProperty.RefreshReduceGold();

            Animator animator_1 = attribute_1.GetComponent<Animator>();
            Animator animator_2 = attribute_2.GetComponent<Animator>();
            Animator animator_3 = attribute_3.GetComponent<Animator>();

            animator_1.SetTrigger("drop");
            animator_2.SetTrigger("drop");
            animator_3.SetTrigger("drop");

        }
        else if (button.name == "Att1Btt")
        {
            selectedAttribute = selectProperty.ChangeShowTxt(selectProperty.att1Str);
            selectedVal = selectProperty.att1Val;
            
            Animator animator = attribute_1.GetComponent<Animator>();
            Animator animator_att = GameObject.Find(selectProperty.ChangeShowTxt(selectProperty.att1Str) + " up").GetComponent<Animator>();

            notifyAnimeController(animator_att);
            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");
            animator_att.SetTrigger("clicked");

            Animator animator_2 = attribute_2.GetComponent<Animator>();
            Animator animator_3 = attribute_3.GetComponent<Animator>();

            animator_2.SetTrigger("drop");
            animator_3.SetTrigger("drop");

        }
        else if (button.name == "Att2Btt")
        {
            selectedAttribute = selectProperty.ChangeShowTxt(selectProperty.att2Str);
            selectedVal = selectProperty.att2Val;

            Animator animator = attribute_2.GetComponent<Animator>();
            Animator animator_att = GameObject.Find(selectProperty.ChangeShowTxt(selectProperty.att2Str) + " up").GetComponent<Animator>();

            notifyAnimeController(animator_att);
            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");
            animator_att.SetTrigger("clicked");

            Animator animator_1 = attribute_1.GetComponent<Animator>();
            Animator animator_3 = attribute_3.GetComponent<Animator>();

            animator_1.SetTrigger("drop");
            animator_3.SetTrigger("drop");
        }
        else
        {
            selectedAttribute = selectProperty.ChangeShowTxt(selectProperty.att3Str);
            selectedVal = selectProperty.att3Val;

            Animator animator = attribute_3.GetComponent<Animator>();
            Animator animator_att = GameObject.Find(selectProperty.ChangeShowTxt(selectProperty.att3Str) + " up").GetComponent<Animator>();

            notifyAnimeController(animator_att);
            // Trigger the animation in line 1
            animator.SetTrigger("btnClicked");
            animator_att.SetTrigger("clicked");

            Animator animator_1 = attribute_1.GetComponent<Animator>();
            Animator animator_2 = attribute_2.GetComponent<Animator>();

            animator_1.SetTrigger("drop");
            animator_2.SetTrigger("drop");
        }

    }

    public void notifyAnimeController(Animator animator)
    {
        animator.gameObject.GetComponent<TextMeshProUGUI>().text = "+ " + selectedVal;
        if (selectedAttribute == "Life Steal" || selectedAttribute == "Critical" || selectedAttribute == "Critical Damage")
        {
            animator.gameObject.GetComponent<TextMeshProUGUI>().text += "%";
        }
    }

    public void goldRefreshReductionAnime()
    {
        GameObject goldUp = GameObject.Find("Gold up");
        goldUp.GetComponent<TextMeshProUGUI>().color = new Color(1.0f, 0.0f, 0.0f, 0.0f);
        goldUp.GetComponent<TextMeshProUGUI>().text = "- " + selectProperty.refreshCost;
        goldUp.GetComponent<Animator>().SetTrigger("clicked");

    }
}
