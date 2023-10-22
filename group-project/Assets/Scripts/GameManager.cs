using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public FloorManager floorManager;
    public SpawnManager spawnManager;
    public StoreManager storeManager;
    public int difficulty;
    public int tutorial;

    public int currentRound = 1;
    public int nextRound = 2;

    public bool isGameEnd = false;

    public bool isInStore = false;

    private int initLevel;
    private int endLevel;

    private bool isLevelUp = false;

    // get player object
    private PlayerController player;

    // Get levelup screen
    public GameObject levelUpScreen;
    public TextMeshProUGUI valuesText;
    private SelectProperty selectProperty;

    // Get store screen
    public GameObject storeScreen;
    public GameObject levelUpProperty;

    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject boss;


    // Start is called before the first frame update
    void Awake()
    {
        difficulty = PlayerPrefs.GetInt("difficulty");
        tutorial = PlayerPrefs.GetInt("tutorial");
        floorManager = GetComponent<FloorManager>();
        selectProperty = GetComponent<SelectProperty>();
        InitGame();
    }

    public void InitGame()
    {
        floorManager.SetupScene(difficulty);

        player = GameObject.Find("Player").GetComponent<PlayerController>();

        // Reset enemy Prefb property when restart game
        ResetEnemy();

        if (spawnManager != null)
        {
            initLevel = player.level;
            // invoke spawn enemies
            spawnManager.Invoke("StartSpawning", 1.0f);
            // spawnManager.StartSpawning();
            Debug.Log("Spawn Enemies");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameEnd && currentRound < nextRound)
        {
            
            player.weaponController.StopFiring();
            CheckLevelUp();
            spawnManager.EndGame();
            currentRound = nextRound;

            if (isLevelUp)
            {
                Debug.Log("Level Up!");


                valuesText.text = player.level + "\n" + "\n" + player.gold + "\n" + "\n" + player.maxHp + "\n" + "\n" +
                    player.moveSpeed + "\n" + "\n" + player.playerAttack + "\n" + "\n" + player.attackSpeed + "\n" + "\n" + 
                    player.lifeSteal + "\n" + "\n" + player.critical + "\n" + "\n" + player.criticalDamage;


                // Set level up screen active, set select property values
                levelUpScreen.SetActive(true);
                levelUpProperty.SetActive(true);
                storeScreen.SetActive(false);
                selectProperty.RefreshValue(endLevel - initLevel);

                // Set attribute value text
                player.uiManager.UpdateStats();
                //player.animController.UpdateStats();
                //player.uiManager.UpdateFromNew();
                isLevelUp = false;
                
            }

        }
        if (isInStore)
        {
            // Auto refresh once when starting store
            storeManager.refreshCards();
            levelUpProperty.SetActive(false);
            storeScreen.SetActive(true);
            isInStore = false;
        }
    }

    private void CheckLevelUp()
    {
        endLevel = player.level;
        if (endLevel > initLevel)
        {
            isLevelUp = true;

        }
    }


    public void UpdateEnemy()
    {
        Enemy enemy1Attr = enemy1.GetComponent<Enemy>();
        Enemy enemy2Attr = enemy2.GetComponent<Enemy>();
        Enemy bossAttr = boss.GetComponent<Enemy>();

        if (currentRound%5 == 1)
        {
            player.hp = player.maxHp;
            spawnManager.spawnInterval *= 0.9f;
            enemy1Attr.enemySpeed = enemy1Attr.enemySpeed * 1.2f;
            enemy2Attr.enemySpeed = enemy2Attr.enemySpeed * 1.2f;

            bossAttr.enemyHp = Mathf.Round((bossAttr.enemyHp * 1.5f) / 10) * 10;
            bossAttr.enemyAttack = Mathf.Round(bossAttr.enemyAttack * 1.2f);
        }

        enemy1Attr.enemyHp = Mathf.Round(enemy1Attr.enemyHp * 1.2f);
        enemy1Attr.enemyAttack = Mathf.Round(enemy1Attr.enemyAttack * 1.2f);

        enemy2Attr.enemyHp = Mathf.Round(enemy2Attr.enemyHp * 1.2f);
        enemy2Attr.enemyAttack = Mathf.Round(enemy2Attr.enemyAttack * 1.2f);
        
    }

    public void ResetEnemy()
    {
        // Reset enemy Prefb property when restart game
        Enemy enemy1Attr = enemy1.GetComponent<Enemy>();
        Enemy enemy2Attr = enemy2.GetComponent<Enemy>();
        Enemy bossAttr = boss.GetComponent<Enemy>();

        if (currentRound  == 1)
        {
            enemy1Attr.enemyHp = 5;
            enemy1Attr.enemyAttack = 5;
            enemy1Attr.enemySpeed = 2;

            enemy2Attr.enemyHp = 1000;
            enemy2Attr.enemyAttack = 5;
            enemy2Attr.enemySpeed = 2;

            bossAttr.enemyHp = 50;
            bossAttr.enemyAttack = 10;
            bossAttr.enemySpeed = 0.2f;

        }
    }

}
