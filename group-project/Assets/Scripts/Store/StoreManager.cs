using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System;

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

        inventoryWeaponDetails[0].SetActive(false);
        inventoryWeaponDetails[1].SetActive(false);
        inventoryWeaponDetails[2].SetActive(false);
        inventoryWeaponDetails[3].SetActive(false);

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

    // Sell item
    private void sellObject()
    {

    }

    public void callweaponDetails1()
    {
        Debug.Log("called1");
        inventoryWeaponDetails[0].SetActive(true);
        inventoryWeaponDetails[1].SetActive(false);
        inventoryWeaponDetails[2].SetActive(false);
        inventoryWeaponDetails[3].SetActive(false);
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
        Debug.Log("called2");
        inventoryWeaponDetails[0].SetActive(false);
        inventoryWeaponDetails[1].SetActive(true);
        inventoryWeaponDetails[2].SetActive(false);
        inventoryWeaponDetails[3].SetActive(false);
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
        Debug.Log("called3");
        inventoryWeaponDetails[0].SetActive(false);
        inventoryWeaponDetails[1].SetActive(false);
        inventoryWeaponDetails[2].SetActive(true);
        inventoryWeaponDetails[3].SetActive(false);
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
        Debug.Log("called4");
        inventoryWeaponDetails[0].SetActive(false);
        inventoryWeaponDetails[1].SetActive(false);
        inventoryWeaponDetails[2].SetActive(false);
        inventoryWeaponDetails[3].SetActive(true);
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
       Debug.Log("called");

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
                        weaponCard1.GetComponent<Animator>().SetTrigger("clicked");
                        //player.weapons[i] = currentWeapon1;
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
                        itemCard1.GetComponent<Animator>().SetTrigger("clicked");
                        //player.items[i] = currentItem1;
                        Debug.Log("equipped " + currentItem1.name);
                    }
                    break;
                }
            }
        }
        loadPlayerStats();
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
                        itemCard2.GetComponent<Animator>().SetTrigger("clicked");
                        //player.items[i] = currentItem2;
                        Debug.Log("equipped " + currentItem2.name);
                    }
                    break;
                }
            }
        }
        loadPlayerStats();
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
                        itemCard3.GetComponent<Animator>().SetTrigger("clicked");
                        //player.items[i] = currentItem3;
                        Debug.Log("equipped " + currentItem3.name);
                    }
                    break;
                }
            }
        }
        loadPlayerStats();
    }

    public void AddedGameObject(GameObject card,int index)
    {
        if (card.name.Contains("Weapon") && card.name.Contains("1"))
        {
            player.weapons[index] = currentWeapon1;
        }
        else if (card.name.Contains("Weapon") && card.name.Contains("2"))
        {
            player.weapons[index] = currentWeapon2;
        }
        else if (card.name.Contains("Weapon") && card.name.Contains("3"))
        {
            player.weapons[index] = currentWeapon3;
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
                    details[i] = "+ " + currentItem1.lifeSteal.ToString() + " knockback";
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
                    details[i] = "+ " + currentItem2.lifeSteal.ToString() + " knockback";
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
                    details[i] = "+ " + currentItem3.lifeSteal.ToString() + " knockback";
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
        }
        loadPlayerStats();
    }

    // Load Gold and inventory (items and weapons)
    public void loadPlayerStats()
    {
        // Assign gold left
        goldLeft.text = "Gold left: " + player.gold.ToString();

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
}
