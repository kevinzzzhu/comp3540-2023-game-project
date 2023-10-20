using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float enemyHp = 10.0f;
    public float enemyAttack = 5.0f;
    public int enemyType; // 1:close, 2:far, 3:boss
    private float enemyRange = 20.0f;
    public float enemySpeed = 2.0f;
    private float stopTime = 5.0f;

    private Vector2 destination;
    private float xRange = 12.0f;
    private float yRange = 4.0f;
    private float spawnInterval = 3.0f;

    private GameObject player;
    private PlayerController playerVar;
    public GameObject enemyProjectile;
    public GameObject goldObject;

    public GameManager gameManager;

    private GameObject enemieBullets;

    public float leftBoundary = -9f;
    public float rightBoundary = 9f;
    public float topBoundary = 9f;
    public float bottomBoundary = -9f;



    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        playerVar = player.GetComponent<PlayerController>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        enemieBullets = GameObject.Find("EnemieBullets");
        // check if there is no EnemieBullets object in the scene
        if (enemieBullets == null){
            enemieBullets = new GameObject("EnemieBullets");
        }

        if (enemyType == 2 || enemyType == 3)
        {

            // // Generate attack
            // InvokeRepeating("SpawnAttack", 0, spawnInterval);
            // // Generate new destination
            // InvokeRepeating("SpawnDestination", 0, spawnInterval);
            Invoke("StartAttacking", 1.0f);
        }


    }



    // Update is called once per frame
    void Update()
    {
        MoveEnemyWithinBoundaries();
        FlipSpriteBasedOnPlayerPosition();


    }

    void MoveEnemyWithinBoundaries()
    {
        Vector2 newPosition;

        if (enemyType == 1 || enemyType == 3)
        {
            // Calculate new position towards player
            newPosition = Vector2.MoveTowards(transform.position, player.transform.position, enemySpeed * Time.deltaTime);
        }
        else if (enemyType == 2)
        {
            // Calculate new random position
            newPosition = Vector2.MoveTowards(transform.position, destination, enemySpeed * Time.deltaTime);
        }
        else
        {
            newPosition = transform.position;
        }

        // Check if the new position is out of boundaries and adjust if necessary
        newPosition.x = Mathf.Clamp(newPosition.x, leftBoundary, rightBoundary);
        newPosition.y = Mathf.Clamp(newPosition.y, bottomBoundary, topBoundary);

        // Assign the new position
        transform.position = newPosition;
    }

    void FlipSpriteBasedOnPlayerPosition()
    {
        if (transform.position.x < player.transform.position.x)
        {
            transform.localScale = new Vector2(-1, 1);
        }
        else
        {
            transform.localScale = new Vector2(1, 1);
        }
    }


    public void StartAttacking(){
        StartCoroutine(SpawnAttack());
        StartCoroutine(SpawnDestination());
    }

    private IEnumerator SpawnAttack()
    {
        GameObject newBullet = Instantiate(enemyProjectile, transform.position, transform.rotation);
        newBullet.transform.parent = enemieBullets.transform;
        // Generate enemy attack

        yield return new WaitForSeconds(spawnInterval);
    }

    private IEnumerator SpawnDestination()
    {
        // Generate random destination
        destination = new Vector2(Random.Range(-xRange, xRange), Random.Range(-yRange, yRange));
        yield return new WaitForSeconds(spawnInterval);
        StartCoroutine(SpawnDestination());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerVar.hp -= enemyAttack;
        }
    }

    public void TakeDamage(float damage)
    {
        // Debug.Log("Enemy takes " + damage + " damage" + " and has " + enemyHp + " hp left, + " + critical + " critical hit");
        enemyHp -= damage;
        if (enemyHp <= 0)
        {
            Die();
        }
    }


    private void Die()
    {
        playerVar.exp += 50;
        Instantiate(goldObject, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    public void ResumeChase()
    {
        // Debug.Log("ResumeChase");
        StopCoroutine(SpawnDestination());
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;
        Vector2.MoveTowards(transform.position, player.transform.position, enemySpeed * Time.deltaTime);
        // }
    }

}
