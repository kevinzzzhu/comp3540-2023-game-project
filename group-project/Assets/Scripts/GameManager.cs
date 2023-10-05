using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public FloorManager floorManager;
    public SpawnManager spawnManager;
    public int difficulty = 0;



    public bool isGameEnd = false;

    private int initLevel;
    private int endLevel;

    private bool isLevelUp = false;

    // get player object
    private PlayerController player;

    // Get levelup screen
    public GameObject levelUpScreen;
    public TextMeshProUGUI valuesText;


    // Start is called before the first frame update
    void Awake()
    {
        floorManager = GetComponent<FloorManager>();
        InitGame();
    }

    void InitGame()
    {
        floorManager.SetupScene(difficulty);

        player = GameObject.Find("Player").GetComponent<PlayerController>();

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
        if (isGameEnd)
        {
            CheckLevelUp();
            spawnManager.EndGame();

            // below are uncommonted for improvement
            //if (isLevelUp)
            //{
            //    Debug.Log("Level Up!");

            //    // Set attribute value text
            //    valuesText.text = player.level + "\n" + "\n" + player.gold + "\n" + "\n" + player.maxHp + "\n" + "\n" + 
            //        player.moveSpeed + "\n" + "\n" + player.playerAttack + "\n" + "\n" + player.attackSpeed + "\n" + "\n" + 
            //        player.lifeSteal + "\n" + "\n" + player.critical + "\n" + "\n" + player.criticalDamage;

            //    // Active levelup screen
            //    levelUpScreen.gameObject.SetActive(true);
            //}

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
}
