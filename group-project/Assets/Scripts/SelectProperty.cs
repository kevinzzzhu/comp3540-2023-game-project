using NUnit.Framework.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class SelectProperty : MonoBehaviour
{
    private float att1Val;
    private float att2Val;
    private float att3Val;
    private string att1Str;
    private string att2Str;
    private string att3Str;
    private int pointsLeft;

    List<string> playerVar = new List<string> { "maxHp", "moveSpeed", "playerAttack", "attackSpeed", "lifeSteal", "critical", "criticalDamage" };


    public TextMeshProUGUI pointsLeftText;
    public TextMeshProUGUI att1Txt;
    public TextMeshProUGUI att2Txt;
    public TextMeshProUGUI att3Txt;
    public TextMeshProUGUI valuesText;
    public GameObject selectScreen;
    public Button nextButton;

    public GameObject border_1;
    public GameObject border_2;
    public GameObject border_3;

    public Sprite sprite_1;
    public Sprite sprite_2;
    public Sprite sprite_3;
    public Sprite sprite_4;

    private PlayerController player;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        

    }

    // Refresh Select Property values
    public void RefreshValue(int points)
    {
        player = GameObject.Find("Player").GetComponent<PlayerController>();

        valuesText.text = player.level + "\n" + "\n" + player.gold + "\n" + "\n" + player.maxHp + "\n" + "\n" +
            player.moveSpeed + "\n" + "\n" + player.playerAttack + "\n" + "\n" + player.attackSpeed + "\n" + "\n" +
            player.lifeSteal + "\n" + "\n" + player.critical + "\n" + "\n" + player.criticalDamage;

        // Update points
        pointsLeft = points;
        pointsLeftText.text = "Points Left: " + points.ToString();

        // If 0, inactive select option
        if (points == 0)
        {
            selectScreen.SetActive(false);
        }
        else
        {
            // Randomly generate variables and values
            att1Str = playerVar[GenerateRandomNumber(0, 7)];
            att2Str = playerVar[GenerateRandomNumber(0, 7)];
            att3Str = playerVar[GenerateRandomNumber(0, 7)];
            att1Val = GenerateRandomNumber(1, 10);
            att2Val = GenerateRandomNumber(1, 10);
            att3Val = GenerateRandomNumber(1, 10);

            // Update to text
            att1Txt.text = ChangeShowTxt(att1Str) + ": +" + att1Val;
            att2Txt.text = ChangeShowTxt(att2Str) + ": +" + att2Val;
            att3Txt.text = ChangeShowTxt(att3Str) + ": +" + att3Val;

            // Update border of text box according to values
            changeBorder(border_1, Quality());
            changeBorder(border_2, Quality());
            changeBorder(border_3, Quality());
           
        }

    }

    public void UpdatePlayerValue(int index)
    {

        if (index == 1)
        {
            AssignValue(att1Str, att1Val);
        }
        else if (index == 2)
        {
            AssignValue(att2Str, att2Val);
        }
        else
        {
            AssignValue(att3Str, att3Val);
        }

        // Reduce one points and refresh again
        pointsLeft -= 1;
        RefreshValue(pointsLeft);

    }

    private void AssignValue(string variable, float value)
    {
        if (variable == "maxHp")
        {
            player.maxHp += value;
        }
        else if (variable == "moveSpeed")
        {
            player.moveSpeed += value;
        }
        else if (variable == "playerAttack")
        {
            player.playerAttack += value;
        }
        else if (variable == "attackSpeed")
        {
            player.attackSpeed += value;
        }
        else if (variable == "lifeSteal")
        {
            player.lifeSteal += value;
        }
        else if (variable == "critical")
        {
            player.critical += value;
        }
        else
        {
            player.criticalDamage += value;
        }
    }

    public void RefreshReduceGold()
    {
        // If player has enough gold to refresh
        if (player.gold >= 2)
        {
            player.gold -= 2;
            RefreshValue(pointsLeft);
        }
    }



    public int GenerateRandomNumber(int min, int max)
    {
        return UnityEngine.Random.Range(min, max);
    }

    public int Quality()
    {
        System.Random rand = new System.Random();
        return rand.Next(1, 5);
    }

    public void changeBorder(GameObject gameObject, int number)
    {
        if (number == 1)
        {
            gameObject.GetComponent<Image>().sprite = sprite_1;
        } else if (number == 2)
        {
            gameObject.GetComponent<Image>().sprite = sprite_2;
        } else if (number == 3)
        {
            gameObject.GetComponent<Image>().sprite = sprite_3;
        } else
        {
            gameObject.GetComponent<Image>().sprite = sprite_4;
        }
    }

    private string ChangeShowTxt(string s)
    {
        if (s == "maxHp")
        {
            return "Max Hp";
        }
        else if (s == "moveSpeed")
        {
            return "Move Speed";
        }
        else if (s == "playerAttack")
        {
            return "Attack Damage";
        }
        else if (s == "attackSpeed")
        {
            return "Attack Speed";
        }
        else if (s == "lifeSteal")
        {
            return "Life Steal";
        }
        else if (s == "critical")
        {
            return "Critical";
        }
        else
        {
            return "Critical Damage";
        }

    }

}
