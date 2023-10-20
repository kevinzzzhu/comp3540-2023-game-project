using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public GameObject bossPrefab;
    public float spawnInterval = 1.0f;     
    public int gameDuration;         
    public TextMeshProUGUI timerText;                
    public TextMeshProUGUI endGameText;              

    public bool isSpawning = true;

    private GameObject enemies;

    // get gamemanager object
    private GameManager gameManager;

    private void Start()
    {
        endGameText.gameObject.SetActive(false);   
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        enemies = new GameObject("Enemies");
        // wait eneies created before start StartSpawning
        
        

        // StartSpawning();
    }

    private IEnumerator SpawnEnemies()
    {
        // Generate boss every 5 rounds
        
        if (gameManager.currentRound % 5 == 1)
        {
            Instantiate(bossPrefab, GenerateRandomPosition(), Quaternion.identity);
        }


        while (isSpawning)
        {
            GameObject randomEnemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            // create a empty game object called enemies, and put all enemies in it
            
            // create a new enemy
            GameObject newEnemy = Instantiate(randomEnemyPrefab, GenerateRandomPosition(), Quaternion.identity);
            // put the new enemy in enemies
            newEnemy.transform.parent = enemies.transform;

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private IEnumerator UpdateTimer()
    {
        while (gameDuration > 0)
        {
            gameDuration--;
            timerText.text = "Timer: " + gameDuration;
            yield return new WaitForSeconds(1.0f);
        }
        EndGame();
    }

    private Vector2 GenerateRandomPosition()
    {
        // 10x10的区域
        return new Vector2(Random.Range(-9.0f, 9.0f), Random.Range(-9.0f, 9.0f));
    }

    public void StartSpawning()
    {
        StartCoroutine(SpawnEnemies());
        StartCoroutine(UpdateTimer());
    }

    public void EndGame()
    {
        isSpawning = false;
        gameManager.isGameEnd = true;

        // Check boss hp
        if (gameManager.currentRound % 5 == 0)
        {
            GameObject[] allEnemy = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in allEnemy)
            {
                Enemy enemyAttr = enemy.GetComponent<Enemy>();
                if (enemyAttr.enemyType == 3)
                {
                    SceneManager.LoadScene(sceneName: "EndScene");
                }
            }
        }

        // destroy all enemies
        foreach (Transform child in enemies.transform)
        {
            Destroy(child.gameObject);
        }

        // Destroy all gold
        var goldList = GameObject.FindGameObjectsWithTag("Gold");
        if (goldList != null)
        {
            foreach (var gold in goldList)
            {
                Destroy(gold);
            }
        }


    }
}
