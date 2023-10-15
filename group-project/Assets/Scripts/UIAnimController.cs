using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class UIAnimController : MonoBehaviour
{
    public PlayerController playerController;
    public TextMeshProUGUI level, gold, hp, speed, atk, atkSpeed, lifeSteal, crit, critDmg;
    // Start is called before the first frame update
    void Start()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        // when initialize, acquire current player's level up stats
        //UpdateStats();
    }

    // Update level up stats
    /*
    public void UpdateStats()
    {
        level.text = "+" + playerController.level.ToString();
        gold.text = "+" + playerController.gold.ToString();
        hp.text = "+" + ((int) Math.Round(playerController.hpIncrease())).ToString();
        speed.text = "+" + playerController.speedIncrease().ToString("0.0");
        atk.text = "+" + playerController.atkIncrease().ToString("0.0");
        atkSpeed.text = "+" + playerController.atkSpdIncrease().ToString("0.0");
        lifeSteal.text = "+" + playerController.lifeStealIncrease().ToString("0.0") + "%";
        crit.text = "+" + playerController.critIncrease().ToString("0.0") + "%";
        critDmg.text = "+" + playerController.critDmgIncrease().ToString("0.0") + "%";
    }*/
}
