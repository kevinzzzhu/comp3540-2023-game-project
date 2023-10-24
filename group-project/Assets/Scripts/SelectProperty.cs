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
    // Reference gamemanager
    public GameManager gameManager;

    public float att1Val;
    public float att2Val;
    public float att3Val;
    public string att1Str;
    public string att2Str;
    public string att3Str;
    public int pointsLeft;
    public float refreshCost = 2f;

    // Set max
    private float max_moveSpeed = 10;
    private float max_attackSpeed = 90;
    private float max_lifeSteal = 100;
    private float max_critical = 100;
    private List<string> playerVar;


    public TextMeshProUGUI pointsLeftText;
    public TextMeshProUGUI att1Txt;
    public TextMeshProUGUI att2Txt;
    public TextMeshProUGUI att3Txt;
    public TextMeshProUGUI valuesText;
    public GameObject selectScreen;
    public Button refreshButtonLevelUp;
    public Button refreshButtonStore;

    public GameObject border_1;
    public GameObject border_2;
    public GameObject border_3;

    public Sprite sprite_1;
    public Sprite sprite_2;
    public Sprite sprite_3;
    public Sprite sprite_4;

    public PlayerController player;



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
        CheckMaxVariable();


        // Update points
        pointsLeft = points;
        pointsLeftText.text = "Points Left: " + points.ToString();

        // Update refresh button text
        refreshButtonLevelUp.transform.Find("Text").GetComponent<TMP_Text>().text = "Refresh -$" + refreshCost;
        refreshButtonStore.transform.Find("Text (TMP)").GetComponent<TMP_Text>().text = "Refresh -$" + refreshCost;

        // If 0, inactive select option
        if (points == 0)
        {
            //selectScreen.SetActive(false);
            //gameManager.isInStore = true;
            
        }
        else
        {
            // Randomly generate variables and values
            att1Str = playerVar[GenerateRandomNumber(0, playerVar.Count)];
            att2Str = playerVar[GenerateRandomNumber(0, playerVar.Count)];
            att3Str = playerVar[GenerateRandomNumber(0, playerVar.Count)];
            att1Val = GenerateRandomNumber(1, VariableRange(att1Str) + 1);
            att2Val = GenerateRandomNumber(1, VariableRange(att2Str) + 1);
            att3Val = GenerateRandomNumber(1, VariableRange(att3Str) + 1);

            // Update to text
            att1Txt.text = ChangeShowTxt(att1Str) + "\n +" + att1Val;
            att2Txt.text = ChangeShowTxt(att2Str) + "\n +" + att2Val;
            att3Txt.text = ChangeShowTxt(att3Str) + "\n +" + att3Val;

            // Update border of text box according to values
            changeBorder(border_1, Quality(att1Val, VariableRange(att1Str)));
            changeBorder(border_2, Quality(att2Val, VariableRange(att2Str)));
            changeBorder(border_3, Quality(att3Val, VariableRange(att3Str)));
           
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
        else if (variable == "knockBack")
        {
            player.knockBack += value;
        }
        else if (variable == "range")
        {
            player.range += value;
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
        if (player.gold >= refreshCost)
        {
            player.gold -= refreshCost;

            refreshCost = CalculateRefreshCost();

            RefreshValue(pointsLeft);
        }
    }

    public float CalculateRefreshCost()
    {
        return Mathf.Round(refreshCost * 1.5f);
    }




    public int GenerateRandomNumber(int min, float max)
    {
        return UnityEngine.Random.Range(min, (int) max);
    }

    public int Quality(float target, float max)
    {
        if (target <= max * 0.4)
        {
            return 1;
        } else if (max * 0.4 < target && target <= max * 0.7)
        {
            return 2;
        } else if (max * 0.7 < target && target <= max * 0.9)
        {
            return 3;
        } else { return 4;}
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

    public string ChangeShowTxt(string s)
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
        else if (s == "knockBack")
        {
            return "Knock Back";
        }
        else if (s == "range")
        {
            return "Range";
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


    private void CheckMaxVariable()
    {
        playerVar = new List<string> { "maxHp", "moveSpeed", "playerAttack", "attackSpeed", "lifeSteal", "critical", "criticalDamage" };
        if (player.moveSpeed >= max_moveSpeed)
        {
            playerVar.Remove("moveSpeed");
        }
        if (player.attackSpeed >= max_attackSpeed)
        {
            playerVar.Remove("attackSpeed");
        }
        if (player.lifeSteal >= max_lifeSteal)
        {
            playerVar.Remove("lifeSteal");
        }
        if (player.critical >= max_critical)
        {
            playerVar.Remove("critical");
        }
    }

    private float VariableRange(string variable)
    {
        if (variable == "maxHp")
        {
            return 20;
        }
        else if (variable == "moveSpeed")
        {
            return MathF.Min(2, max_moveSpeed - player.moveSpeed);
        }
        else if (variable == "playerAttack")
        {
            return 10;
        }
        else if (variable == "attackSpeed")
        {
            return MathF.Min(5, max_attackSpeed - player.attackSpeed);
        }
        else if (variable == "lifeSteal")
        {
            return MathF.Min(5, max_lifeSteal - player.lifeSteal);
        }
        else if (variable == "critical")
        {
            return MathF.Min(5, max_critical - player.critical);
        }
        else
        {
            return 10;
        }
    }

    public void resetRefreshCost(int currentRound)
    {
        refreshCost = 2f * (currentRound);
    }

}
