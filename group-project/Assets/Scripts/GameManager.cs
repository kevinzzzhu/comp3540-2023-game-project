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

    // Get tutorial
    public GameObject gameTutorial;
    public GameObject propertyTutorial;
    public GameObject shopTutorial;

    // Get damageTxt
    public TextMeshProUGUI damageTxt;
    public Transform canvas;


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
        gameObject.GetComponent<AudioSource>().Play();

        floorManager.SetupScene(0);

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

        // If need tutorial, active game tutorial
        if (tutorial == 1 && currentRound == 1)
        {
            gameTutorial.SetActive(true);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (isGameEnd && currentRound < nextRound)
        {
            Debug.Log("Round Ends");
            player.weaponController.StopFiring();
            selectProperty.resetRefreshCost(currentRound);
            CheckLevelUp();
            spawnManager.EndGame();
            currentRound = nextRound;

            if (isLevelUp)
            {
                Debug.Log("Level Up!");

                gameObject.GetComponent<AudioSource>().Stop();

                // Inactive game tutorial, active select property tutorial
                if (tutorial == 1 && currentRound == 2)
                {
                    gameTutorial.SetActive(false);
                    propertyTutorial.SetActive(true);
                }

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

            else
            {
                // Auto refresh once when starting store
                levelUpScreen.SetActive(true);
                storeManager.initialSetupDetails();
                storeManager.refreshCardsNoCost();
                levelUpProperty.SetActive(false);
                storeScreen.SetActive(true);
                isInStore = false;

                if (tutorial == 1 && currentRound == 2)
                {
                    propertyTutorial.SetActive(false);
                    shopTutorial.SetActive(true);
                }
            }

        }
        if (isInStore)
        {
            // Auto refresh once when starting store
            storeManager.initialSetupDetails();
            storeManager.refreshCardsNoCost();
            levelUpProperty.SetActive(false);
            storeScreen.SetActive(true);
            isInStore = false;

            if (tutorial == 1 && currentRound == 2)
            {
                propertyTutorial.SetActive(false);
                shopTutorial.SetActive(true);
            }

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
            enemy1Attr.enemySpeed = enemy1Attr.enemySpeed * 1.2f;
            enemy2Attr.enemySpeed = enemy2Attr.enemySpeed * 1.2f;

            if (difficulty == 1)
            {
                bossAttr.enemyHp = Mathf.Round((bossAttr.enemyHp * 1.5f) / 10) * 10;
                bossAttr.enemyAttack = Mathf.Round(bossAttr.enemyAttack * 1.2f);
            }
            else
            {
                bossAttr.enemyHp = Mathf.Round((bossAttr.enemyHp * 2) / 10) * 10;
                bossAttr.enemyAttack = Mathf.Round(bossAttr.enemyAttack * 1.5f);
            }

        }

        if (difficulty == 1)
        {
            spawnManager.spawnInterval -= 0.2f;
            enemy1Attr.enemyHp = Mathf.Round(enemy1Attr.enemyHp * 1.2f);
            enemy1Attr.enemyAttack = Mathf.Round(enemy1Attr.enemyAttack * 1.2f);

            enemy2Attr.enemyHp = Mathf.Round(enemy2Attr.enemyHp * 1.2f);
            enemy2Attr.enemyAttack = Mathf.Round(enemy2Attr.enemyAttack * 1.2f);
        }
        else
        {
            spawnManager.spawnInterval -= 0.2f;
            enemy1Attr.enemyHp = Mathf.Round(enemy1Attr.enemyHp * 1.5f);
            enemy1Attr.enemyAttack = Mathf.Round(enemy1Attr.enemyAttack * 1.5f);

            enemy2Attr.enemyHp = Mathf.Round(enemy2Attr.enemyHp * 1.5f);
            enemy2Attr.enemyAttack = Mathf.Round(enemy2Attr.enemyAttack * 1.5f);
        }
        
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

            enemy2Attr.enemyHp = 10;
            enemy2Attr.enemyAttack = 5;
            enemy2Attr.enemySpeed = 2;

            bossAttr.enemyHp = 50;
            bossAttr.enemyAttack = 5;
            bossAttr.enemySpeed = 0.2f;

            spawnManager.spawnInterval = 4;

        }
    }


    public void GenerateDamageTxt(float damage, Vector2 position)
    {
        // Change world position to canvas position
        Vector2 pos = Camera.main.WorldToScreenPoint(position);

        // Generate damage text
        TextMeshProUGUI damageT = Instantiate(damageTxt, pos, transform.rotation);
        damageT.text = "-" + damage;
        damageT.transform.SetParent(canvas);

        // Destroy after 0.5s
        Destroy(damageT.gameObject, 0.5f);
    }


}
