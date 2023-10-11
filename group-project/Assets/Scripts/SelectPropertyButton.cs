using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectPropertyButton : MonoBehaviour
{
    private Button button;
    private SelectProperty selectProperty;
    public int index;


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
        else
        {
            selectProperty.UpdatePlayerValue(index);
        }


    }

}
