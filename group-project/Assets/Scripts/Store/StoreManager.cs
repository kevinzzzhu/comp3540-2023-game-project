using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEditor.ShaderKeywordFilter;

public class StoreManager : MonoBehaviour
{
    // Reference game manager
    public GameManager gameManager;

    public WeaponController weaponController;

    // Reference select property
    public SelectProperty selectProperty;

    private List<Item> items;
    private List<Weapon> weapons;
    // 0: item, 1: weapon
    public int[] cardType = new[] { 0, 0, 0 };

    public GameObject weaponCard1;
    public GameObject weaponCard2;
    public GameObject weaponCard3;
    public GameObject itemCard1;
    public GameObject itemCard2;
    public GameObject itemCard3;
    public TextMeshProUGUI goldLeft;

    public Button refreshButton;
    public Button weaponSelectButton1;
    public Button weaponSelectButton2;
    public Button weaponSelectButton3;
    public Button itemSelectButton1;
    public Button itemSelectButton2;
    public Button itemSelectButton3;
    public Button nextButton;
    public Button sellButton;

    // All the current cards
    // Ether weapon or item should be null for each card
    private Weapon currentWeapon1;
    private Weapon currentWeapon2;
    private Weapon currentWeapon3;
    private Item currentItem1;
    private Item currentItem2;
    private Item currentItem3;
    private Item currentChosenItem;
    private Weapon currentChosenWeapon;

    public int index_for_use = 0;

    // Rarity sprites
    public Sprite normalSprite;
    public Sprite rareSprite;
    public Sprite epicSprite;
    public Sprite legendarySprite;

    // Get player object
    public PlayerController player;

    // Items and weaponsin the inventory
    public GameObject[] inventoryItems;
    public GameObject[] inventoryWeapons;
    public GameObject[] inventoryItemsBgd;
    public GameObject[] inventoryWeaponsBgd;
    public GameObject[] inventoryWeaponDetails;
    public GameObject[] inventoryItemDetails;

    // Get tutorial
    public GameObject shopTutorial;

    // Start is called before the first frame update
    void Start()
    {
        // load all items
        loadItems();
        loadWeapons();
        // Random Card Types for every position
        randomCardType();
        // Load player's stats
        loadPlayerStats();

        initialSetupDetails();

        weaponController = GameObject.Find("Player").GetComponent<WeaponController>();
        // Set listeners for buttons
        refreshButton.onClick.AddListener(refreshCards);
        weaponSelectButton1.onClick.AddListener(equipObject1);
        weaponSelectButton2.onClick.AddListener(equipObject2);
        weaponSelectButton3.onClick.AddListener(equipObject3);
        itemSelectButton1.onClick.AddListener(equipObject1);
        itemSelectButton2.onClick.AddListener(equipObject2);
        itemSelectButton3.onClick.AddListener(equipObject3);
        nextButton.onClick.AddListener(nextLevel);
        sellButton.onClick.AddListener(sellObject);

    }

    public void initialSetupDetails()
    {
        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            inventoryItemDetails[i].SetActive(false);
        }
        for (int i = 0; i < inventoryWeaponDetails.Length; i++)
        {
            inventoryWeaponDetails[i].SetActive(false);
        }
        sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
    }

    // Sell item
    private void sellObject()
    {
        if (currentChosenItem != null)
        {
            player.gold += (int)Math.Ceiling(currentChosenItem.price / 2);
            goldAdditionAnime(currentChosenItem.price / 2);

            for (int i = 0; i < player.items.Length; i++)
            {
                if (player.items[i] == currentChosenItem)
                {
                    // If object is item, remove item from player's inventory and minus stats
                    player.hp -= currentChosenItem.hp;
                    player.playerAttack -= currentChosenItem.damage;
                    player.moveSpeed -= currentChosenItem.speed;
                    player.attackSpeed -= currentChosenItem.attackSpeed;
                    player.knockBack -= currentChosenItem.knockback;
                    player.range -= currentChosenItem.range;
                    player.critical -= currentChosenItem.critChance;
                    player.criticalDamage -= currentChosenItem.critDamage;
                    player.lifeSteal -= currentChosenItem.lifeSteal;
                    player.items[i] = null;

                    notifyAllAnimators2(currentChosenItem.GetNonZeroFields());
                    allAnimatorsTrigger(currentChosenItem.GetNonZeroFields());

                    break;
                }
            }

            currentChosenItem = null;
            currentChosenWeapon = null;
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            initialSetupDetails();
            loadPlayerStats();
            return;
        }
        else if (currentChosenWeapon != null)
        {
            player.gold += (int)Math.Ceiling(currentChosenWeapon.price / 2);
            goldAdditionAnime(currentChosenWeapon.price / 2);

            for (int i = 0; i < player.weapons.Length; i++)
            {
                if (player.weapons[i] == currentChosenWeapon)
                {
                    player.weapons[i] = null;
                    break;
                }
            }

            currentChosenItem = null;
            currentChosenWeapon = null;
            initialSetupDetails();
            loadPlayerStats();
            return;
        }
    }

    public void callweaponDetails1()
    {
        if (inventoryWeaponDetails[0].activeSelf)
        {
            inventoryWeaponDetails[0].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryWeaponsBgd[0].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryWeaponDetails.Length; i++)
        {
            if (i == 0)
            {
                inventoryWeaponDetails[i].SetActive(true);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryWeaponDetails[i].SetActive(false);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }


        if (player.weapons[0] == null) {
            inventoryWeaponDetails[0].transform.Find("Att1Dmg").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[0].transform.Find("Att1Cooldown").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[0].transform.Find("Att1Range").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[0].transform.Find("Att1Knockback").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[0].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[0].transform.Find("Att1Critical").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[0].transform.Find("Att1Discription").GetComponent<TMP_Text>().text = "";

            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }
        currentChosenWeapon = player.weapons[0];
        currentChosenItem = null;

        // Get weapon details and assign it
        // Get weapon damage and assign it to Att1Dmg object
        TMP_Text weaponDamage = inventoryWeaponDetails[0].transform.Find("Att1Dmg").GetComponent<TMP_Text>();
        weaponDamage.text = "ATTACK DAMAGE: " + currentChosenWeapon.damage.ToString();
        // Get weapon cooldown and assign it to Att1Cooldown object
        TMP_Text weaponCooldown = inventoryWeaponDetails[0].transform.Find("Att1Cooldown").GetComponent<TMP_Text>();
        weaponCooldown.text = "Cooldown: " + currentChosenWeapon.cooldown.ToString() + " s";
        // Get weapon range and assign it to Att1Range object
        TMP_Text weaponRange = inventoryWeaponDetails[0].transform.Find("Att1Range").GetComponent<TMP_Text>();
        System.String rangeType;
        if (currentChosenWeapon.range < 250) // this is a melee weapon TODO: change this later
        {
            rangeType = "Melee";
        }
        else
        {
            rangeType = "Ranged";
        }
        weaponRange.text = "Range: " + currentChosenWeapon.range.ToString() + " (" + rangeType + ")";
        // Get weapon knockback and assign it to Att1Knockback object
        TMP_Text weaponKnockback = inventoryWeaponDetails[0].transform.Find("Att1Knockback").GetComponent<TMP_Text>();
        weaponKnockback.text = "Knockback: " + currentChosenWeapon.knockback.ToString();
        // Get weapon lifesteal and assign it to Att1LifeSteal object
        TMP_Text weaponLifeSteal = inventoryWeaponDetails[0].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>();
        weaponLifeSteal.text = "Lifesteal: " + currentChosenWeapon.lifeSteal.ToString() + "%";
        // Get weapon critical and assign it to Att1Critical object
        TMP_Text weaponCritical = inventoryWeaponDetails[0].transform.Find("Att1Critical").GetComponent<TMP_Text>();
        weaponCritical.text = "Critical: " + currentChosenWeapon.criticalChance.ToString() + "%";
        // Get weapon special and assign it to Att1Discription object
        TMP_Text weaponSpecial = inventoryWeaponDetails[0].transform.Find("Att1Discription").GetComponent<TMP_Text>();
        weaponSpecial.text = currentChosenWeapon.weaponSpecialSkill;
        // Get weapon price and assign it to Price object
        TMP_Text weaponPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        weaponPrice.text = "Sell    + " + Math.Ceiling(currentChosenWeapon.price/2);
    }

    public void callweaponDetails2()
    {
        if (inventoryWeaponDetails[1].activeSelf)
        {
            inventoryWeaponDetails[1].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryWeaponsBgd[1].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryWeaponDetails.Length; i++)
        {
            if (i == 1)
            {
                inventoryWeaponDetails[i].SetActive(true);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryWeaponDetails[i].SetActive(false);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.weapons[1] == null)
        {
            inventoryWeaponDetails[1].transform.Find("Att1Dmg").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[1].transform.Find("Att1Cooldown").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[1].transform.Find("Att1Range").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[1].transform.Find("Att1Knockback").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[1].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[1].transform.Find("Att1Critical").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[1].transform.Find("Att1Discription").GetComponent<TMP_Text>().text = "";

            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }
        currentChosenWeapon = player.weapons[1];
        currentChosenItem = null;

        // Get weapon details and assign it
        // Get weapon damage and assign it to Att1Dmg object
        TMP_Text weaponDamage = inventoryWeaponDetails[1].transform.Find("Att1Dmg").GetComponent<TMP_Text>();
        weaponDamage.text = "ATTACK DAMAGE: " + currentChosenWeapon.damage.ToString();
        // Get weapon cooldown and assign it to Att1Cooldown object
        TMP_Text weaponCooldown = inventoryWeaponDetails[1].transform.Find("Att1Cooldown").GetComponent<TMP_Text>();
        weaponCooldown.text = "Cooldown: " + currentChosenWeapon.cooldown.ToString() + " s";
        // Get weapon range and assign it to Att1Range object
        TMP_Text weaponRange = inventoryWeaponDetails[1].transform.Find("Att1Range").GetComponent<TMP_Text>();
        System.String rangeType;
        if (currentChosenWeapon.range < 250) // this is a melee weapon TODO: change this later
        {
            rangeType = "Melee";
        }
        else
        {
            rangeType = "Ranged";
        }
        weaponRange.text = "Range: " + currentChosenWeapon.range.ToString() + " (" + rangeType + ")";
        // Get weapon knockback and assign it to Att1Knockback object
        TMP_Text weaponKnockback = inventoryWeaponDetails[1].transform.Find("Att1Knockback").GetComponent<TMP_Text>();
        weaponKnockback.text = "Knockback: " + currentChosenWeapon.knockback.ToString();
        // Get weapon lifesteal and assign it to Att1LifeSteal object
        TMP_Text weaponLifeSteal = inventoryWeaponDetails[1].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>();
        weaponLifeSteal.text = "Lifesteal: " + currentChosenWeapon.lifeSteal.ToString() + "%";
        // Get weapon critical and assign it to Att1Critical object
        TMP_Text weaponCritical = inventoryWeaponDetails[1].transform.Find("Att1Critical").GetComponent<TMP_Text>();
        weaponCritical.text = "Critical: " + currentChosenWeapon.criticalChance.ToString() + "%";
        // Get weapon special and assign it to Att1Discription object
        TMP_Text weaponSpecial = inventoryWeaponDetails[1].transform.Find("Att1Discription").GetComponent<TMP_Text>();
        weaponSpecial.text = currentChosenWeapon.weaponSpecialSkill;
        // Get weapon price and assign it to Price object
        TMP_Text weaponPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        weaponPrice.text = "Sell    + " + Math.Ceiling(currentChosenWeapon.price / 2);
    }

    public void callweaponDetails3()
    {
        if (inventoryWeaponDetails[2].activeSelf)
        {
            inventoryWeaponDetails[2].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryWeaponsBgd[2].GetComponent<Image>().color = Color.white;
            return;
        }
        for (int i = 0; i < inventoryWeaponDetails.Length; i++)
        {
            if (i == 2)
            {
                inventoryWeaponDetails[i].SetActive(true);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryWeaponDetails[i].SetActive(false);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.weapons[2] == null)
        {
            inventoryWeaponDetails[2].transform.Find("Att1Dmg").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[2].transform.Find("Att1Cooldown").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[2].transform.Find("Att1Range").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[2].transform.Find("Att1Knockback").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[2].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[2].transform.Find("Att1Critical").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[2].transform.Find("Att1Discription").GetComponent<TMP_Text>().text = "";

            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }
        currentChosenWeapon = player.weapons[2];
        currentChosenItem = null;

        // Get weapon details and assign it
        // Get weapon damage and assign it to Att1Dmg object
        TMP_Text weaponDamage = inventoryWeaponDetails[2].transform.Find("Att1Dmg").GetComponent<TMP_Text>();
        weaponDamage.text = "ATTACK DAMAGE: " + currentChosenWeapon.damage.ToString();
        // Get weapon cooldown and assign it to Att1Cooldown object
        TMP_Text weaponCooldown = inventoryWeaponDetails[2].transform.Find("Att1Cooldown").GetComponent<TMP_Text>();
        weaponCooldown.text = "Cooldown: " + currentChosenWeapon.cooldown.ToString() + " s";
        // Get weapon range and assign it to Att1Range object
        TMP_Text weaponRange = inventoryWeaponDetails[2].transform.Find("Att1Range").GetComponent<TMP_Text>();
        System.String rangeType;
        if (currentChosenWeapon.range < 250) // this is a melee weapon TODO: change this later
        {
            rangeType = "Melee";
        }
        else
        {
            rangeType = "Ranged";
        }
        weaponRange.text = "Range: " + currentChosenWeapon.range.ToString() + " (" + rangeType + ")";
        // Get weapon knockback and assign it to Att1Knockback object
        TMP_Text weaponKnockback = inventoryWeaponDetails[2].transform.Find("Att1Knockback").GetComponent<TMP_Text>();
        weaponKnockback.text = "Knockback: " + currentChosenWeapon.knockback.ToString();
        // Get weapon lifesteal and assign it to Att1LifeSteal object
        TMP_Text weaponLifeSteal = inventoryWeaponDetails[2].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>();
        weaponLifeSteal.text = "Lifesteal: " + currentChosenWeapon.lifeSteal.ToString() + "%";
        // Get weapon critical and assign it to Att1Critical object
        TMP_Text weaponCritical = inventoryWeaponDetails[2].transform.Find("Att1Critical").GetComponent<TMP_Text>();
        weaponCritical.text = "Critical: " + currentChosenWeapon.criticalChance.ToString() + "%";
        // Get weapon special and assign it to Att1Discription object
        TMP_Text weaponSpecial = inventoryWeaponDetails[2].transform.Find("Att1Discription").GetComponent<TMP_Text>();
        weaponSpecial.text = currentChosenWeapon.weaponSpecialSkill;
        // Get weapon price and assign it to Price object
        TMP_Text weaponPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        weaponPrice.text = "Sell    + " + Math.Ceiling(currentChosenWeapon.price / 2);
    }

    public void callweaponDetails4()
    {
        if (inventoryWeaponDetails[3].activeSelf)
        {
            inventoryWeaponDetails[3].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryWeaponsBgd[3].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryWeaponDetails.Length; i++)
        {
            if (i == 3)
            {
                inventoryWeaponDetails[i].SetActive(true);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryWeaponDetails[i].SetActive(false);
                inventoryWeaponsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.weapons[3] == null)
        {
            inventoryWeaponDetails[3].transform.Find("Att1Dmg").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[3].transform.Find("Att1Cooldown").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[3].transform.Find("Att1Range").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[3].transform.Find("Att1Knockback").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[3].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[3].transform.Find("Att1Critical").GetComponent<TMP_Text>().text = "";

            inventoryWeaponDetails[3].transform.Find("Att1Discription").GetComponent<TMP_Text>().text = "";

            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }
        currentChosenWeapon = player.weapons[3];
        currentChosenItem = null;

        // Get weapon details and assign it
        // Get weapon damage and assign it to Att1Dmg object
        TMP_Text weaponDamage = inventoryWeaponDetails[3].transform.Find("Att1Dmg").GetComponent<TMP_Text>();
        weaponDamage.text = "ATTACK DAMAGE: " + currentChosenWeapon.damage.ToString();
        // Get weapon cooldown and assign it to Att1Cooldown object
        TMP_Text weaponCooldown = inventoryWeaponDetails[3].transform.Find("Att1Cooldown").GetComponent<TMP_Text>();
        weaponCooldown.text = "Cooldown: " + currentChosenWeapon.cooldown.ToString() + " s";
        // Get weapon range and assign it to Att1Range object
        TMP_Text weaponRange = inventoryWeaponDetails[3].transform.Find("Att1Range").GetComponent<TMP_Text>();
        System.String rangeType;
        if (currentChosenWeapon.range < 250) // this is a melee weapon TODO: change this later
        {
            rangeType = "Melee";
        }
        else
        {
            rangeType = "Ranged";
        }
        weaponRange.text = "Range: " + currentChosenWeapon.range.ToString() + " (" + rangeType + ")";
        // Get weapon knockback and assign it to Att1Knockback object
        TMP_Text weaponKnockback = inventoryWeaponDetails[3].transform.Find("Att1Knockback").GetComponent<TMP_Text>();
        weaponKnockback.text = "Knockback: " + currentChosenWeapon.knockback.ToString();
        // Get weapon lifesteal and assign it to Att1LifeSteal object
        TMP_Text weaponLifeSteal = inventoryWeaponDetails[3].transform.Find("Att1LifeSteal").GetComponent<TMP_Text>();
        weaponLifeSteal.text = "Lifesteal: " + currentChosenWeapon.lifeSteal.ToString() + "%";
        // Get weapon critical and assign it to Att1Critical object
        TMP_Text weaponCritical = inventoryWeaponDetails[3].transform.Find("Att1Critical").GetComponent<TMP_Text>();
        weaponCritical.text = "Critical: " + currentChosenWeapon.criticalChance.ToString() + "%";
        // Get weapon special and assign it to Att1Discription object
        TMP_Text weaponSpecial = inventoryWeaponDetails[3].transform.Find("Att1Discription").GetComponent<TMP_Text>();
        weaponSpecial.text = currentChosenWeapon.weaponSpecialSkill;
        // Get weapon price and assign it to Price object
        TMP_Text weaponPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        weaponPrice.text = "Sell    + " + Math.Ceiling(currentChosenWeapon.price / 2);
    }

    public void callitemDetails1()
    {
        int num = 0;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails2()
    {
        int num = 1;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails3()
    {
        int num = 2;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails4()
    {
        int num = 3;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails5()
    {
        int num = 4;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails6()
    {
        int num = 5;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails7()
    {
        int num = 6;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails8()
    {
        int num = 7;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails9()
    {
        int num = 8;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails10()
    {
        int num = 9;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails11()
    {
        int num = 10;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails12()
    {
        int num = 11;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails13()
    {
        int num = 12;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails14()
    {
        int num = 13;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }

    public void callitemDetails15()
    {
        int num = 14;
        if (inventoryItemDetails[num].activeSelf)
        {
            inventoryItemDetails[num].SetActive(false);
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            currentChosenWeapon = null;
            currentChosenItem = null;
            inventoryItemsBgd[num].GetComponent<Image>().color = Color.white;
            return;
        }

        for (int i = 0; i < inventoryItemDetails.Length; i++)
        {
            if (i == num)
            {
                inventoryItemDetails[i].SetActive(true);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.red;
            }
            else
            {
                inventoryItemDetails[i].SetActive(false);
                inventoryItemsBgd[i].GetComponent<Image>().color = Color.white;
            }
        }

        if (player.items[num] == null)
        {
            inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>().text = "";
            inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>().text = "";
            sellButton.transform.Find("Price").GetComponent<TMP_Text>().text = "Sell";
            return;
        }

        currentChosenItem = player.items[num];
        currentChosenWeapon = null;

        string[] details = new string[6];
        // Get item details and assign it
        bool hpAssigned = false;
        bool damageAssigned = false;
        bool speedAssigned = false;
        bool attackSpeedAssigned = false;
        bool knockbackAssigned = false;
        bool rangeAssigned = false;
        bool critChanceAssigned = false;
        bool critDamageAssigned = false;
        bool lifeStealAssigned = false;
        for (int i = 0; i < details.Length; i++)
        {
            if (currentChosenItem.hp != 0 && !hpAssigned)
            {
                details[i] = "+ " + currentChosenItem.hp.ToString() + " max hp";
                hpAssigned = true;
            }
            else if (currentChosenItem.damage != 0 && !damageAssigned)
            {
                details[i] = "+ " + currentChosenItem.damage.ToString() + " attack damage";
                damageAssigned = true;
            }
            else if (currentChosenItem.speed != 0 && !speedAssigned)
            {
                details[i] = "+ " + currentChosenItem.speed.ToString() + " move speed";
                speedAssigned = true;
            }
            else if (currentChosenItem.attackSpeed != 0 && !attackSpeedAssigned)
            {
                details[i] = "+ " + currentChosenItem.attackSpeed.ToString() + " attack speed";
                attackSpeedAssigned = true;
            }
            else if (currentChosenItem.knockback != 0 && !knockbackAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + " knockback";
                knockbackAssigned = true;
            }
            else if (currentChosenItem.range != 0 && !rangeAssigned)
            {
                details[i] = "+ " + currentChosenItem.range.ToString() + " range";
                rangeAssigned = true;
            }
            else if (currentChosenItem.critChance != 0 && !critChanceAssigned)
            {
                details[i] = "+ " + currentChosenItem.critChance.ToString() + "% critical chance";
                critChanceAssigned = true;
            }
            else if (currentChosenItem.critDamage != 0 && !critDamageAssigned)
            {
                details[i] = "+ " + currentChosenItem.critDamage.ToString() + "% critical damage";
                critDamageAssigned = true;
            }
            else if (currentChosenItem.lifeSteal != 0 && !lifeStealAssigned)
            {
                details[i] = "+ " + currentChosenItem.lifeSteal.ToString() + "% lifesteal";
                lifeStealAssigned = true;
            }
        }
        // Get item details and assign it to ItemDetails object
        TMP_Text itemDetail1 = inventoryItemDetails[num].transform.Find("ItemDetail1").GetComponent<TMP_Text>();
        itemDetail1.text = details[0];
        TMP_Text itemDetail2 = inventoryItemDetails[num].transform.Find("ItemDetail2").GetComponent<TMP_Text>();
        itemDetail2.text = details[1];
        TMP_Text itemDetail3 = inventoryItemDetails[num].transform.Find("ItemDetail3").GetComponent<TMP_Text>();
        itemDetail3.text = details[2];
        TMP_Text itemDetail4 = inventoryItemDetails[num].transform.Find("ItemDetail4").GetComponent<TMP_Text>();
        itemDetail4.text = details[3];
        TMP_Text itemDetail5 = inventoryItemDetails[num].transform.Find("ItemDetail5").GetComponent<TMP_Text>();
        itemDetail5.text = details[4];
        TMP_Text itemDetail6 = inventoryItemDetails[num].transform.Find("ItemDetail6").GetComponent<TMP_Text>();
        itemDetail6.text = details[5];

        // Get weapon price and assign it to Price object
        TMP_Text itemPrice = sellButton.transform.Find("Price").GetComponent<TMP_Text>();
        itemPrice.text = "Sell    + " + Math.Ceiling(currentChosenItem.price / 2);
    }
    // Load all items
    private void loadItems()
    {
        // load all items
        items = AssetLoader.LoadAllAssetsOfType<Item>("Assets/ScriptableObjects/Items");
        foreach (Item item in items)
        {
            Debug.Log("loaded: " + item.name);
        }
    }

    // Load all weapons
    private void loadWeapons()
    {
        // load all weapons
        weapons = AssetLoader.LoadAllAssetsOfType<Weapon>("Assets/ScriptableObjects/Weapons");
        foreach (Weapon weapon in weapons)
        {
            Debug.Log("loaded: " + weapon.name);
        }
    }

    private bool consumeGold(float gold)
    {
        // If not enought money
        if (player.gold < gold)
        {
            Debug.Log("Not enough gold");
            return false;
        }
        else player.gold -= gold;
        return true;
    }

    private void nextLevel()
    {
        if (gameManager.tutorial == 1 && gameManager.currentRound == 2)
        {
            shopTutorial.SetActive(false);
        }

        gameManager.nextRound += 1;
        gameManager.isGameEnd = false;
        gameManager.spawnManager.isSpawning = true;
        gameManager.spawnManager.gameDuration = 20;
        gameManager.levelUpScreen.SetActive(false);
        gameManager.UpdateEnemy();
        gameManager.InitGame();
        weaponController.StartFiring();
        weaponController.UpdateSprite();
    }

    private void equipObject1()
    {
        // equip weapon
        if (currentWeapon1 != null)
        {
            for (int i = 0; i < player.weapons.Length; i++)
            {
                if (player.weapons[i] == null)
                {
                    if (consumeGold(currentWeapon1.price))
                    {
                        index_for_use = i;
                        goldReductionAnime(currentWeapon1.price);
                        weaponCard1.GetComponent<Animator>().SetTrigger("clicked");
                        //Debug.Log(currentWeapon1.GetNonZeroFields().Length);

                        //foreach (var something in currentWeapon1.GetNonZeroFields())
                        //{
                        //    Debug.Log(something);
                        //}

                        // player.weapons[i] = currentWeapon1;
                        Debug.Log("equipped " + currentWeapon1.name);
                    }
                    break;
                }
                // full inventory
                else if (i == player.weapons.Length - 1)
                {
                    Debug.Log("Inventory is full");
                    // Animation
                }
            }
        }
        // equip item
        else
        {
            for (int i = 0; i < player.items.Length; i++)
            {
                if (player.items[i] == null)
                {
                    if (consumeGold(currentItem1.price))
                    {
                        index_for_use = i;
                        goldReductionAnime(currentItem1.price);
                        notifyAllAnimators(currentItem1.GetNonZeroFields());
                        allAnimatorsTrigger(currentItem1.GetNonZeroFields());
                        itemCard1.GetComponent<Animator>().SetTrigger("clicked");
                        //Debug.Log(currentItem1.GetNonZeroFields().Length);

                        //foreach (var something in currentItem1.GetNonZeroFields())
                        //{
                        //    Debug.Log(something);
                        //}

                        //player.items[i] = currentItem1;
                        Debug.Log("equipped " + currentItem1.name);
                        player.maxHp += currentItem1.hp;
                        player.moveSpeed += currentItem1.speed;
                        player.playerAttack += currentItem1.damage;
                        player.attackSpeed += currentItem1.attackSpeed;
                        player.lifeSteal += currentItem1.lifeSteal;
                        player.knockBack += currentItem1.knockback;
                        player.range += currentItem1.range;
                        player.critical += currentItem1.critChance;
                        player.criticalDamage += currentItem1.critDamage;
                    }
                    break;
                }
            }
        }
        loadPlayerStats();
        initialSetupDetails();
    }

    private void equipObject2()
    {
        // equip weapon
        if (currentWeapon2 != null)
        {
            for (int i = 0; i < player.weapons.Length; i++)
            {
                if (player.weapons[i] == null)
                {
                    if (consumeGold(currentWeapon2.price))
                    {
                        index_for_use = i;
                        goldReductionAnime(currentWeapon2.price);
                        weaponCard2.GetComponent<Animator>().SetTrigger("clicked");
                        //player.weapons[i] = currentWeapon2;
                        Debug.Log("equipped " + currentWeapon2.name);
                    }
                    break;
                }
            }
        }
        // equip item
        else
        {
            for (int i = 0; i < player.items.Length; i++)
            {
                if (player.items[i] == null)
                {
                    if (consumeGold(currentItem2.price))
                    {
                        index_for_use = i;
                        goldReductionAnime(currentItem2.price);
                        notifyAllAnimators(currentItem2.GetNonZeroFields());
                        allAnimatorsTrigger(currentItem2.GetNonZeroFields());
                        itemCard2.GetComponent<Animator>().SetTrigger("clicked");
                        //player.items[i] = currentItem2;
                        Debug.Log("equipped " + currentItem2.name);
                        player.maxHp += currentItem2.hp;
                        player.moveSpeed += currentItem2.speed;
                        player.playerAttack += currentItem2.damage;
                        player.attackSpeed += currentItem2.attackSpeed;
                        player.lifeSteal += currentItem2.lifeSteal;
                        player.knockBack += currentItem2.knockback;
                        player.range += currentItem2.range;
                        player.critical += currentItem2.critChance;
                        player.criticalDamage += currentItem2.critDamage;
                    }
                    break;
                }
            }
        }
        loadPlayerStats();
        initialSetupDetails();
    }

    private void equipObject3()
    {
        // equip weapon
        if (currentWeapon3 != null)
        {
            for (int i = 0; i < player.weapons.Length; i++)
            {
                if (player.weapons[i] == null)
                {
                    if (consumeGold(currentWeapon3.price))
                    {
                        index_for_use = i;
                        goldReductionAnime(currentWeapon3.price);
                        weaponCard3.GetComponent<Animator>().SetTrigger("clicked");
                        //player.weapons[i] = currentWeapon3;
                        Debug.Log("equipped " + currentWeapon3.name);
                    }
                    break;
                }
            }
        }
        // equip item
        else
        {
            for (int i = 0; i < player.items.Length; i++)
            {
                if (player.items[i] == null)
                {
                    if (consumeGold(currentItem3.price))
                    {
                        index_for_use = i;
                        goldReductionAnime(currentItem3.price);
                        notifyAllAnimators(currentItem3.GetNonZeroFields());
                        allAnimatorsTrigger(currentItem3.GetNonZeroFields());
                        itemCard3.GetComponent<Animator>().SetTrigger("clicked");
                        //player.items[i] = currentItem3;
                        Debug.Log("equipped " + currentItem3.name);
                        player.maxHp += currentItem3.hp;
                        player.moveSpeed += currentItem3.speed;
                        player.playerAttack += currentItem3.damage;
                        player.attackSpeed += currentItem3.attackSpeed;
                        player.lifeSteal += currentItem3.lifeSteal;
                        player.knockBack += currentItem3.knockback;
                        player.range += currentItem3.range;
                        player.critical += currentItem3.critChance;
                        player.criticalDamage += currentItem3.critDamage;
                    }
                    break;
                }
            }
        }
        loadPlayerStats();
        initialSetupDetails();
    }

    public void AddedGameObject(GameObject card,int index)
    {
        Debug.Log(weaponController.currentWeapons.Length);
        if (card.name.Contains("Weapon") && card.name.Contains("1"))
        {
            player.weapons[index] = currentWeapon1;
            weaponController.currentWeapons[index] = currentWeapon1;
        }
        else if (card.name.Contains("Weapon") && card.name.Contains("2"))
        {
            player.weapons[index] = currentWeapon2;
            weaponController.currentWeapons[index] = currentWeapon2;
        }
        else if (card.name.Contains("Weapon") && card.name.Contains("3"))
        {
            player.weapons[index] = currentWeapon3;
            weaponController.currentWeapons[index] = currentWeapon3;
        }
        else if (card.name.Contains("Item") && card.name.Contains("1"))
        {
            player.items[index] = currentItem1;
        }
        else if (card.name.Contains("Item") && card.name.Contains("2"))
        {
            player.items[index] = currentItem2;
        }
        else if (card.name.Contains("Item") && card.name.Contains("3"))
        {
            player.items[index] = currentItem3;
        }
    }

    private void randomCardType()
    {
        for (int i = 0; i < cardType.Length; i++)
        {
            cardType[i] = UnityEngine.Random.Range(0, 2);
        }
    }

    private void assignToCards()
    {
        if (currentWeapon1 != null)
        {
            // Get weapon image and assign it to WeaponIcon object
            Image weaponImage = weaponCard1.transform.Find("WeaponIcon").GetComponent<Image>();
            weaponImage.sprite = currentWeapon1.weaponSprite;
            // Get weapon name and assign it to WeaponName object
            TMP_Text weaponName = weaponCard1.transform.Find("WeaponName").GetComponent<TMP_Text>();
            weaponName.text = currentWeapon1.name;
            // Get weapon rarity and assign it to WeaponRarity object
            Image weaponRarity = weaponCard1.transform.Find("WeaponRarity").GetComponent<Image>();
            if (currentWeapon1.rarity == Rarity.Normal)
            {
                weaponRarity.sprite = normalSprite;
            }
            else if (currentWeapon1.rarity == Rarity.Rare)
            {
                weaponRarity.sprite = rareSprite;
            }
            else if (currentWeapon1.rarity == Rarity.Epic)
            {
                weaponRarity.sprite = epicSprite;
            }
            else
            {
                weaponRarity.sprite = legendarySprite;
            }

            // Get weapon details and assign it
            // Get weapon damage and assign it to Att1Dmg object
            TMP_Text weaponDamage = weaponCard1.transform.Find("WeaponDetails").Find("Att1Dmg").GetComponent<TMP_Text>();
            weaponDamage.text = "ATTACK DAMAGE: " + currentWeapon1.damage.ToString();
            // Get weapon cooldown and assign it to Att1Cooldown object
            TMP_Text weaponCooldown = weaponCard1.transform.Find("WeaponDetails").Find("Att1Cooldown").GetComponent<TMP_Text>();
            weaponCooldown.text = "Cooldown: " + currentWeapon1.cooldown.ToString() + " s";
            // Get weapon range and assign it to Att1Range object
            TMP_Text weaponRange = weaponCard1.transform.Find("WeaponDetails").Find("Att1Range").GetComponent<TMP_Text>();
            System.String rangeType;
            if (currentWeapon1.range < 250) // this is a melee weapon TODO: change this later
            {
                rangeType = "Melee";
            }
            else
            {
                rangeType = "Ranged";
            }
            weaponRange.text = "Range: " + currentWeapon1.range.ToString() + " (" + rangeType + ")";
            // Get weapon knockback and assign it to Att1Knockback object
            TMP_Text weaponKnockback = weaponCard1.transform.Find("WeaponDetails").Find("Att1Knockback").GetComponent<TMP_Text>();
            weaponKnockback.text = "Knockback: " + currentWeapon1.knockback.ToString();
            // Get weapon lifesteal and assign it to Att1LifeSteal object
            TMP_Text weaponLifeSteal = weaponCard1.transform.Find("WeaponDetails").Find("Att1LifeSteal").GetComponent<TMP_Text>();
            weaponLifeSteal.text = "Lifesteal: " + currentWeapon1.lifeSteal.ToString() + "%";
            // Get weapon critical and assign it to Att1Critical object
            TMP_Text weaponCritical = weaponCard1.transform.Find("WeaponDetails").Find("Att1Critical").GetComponent<TMP_Text>();
            weaponCritical.text = "Critical: " + currentWeapon1.criticalChance.ToString() + "%";
            // Get weapon special and assign it to Att1Discription object
            TMP_Text weaponSpecial = weaponCard1.transform.Find("WeaponDetails").Find("Att1Discription").GetComponent<TMP_Text>();
            weaponSpecial.text = currentWeapon1.weaponSpecialSkill;
            // Get weapon price and assign it to Price object
            TMP_Text weaponPrice = weaponCard1.transform.Find("WeaponBtt").Find("Price").GetComponent<TMP_Text>();
            weaponPrice.text = "Select    - " + currentWeapon1.price.ToString();
        }
        else
        {
            // item
            // Get item image and assign it to ItemIcon object
            Image itemImage = itemCard1.transform.Find("ItemIcon").GetComponent<Image>();
            itemImage.sprite = currentItem1.itemSprite;
            // Get item name and assign it to ItemName object
            TMP_Text itemName = itemCard1.transform.Find("ItemName").GetComponent<TMP_Text>();
            itemName.text = currentItem1.name;
            // Get item rarity and assign it to ItemRarity object
            Image itemRarity = itemCard1.transform.Find("ItemRarity").GetComponent<Image>();
            if (currentItem1.rarity == Rarity.Normal)
            {
                itemRarity.sprite = normalSprite;
            }
            else if (currentItem1.rarity == Rarity.Rare)
            {
                itemRarity.sprite = rareSprite;
            }
            else if (currentItem1.rarity == Rarity.Epic)
            {
                itemRarity.sprite = epicSprite;
            }
            else
            {
                itemRarity.sprite = legendarySprite;
            }

            string[] details = new string[6];
            // Get item details and assign it
            bool hpAssigned = false;
            bool damageAssigned = false;
            bool speedAssigned = false;
            bool attackSpeedAssigned = false;
            bool knockbackAssigned = false;
            bool rangeAssigned = false;
            bool critChanceAssigned = false;
            bool critDamageAssigned = false;
            bool lifeStealAssigned = false;
            for (int i = 0; i < details.Length; i++)
            {
                if (currentItem1.hp != 0 && !hpAssigned)
                {
                    details[i] = "+ " + currentItem1.hp.ToString() + " max hp";
                    hpAssigned = true;
                }
                else if (currentItem1.damage != 0 && !damageAssigned)
                {
                    details[i] = "+ " + currentItem1.damage.ToString() + " attack damage";
                    damageAssigned = true;
                }
                else if (currentItem1.speed != 0 && !speedAssigned)
                {
                    details[i] = "+ " + currentItem1.speed.ToString() + " move speed";
                    speedAssigned = true;
                }
                else if (currentItem1.attackSpeed != 0 && !attackSpeedAssigned)
                {
                    details[i] = "+ " + currentItem1.attackSpeed.ToString() + " attack speed";
                    attackSpeedAssigned = true;
                }
                else if (currentItem1.knockback != 0 && !knockbackAssigned)
                {
                    details[i] = "+ " + currentItem1.knockback.ToString() + " knockback";
                    knockbackAssigned = true;
                }
                else if (currentItem1.range != 0 && !rangeAssigned)
                {
                    details[i] = "+ " + currentItem1.range.ToString() + " range";
                    rangeAssigned = true;
                }
                else if (currentItem1.critChance != 0 && !critChanceAssigned)
                {
                    details[i] = "+ " + currentItem1.critChance.ToString() + "% critical chance";
                    critChanceAssigned = true;
                }
                else if (currentItem1.critDamage != 0 && !critDamageAssigned)
                {
                    details[i] = "+ " + currentItem1.critDamage.ToString() + "% critical damage";
                    critDamageAssigned = true;
                }
                else if (currentItem1.lifeSteal != 0 && !lifeStealAssigned)
                {
                    details[i] = "+ " + currentItem1.lifeSteal.ToString() + "% lifesteal";
                    lifeStealAssigned = true;
                }
            }
            // Get item details and assign it to ItemDetails object
            TMP_Text itemDetail1 = itemCard1.transform.Find("ItemDetails").Find("ItemDetail1").GetComponent<TMP_Text>();
            itemDetail1.text = details[0];
            TMP_Text itemDetail2 = itemCard1.transform.Find("ItemDetails").Find("ItemDetail2").GetComponent<TMP_Text>();
            itemDetail2.text = details[1];
            TMP_Text itemDetail3 = itemCard1.transform.Find("ItemDetails").Find("ItemDetail3").GetComponent<TMP_Text>();
            itemDetail3.text = details[2];
            TMP_Text itemDetail4 = itemCard1.transform.Find("ItemDetails").Find("ItemDetail4").GetComponent<TMP_Text>();
            itemDetail4.text = details[3];
            TMP_Text itemDetail5 = itemCard1.transform.Find("ItemDetails").Find("ItemDetail5").GetComponent<TMP_Text>();
            itemDetail5.text = details[4];
            TMP_Text itemDetail6 = itemCard1.transform.Find("ItemDetails").Find("ItemDetail6").GetComponent<TMP_Text>();
            itemDetail6.text = details[5];

            // Get item price and assign it to Price object
            TMP_Text itemPrice = itemCard1.transform.Find("ItemBtt").Find("Price").GetComponent<TMP_Text>();
            itemPrice.text = "Select    - " + currentItem1.price.ToString();
        }

        if (currentWeapon2 != null)
        {
            // Get weapon image and assign it to WeaponIcon object
            Image weaponImage = weaponCard2.transform.Find("WeaponIcon").GetComponent<Image>();
            weaponImage.sprite = currentWeapon2.weaponSprite;
            // Get weapon name and assign it to WeaponName object
            TMP_Text weaponName = weaponCard2.transform.Find("WeaponName").GetComponent<TMP_Text>();
            weaponName.text = currentWeapon2.name;
            // Get weapon rarity and assign it to WeaponRarity object
            Image weaponRarity = weaponCard2.transform.Find("WeaponRarity").GetComponent<Image>();
            if (currentWeapon2.rarity == Rarity.Normal)
            {
                weaponRarity.sprite = normalSprite;
            }
            else if (currentWeapon2.rarity == Rarity.Rare)
            {
                weaponRarity.sprite = rareSprite;
            }
            else if (currentWeapon2.rarity == Rarity.Epic)
            {
                weaponRarity.sprite = epicSprite;
            }
            else
            {
                weaponRarity.sprite = legendarySprite;
            }

            // Get weapon details and assign it
            // Get weapon damage and assign it to Att1Dmg object
            TMP_Text weaponDamage = weaponCard2.transform.Find("WeaponDetails").Find("Att1Dmg").GetComponent<TMP_Text>();
            weaponDamage.text = "ATTACK DAMAGE: " + currentWeapon2.damage.ToString();
            // Get weapon cooldown and assign it to Att1Cooldown object
            TMP_Text weaponCooldown = weaponCard2.transform.Find("WeaponDetails").Find("Att1Cooldown").GetComponent<TMP_Text>();
            weaponCooldown.text = "Cooldown: " + currentWeapon2.cooldown.ToString() + " s";
            // Get weapon range and assign it to Att1Range object
            TMP_Text weaponRange = weaponCard2.transform.Find("WeaponDetails").Find("Att1Range").GetComponent<TMP_Text>();
            System.String rangeType;
            if (currentWeapon2.range < 250) // this is a melee weapon TODO: change this later
            {
                rangeType = "Melee";
            }
            else
            {
                rangeType = "Ranged";
            }
            weaponRange.text = "Range: " + currentWeapon2.range.ToString() + " (" + rangeType + ")";
            // Get weapon knockback and assign it to Att1Knockback object
            TMP_Text weaponKnockback = weaponCard2.transform.Find("WeaponDetails").Find("Att1Knockback").GetComponent<TMP_Text>();
            weaponKnockback.text = "Knockback: " + currentWeapon2.knockback.ToString();
            // Get weapon lifesteal and assign it to Att1LifeSteal object
            TMP_Text weaponLifeSteal = weaponCard2.transform.Find("WeaponDetails").Find("Att1LifeSteal").GetComponent<TMP_Text>();
            weaponLifeSteal.text = "Lifesteal: " + currentWeapon2.lifeSteal.ToString() + "%";
            // Get weapon critical and assign it to Att1Critical object
            TMP_Text weaponCritical = weaponCard2.transform.Find("WeaponDetails").Find("Att1Critical").GetComponent<TMP_Text>();
            weaponCritical.text = "Critical: " + currentWeapon2.criticalChance.ToString() + "%";
            // Get weapon special and assign it to Att1Discription object
            TMP_Text weaponSpecial = weaponCard2.transform.Find("WeaponDetails").Find("Att1Discription").GetComponent<TMP_Text>();
            weaponSpecial.text = currentWeapon2.weaponSpecialSkill;
            // Get weapon price and assign it to Price object
            TMP_Text weaponPrice = weaponCard2.transform.Find("WeaponBtt").Find("Price").GetComponent<TMP_Text>();
            weaponPrice.text = "Select    - " + currentWeapon2.price.ToString();
        }
        else
        {
            // item
            // Get item image and assign it to ItemIcon object
            Image itemImage = itemCard2.transform.Find("ItemIcon").GetComponent<Image>();
            itemImage.sprite = currentItem2.itemSprite;
            // Get item name and assign it to ItemName object
            TMP_Text itemName = itemCard2.transform.Find("ItemName").GetComponent<TMP_Text>();
            itemName.text = currentItem2.name;
            // Get item rarity and assign it to ItemRarity object
            Image itemRarity = itemCard2.transform.Find("ItemRarity").GetComponent<Image>();
            if (currentItem2.rarity == Rarity.Normal)
            {
                itemRarity.sprite = normalSprite;
            }
            else if (currentItem2.rarity == Rarity.Rare)
            {
                itemRarity.sprite = rareSprite;
            }
            else if (currentItem2.rarity == Rarity.Epic)
            {
                itemRarity.sprite = epicSprite;
            }
            else
            {
                itemRarity.sprite = legendarySprite;
            }

            string[] details = new string[6];
            // Get item details and assign it
            bool hpAssigned = false;
            bool damageAssigned = false;
            bool speedAssigned = false;
            bool attackSpeedAssigned = false;
            bool knockbackAssigned = false;
            bool rangeAssigned = false;
            bool critChanceAssigned = false;
            bool critDamageAssigned = false;
            bool lifeStealAssigned = false;
            for (int i = 0; i < details.Length; i++)
            {
                if (currentItem2.hp != 0 && !hpAssigned)
                {
                    details[i] = "+ " + currentItem2.hp.ToString() + " max hp";
                    hpAssigned = true;
                }
                else if (currentItem2.damage != 0 && !damageAssigned)
                {
                    details[i] = "+ " + currentItem2.damage.ToString() + " attack damage";
                    damageAssigned = true;
                }
                else if (currentItem2.speed != 0 && !speedAssigned)
                {
                    details[i] = "+ " + currentItem2.speed.ToString() + " move speed";
                    speedAssigned = true;
                }
                else if (currentItem2.attackSpeed != 0 && !attackSpeedAssigned)
                {
                    details[i] = "+ " + currentItem2.attackSpeed.ToString() + " attack speed";
                    attackSpeedAssigned = true;
                }
                else if (currentItem2.knockback != 0 && !knockbackAssigned)
                {
                    details[i] = "+ " + currentItem2.knockback.ToString() + " knockback";
                    knockbackAssigned = true;
                }
                else if (currentItem2.range != 0 && !rangeAssigned)
                {
                    details[i] = "+ " + currentItem2.range.ToString() + " range";
                    rangeAssigned = true;
                }
                else if (currentItem2.critChance != 0 && !critChanceAssigned)
                {
                    details[i] = "+ " + currentItem2.critChance.ToString() + "% critical chance";
                    critChanceAssigned = true;
                }
                else if (currentItem2.critDamage != 0 && !critDamageAssigned)
                {
                    details[i] = "+ " + currentItem2.critDamage.ToString() + "% critical damage";
                    critDamageAssigned = true;
                }
                else if (currentItem2.lifeSteal != 0 && !lifeStealAssigned)
                {
                    details[i] = "+ " + currentItem2.lifeSteal.ToString() + "% lifesteal";
                    lifeStealAssigned = true;
                }
            }
            // Get item details and assign it to ItemDetails object
            TMP_Text itemDetail1 = itemCard2.transform.Find("ItemDetails").Find("ItemDetail1").GetComponent<TMP_Text>();
            itemDetail1.text = details[0];
            TMP_Text itemDetail2 = itemCard2.transform.Find("ItemDetails").Find("ItemDetail2").GetComponent<TMP_Text>();
            itemDetail2.text = details[1];
            TMP_Text itemDetail3 = itemCard2.transform.Find("ItemDetails").Find("ItemDetail3").GetComponent<TMP_Text>();
            itemDetail3.text = details[2];
            TMP_Text itemDetail4 = itemCard2.transform.Find("ItemDetails").Find("ItemDetail4").GetComponent<TMP_Text>();
            itemDetail4.text = details[3];
            TMP_Text itemDetail5 = itemCard2.transform.Find("ItemDetails").Find("ItemDetail5").GetComponent<TMP_Text>();
            itemDetail5.text = details[4];
            TMP_Text itemDetail6 = itemCard2.transform.Find("ItemDetails").Find("ItemDetail6").GetComponent<TMP_Text>();
            itemDetail6.text = details[5];

            // Get item price and assign it to Price object
            TMP_Text itemPrice = itemCard2.transform.Find("ItemBtt").Find("Price").GetComponent<TMP_Text>();
            itemPrice.text = "Select    - " + currentItem2.price.ToString();
        }

        if (currentWeapon3 != null)
        {
            // Get weapon image and assign it to WeaponIcon object
            Image weaponImage = weaponCard3.transform.Find("WeaponIcon").GetComponent<Image>();
            weaponImage.sprite = currentWeapon3.weaponSprite;
            // Get weapon name and assign it to WeaponName object
            TMP_Text weaponName = weaponCard3.transform.Find("WeaponName").GetComponent<TMP_Text>();
            weaponName.text = currentWeapon3.name;
            // Get weapon rarity and assign it to WeaponRarity object
            Image weaponRarity = weaponCard3.transform.Find("WeaponRarity").GetComponent<Image>();
            if (currentWeapon3.rarity == Rarity.Normal)
            {
                weaponRarity.sprite = normalSprite;
            }
            else if (currentWeapon3.rarity == Rarity.Rare)
            {
                weaponRarity.sprite = rareSprite;
            }
            else if (currentWeapon3.rarity == Rarity.Epic)
            {
                weaponRarity.sprite = epicSprite;
            }
            else
            {
                weaponRarity.sprite = legendarySprite;
            }

            // Get weapon details and assign it
            // Get weapon damage and assign it to Att1Dmg object
            TMP_Text weaponDamage = weaponCard3.transform.Find("WeaponDetails").Find("Att1Dmg").GetComponent<TMP_Text>();
            weaponDamage.text = "ATTACK DAMAGE: " + currentWeapon3.damage.ToString();
            // Get weapon cooldown and assign it to Att1Cooldown object
            TMP_Text weaponCooldown = weaponCard3.transform.Find("WeaponDetails").Find("Att1Cooldown").GetComponent<TMP_Text>();
            weaponCooldown.text = "Cooldown: " + currentWeapon3.cooldown.ToString() + " s";
            // Get weapon range and assign it to Att1Range object
            TMP_Text weaponRange = weaponCard3.transform.Find("WeaponDetails").Find("Att1Range").GetComponent<TMP_Text>();
            System.String rangeType;
            if (currentWeapon3.range < 250) // this is a melee weapon TODO: change this later
            {
                rangeType = "Melee";
            }
            else
            {
                rangeType = "Ranged";
            }
            weaponRange.text = "Range: " + currentWeapon3.range.ToString() + " (" + rangeType + ")";
            // Get weapon knockback and assign it to Att1Knockback object
            TMP_Text weaponKnockback = weaponCard3.transform.Find("WeaponDetails").Find("Att1Knockback").GetComponent<TMP_Text>();
            weaponKnockback.text = "Knockback: " + currentWeapon3.knockback.ToString();
            // Get weapon lifesteal and assign it to Att1LifeSteal object
            TMP_Text weaponLifeSteal = weaponCard3.transform.Find("WeaponDetails").Find("Att1LifeSteal").GetComponent<TMP_Text>();
            weaponLifeSteal.text = "Lifesteal: " + currentWeapon3.lifeSteal.ToString() + "%";
            // Get weapon critical and assign it to Att1Critical object
            TMP_Text weaponCritical = weaponCard3.transform.Find("WeaponDetails").Find("Att1Critical").GetComponent<TMP_Text>();
            weaponCritical.text = "Critical: " + currentWeapon3.criticalChance.ToString() + "%";
            // Get weapon special and assign it to Att1Discription object
            TMP_Text weaponSpecial = weaponCard3.transform.Find("WeaponDetails").Find("Att1Discription").GetComponent<TMP_Text>();
            weaponSpecial.text = currentWeapon3.weaponSpecialSkill;
            // Get weapon price and assign it to Price object
            TMP_Text weaponPrice = weaponCard3.transform.Find("WeaponBtt").Find("Price").GetComponent<TMP_Text>();
            weaponPrice.text = "Select    - " + currentWeapon3.price.ToString();
        }
        else
        {
            // item
            // Get item image and assign it to ItemIcon object
            Image itemImage = itemCard3.transform.Find("ItemIcon").GetComponent<Image>();
            itemImage.sprite = currentItem3.itemSprite;
            // Get item name and assign it to ItemName object
            TMP_Text itemName = itemCard3.transform.Find("ItemName").GetComponent<TMP_Text>();
            itemName.text = currentItem3.name;
            // Get item rarity and assign it to ItemRarity object
            Image itemRarity = itemCard3.transform.Find("ItemRarity").GetComponent<Image>();
            if (currentItem3.rarity == Rarity.Normal)
            {
                itemRarity.sprite = normalSprite;
            }
            else if (currentItem3.rarity == Rarity.Rare)
            {
                itemRarity.sprite = rareSprite;
            }
            else if (currentItem3.rarity == Rarity.Epic)
            {
                itemRarity.sprite = epicSprite;
            }
            else
            {
                itemRarity.sprite = legendarySprite;
            }

            string[] details = new string[6];
            // Get item details and assign it
            bool hpAssigned = false;
            bool damageAssigned = false;
            bool speedAssigned = false;
            bool attackSpeedAssigned = false;
            bool knockbackAssigned = false;
            bool rangeAssigned = false;
            bool critChanceAssigned = false;
            bool critDamageAssigned = false;
            bool lifeStealAssigned = false;
            for (int i = 0; i < details.Length; i++)
            {
                if (currentItem3.hp != 0 && !hpAssigned)
                {
                    details[i] = "+ " + currentItem3.hp.ToString() + " max hp";
                    hpAssigned = true;
                }
                else if (currentItem3.damage != 0 && !damageAssigned)
                {
                    details[i] = "+ " + currentItem3.damage.ToString() + " attack damage";
                    damageAssigned = true;
                }
                else if (currentItem3.speed != 0 && !speedAssigned)
                {
                    details[i] = "+ " + currentItem3.speed.ToString() + " move speed";
                    speedAssigned = true;
                }
                else if (currentItem3.attackSpeed != 0 && !attackSpeedAssigned)
                {
                    details[i] = "+ " + currentItem3.attackSpeed.ToString() + " attack speed";
                    attackSpeedAssigned = true;
                }
                else if (currentItem3.knockback != 0 && !knockbackAssigned)
                {
                    details[i] = "+ " + currentItem3.knockback.ToString() + " knockback";
                    knockbackAssigned = true;
                }
                else if (currentItem3.range != 0 && !rangeAssigned)
                {
                    details[i] = "+ " + currentItem3.range.ToString() + " range";
                    rangeAssigned = true;
                }
                else if (currentItem3.critChance != 0 && !critChanceAssigned)
                {
                    details[i] = "+ " + currentItem3.critChance.ToString() + "% critical chance";
                    critChanceAssigned = true;
                }
                else if (currentItem3.critDamage != 0 && !critDamageAssigned)
                {
                    details[i] = "+ " + currentItem3.critDamage.ToString() + "% critical damage";
                    critDamageAssigned = true;
                }
                else if (currentItem3.lifeSteal != 0 && !lifeStealAssigned)
                {
                    details[i] = "+ " + currentItem3.lifeSteal.ToString() + "% lifesteal";
                    lifeStealAssigned = true;
                }
            }
            // Get item details and assign it to ItemDetails object
            TMP_Text itemDetail1 = itemCard3.transform.Find("ItemDetails").Find("ItemDetail1").GetComponent<TMP_Text>();
            itemDetail1.text = details[0];
            TMP_Text itemDetail2 = itemCard3.transform.Find("ItemDetails").Find("ItemDetail2").GetComponent<TMP_Text>();
            itemDetail2.text = details[1];
            TMP_Text itemDetail3 = itemCard3.transform.Find("ItemDetails").Find("ItemDetail3").GetComponent<TMP_Text>();
            itemDetail3.text = details[2];
            TMP_Text itemDetail4 = itemCard3.transform.Find("ItemDetails").Find("ItemDetail4").GetComponent<TMP_Text>();
            itemDetail4.text = details[3];
            TMP_Text itemDetail5 = itemCard3.transform.Find("ItemDetails").Find("ItemDetail5").GetComponent<TMP_Text>();
            itemDetail5.text = details[4];
            TMP_Text itemDetail6 = itemCard3.transform.Find("ItemDetails").Find("ItemDetail6").GetComponent<TMP_Text>();
            itemDetail6.text = details[5];

            // Get item price and assign it to Price object
            TMP_Text itemPrice = itemCard3.transform.Find("ItemBtt").Find("Price").GetComponent<TMP_Text>();
            itemPrice.text = "Select    - " + currentItem3.price.ToString();
        }
    }

    public void refreshCards()
    {
        if (player.gold >= selectProperty.refreshCost)
        {
            Debug.Log("Refresh Cards");
            randomCardType();
            for (int i = 0; i < cardType.Length; i++)
            {
                if (cardType[i] == 0)
                {
                    // item
                    // random item
                    int randomItem = UnityEngine.Random.Range(0, items.Count);
                    // set item card
                    if (i == 0)
                    {
                        itemCard1.SetActive(true);
                        weaponCard1.SetActive(false);
                        currentItem1 = items[randomItem];
                        currentWeapon1 = null;
                    }
                    else if (i == 1)
                    {
                        itemCard2.SetActive(true);
                        weaponCard2.SetActive(false);
                        currentItem2 = items[randomItem];
                        currentWeapon2 = null;
                    }
                    else
                    {
                        itemCard3.SetActive(true);
                        weaponCard3.SetActive(false);
                        currentItem3 = items[randomItem];
                        currentWeapon3 = null;
                    }
                }
                else
                {
                    // weapon
                    // random weapon
                    int randomWeapon = UnityEngine.Random.Range(0, weapons.Count);
                    // set weapon card
                    if (i == 0)
                    {
                        weaponCard1.SetActive(true);
                        itemCard1.SetActive(false);
                        currentWeapon1 = weapons[randomWeapon];
                        currentItem1 = null;
                    }
                    else if (i == 1)
                    {
                        weaponCard2.SetActive(true);
                        itemCard2.SetActive(false);
                        currentWeapon2 = weapons[randomWeapon];
                        currentItem2 = null;
                    }
                    else
                    {
                        weaponCard3.SetActive(true);
                        itemCard3.SetActive(false);
                        currentWeapon3 = weapons[randomWeapon];
                        currentItem3 = null;
                    }
                }
            }
            assignToCards();

            goldRefreshReductionAnime();

            selectProperty.RefreshReduceGold();
            TMP_Text refreshPrice = refreshButton.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
            refreshPrice.text = "Refresh   - " + Math.Ceiling(selectProperty.refreshCost).ToString();
        }
        loadPlayerStats();
    }

    public void refreshCardsNoCost()
    {
        if (player.gold >= selectProperty.refreshCost)
        {
            Debug.Log("Refresh Cards");
            randomCardType();
            for (int i = 0; i < cardType.Length; i++)
            {
                if (cardType[i] == 0)
                {
                    // item
                    // random item
                    int randomItem = UnityEngine.Random.Range(0, items.Count);
                    // set item card
                    if (i == 0)
                    {
                        itemCard1.SetActive(true);
                        weaponCard1.SetActive(false);
                        currentItem1 = items[randomItem];
                        currentWeapon1 = null;
                    }
                    else if (i == 1)
                    {
                        itemCard2.SetActive(true);
                        weaponCard2.SetActive(false);
                        currentItem2 = items[randomItem];
                        currentWeapon2 = null;
                    }
                    else
                    {
                        itemCard3.SetActive(true);
                        weaponCard3.SetActive(false);
                        currentItem3 = items[randomItem];
                        currentWeapon3 = null;
                    }
                }
                else
                {
                    // weapon
                    // random weapon
                    int randomWeapon = UnityEngine.Random.Range(0, weapons.Count);
                    // set weapon card
                    if (i == 0)
                    {
                        weaponCard1.SetActive(true);
                        itemCard1.SetActive(false);
                        currentWeapon1 = weapons[randomWeapon];
                        currentItem1 = null;
                    }
                    else if (i == 1)
                    {
                        weaponCard2.SetActive(true);
                        itemCard2.SetActive(false);
                        currentWeapon2 = weapons[randomWeapon];
                        currentItem2 = null;
                    }
                    else
                    {
                        weaponCard3.SetActive(true);
                        itemCard3.SetActive(false);
                        currentWeapon3 = weapons[randomWeapon];
                        currentItem3 = null;
                    }
                }
            }
            assignToCards();
            TMP_Text refreshPrice = refreshButton.transform.Find("Text (TMP)").GetComponent<TMP_Text>();
            refreshPrice.text = "Refresh   - " + Math.Ceiling(selectProperty.refreshCost).ToString();
        }
        loadPlayerStats();
    }

    // Load Gold and inventory (items and weapons)
    public void loadPlayerStats()
    {
        // Assign gold left
        goldLeft.text = "Gold left: " + Math.Floor(player.gold).ToString();

        // Assign items
        for (int i = 0; i < player.items.Length; i++)
        {
            for (int j = 0; j < inventoryItems.Length; j++)
            {
                if (player.items[i] != null)
                {
                    inventoryItems[i].GetComponent<Image>().sprite = player.items[i].itemSprite;
                    inventoryItems[i].SetActive(true);
                }
                else
                {
                    inventoryItems[i].SetActive(false);
                }
            }
        }

        // Assign weapons
        for (int i = 0; i < player.weapons.Length; i++)
        {
            for (int j = 0; j < inventoryWeapons.Length; j++)
            {
                if (player.weapons[i] != null)
                {
                    inventoryWeapons[i].GetComponent<Image>().sprite = player.weapons[i].weaponSprite;
                    inventoryWeapons[i].SetActive(true);
                }
                else
                {
                    inventoryWeapons[i].SetActive(false);
                }
            }
        }
    }

    // get corresponding game object name according to fields to handle
    public String findUpName(String fieldName)
    {
        if (fieldName == "hp")
        {
            return "Max Hp up";
        }
        else if (fieldName == "damage")
        {
            return "Attack Damage up";
        }
        else if(fieldName == "speed")
        {
            return "Move Speed up";
        }
        else if (fieldName == "attackSpeed")
        {
            return "Attack Speed up";
        }
        else if (fieldName == "knockback")
        {
            return "Knock Back up";
        }
        else if (fieldName == "range")
        {
            return "Range up";
        }
        else if (fieldName == "critChance")
        {
            return "Critical up";
        }
        else if (fieldName == "critDamage")
        {
            return "Critical Damage up";
        }
        else {
            return "Life Steal up";
        }
    }

    public void notifyAllAnimators(Dictionary<String, float> keyValuePairs)
    {
        foreach (var item in keyValuePairs)
        {
            GameObject up = GameObject.Find(findUpName(item.Key));
            notifyAnimeController(up.GetComponent<Animator>(), item.Value);
        }
    }

    public void notifyAllAnimators2(Dictionary<String, float> keyValuePairs)
    {
        foreach (var item in keyValuePairs)
        {
            GameObject up = GameObject.Find(findUpName(item.Key));
            notifyAnimeController2(up.GetComponent<Animator>(), item.Value);
        }
    }

    public void notifyAnimeController(Animator animator, float value)
    {
        if (value < 0)
        {
            animator.gameObject.GetComponent<TextMeshProUGUI>().color = new Color(1.0f, 0.0f, 0.0f, 0.0f);
            animator.gameObject.GetComponent<TextMeshProUGUI>().text = "- " + System.Math.Abs(value);
        } else
        {
            animator.gameObject.GetComponent<TextMeshProUGUI>().color = new Color(0.0f, 1.0f, 0.0f, 0.0f);
            animator.gameObject.GetComponent<TextMeshProUGUI>().text = "+ " + System.Math.Abs(value);
        }
    }

    public void notifyAnimeController2(Animator animator, float value)
    {
        if (value < 0)
        {
            animator.gameObject.GetComponent<TextMeshProUGUI>().color = new Color(0.0f, 1.0f, 0.0f, 0.0f);
            animator.gameObject.GetComponent<TextMeshProUGUI>().text = "+ " + System.Math.Abs(value);
        }
        else
        {
            animator.gameObject.GetComponent<TextMeshProUGUI>().color = new Color(1.0f, 0.0f, 0.0f, 0.0f);
            animator.gameObject.GetComponent<TextMeshProUGUI>().text = "- " + System.Math.Abs(value);
        }
    }

    public void allAnimatorsTrigger(Dictionary<String, float> keyValuePairs)
    {
        foreach (var item in keyValuePairs)
        {
            GameObject up = GameObject.Find(findUpName(item.Key));
            up.GetComponent<Animator>().SetTrigger("clicked");
        }
    }

    public void goldRefreshReductionAnime()
    {
        GameObject goldUp = GameObject.Find("Gold up");
        goldUp.GetComponent<TextMeshProUGUI>().color = new Color(1.0f, 0.0f, 0.0f, 0.0f);
        goldUp.GetComponent<TextMeshProUGUI>().text = "- " + selectProperty.refreshCost;
        goldUp.GetComponent<Animator>().SetTrigger("clicked");

    }

    public void goldReductionAnime(float price)
    {
        GameObject goldUp = GameObject.Find("Gold up");
        goldUp.GetComponent<TextMeshProUGUI>().color = new Color(1.0f, 0.0f, 0.0f, 0.0f);
        goldUp.GetComponent<TextMeshProUGUI>().text = "- " + price;
        goldUp.GetComponent<Animator>().SetTrigger("clicked");

    }

    public void goldAdditionAnime(float price)
    {
        GameObject goldUp = GameObject.Find("Gold up");
        goldUp.GetComponent<TextMeshProUGUI>().color = new Color(0.0f, 1.0f, 0.0f, 0.0f);
        goldUp.GetComponent<TextMeshProUGUI>().text = "+ " + price;
        goldUp.GetComponent<Animator>().SetTrigger("clicked");

    }
}
