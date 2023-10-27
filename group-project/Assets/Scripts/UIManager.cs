using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerController playerController;
    public TextMeshProUGUI level, gold, hp, speed, atk, atkSpeed, lifeSteal,knockBack, range, crit, critDmg;
    // Start is called before the first frame update
    void Start()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        // when initialize, acquire current player's stats
        UpdateStats();
    }

    // update the player stats
    public void UpdateStats()
    {
        level.text = playerController.level.ToString();
        gold.text = playerController.gold.ToString();
        hp.text = playerController.maxHp.ToString();
        speed.text = playerController.moveSpeed.ToString();
        atk.text = playerController.playerAttack.ToString();
        atkSpeed.text = playerController.attackSpeed.ToString();
        lifeSteal.text = playerController.lifeSteal.ToString() + "%";
        knockBack.text = playerController.knockBack.ToString();
        range.text = playerController.range.ToString();
        crit.text = playerController.critical.ToString() + "%";
        critDmg.text = playerController.criticalDamage.ToString() + "%";
    }

    public void selectButton()
    {
        gameObject.GetComponent<AudioSource>().Play();
    }

    // update stats from increase
    //public void UpdateFromNew()
    //{
    //    level.text = playerController.level.ToString();
    //    gold.text = playerController.gold.ToString();

    //    float hpN = float.Parse((playerController.animController.hp.text).Substring(1,2)) + playerController.hp;
    //    Debug.Log(playerController.animController.hp.text);
    //    float speedN = float.Parse((playerController.animController.hp.text).ToString().Substring(1, 2)) + playerController.moveSpeed;
    //    float atkN = float.Parse((playerController.animController.hp.text).Substring(1, 2)) + playerController.playerAttack;
    //    float atkSpeedN = float.Parse((playerController.animController.hp.text).Substring(1, 2)) + playerController.attackSpeed;
    //    float lifeStealN = float.Parse((playerController.animController.hp.text).Substring(1, 2)) + playerController.lifeSteal;
    //    float critN = float.Parse((playerController.animController.hp.text).Substring(1, 2)) + playerController.critical;
    //    float critDmgN = float.Parse((playerController.animController.hp.text).Substring(1, 2)) + playerController.criticalDamage;

    //    hp.text = hpN.ToString();
    //    speed.text = speedN.ToString();
    //    atk.text = atkN.ToString();
    //    atkSpeed.text = atkSpeedN.ToString();
    //    lifeSteal.text = lifeStealN.ToString() + "%";
    //    crit.text = critN.ToString() + "%";
    //    critDmg.text = critDmgN.ToString() + "%";

    //}
}
