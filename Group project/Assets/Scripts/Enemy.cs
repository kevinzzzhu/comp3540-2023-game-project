using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called before the first frame update

    private float enemyHp = 5.0f;
    private float enemyAttack = 5.0f;
    public int enemyType; // 1:close, 2:far, 3:boss
    private float enemyRange = 20.0f;
    private float enemySpeed = 5.0f;
    private float stopTime = 5.0f;

    private Vector2 destination;
    private float xRange = 12.0f;
    private float yRange = 4.0f;
    private float spawnInterval = 3.0f;

    private GameObject player;
    public GameObject enemyProjectile;


    void Start()
    {
        player = GameObject.Find("Player");

        if (enemyType == 2)
        {
            // Generate attack
            InvokeRepeating("SpawnAttack", 0, spawnInterval);
            // Generate new destination
            InvokeRepeating("SpawnDestination", 0, spawnInterval);
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (enemyType == 1 || enemyType == 3)
        {
            // Move towards player
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemySpeed * Time.deltaTime);
        }
        else if (enemyType == 2)
        {
            // Move randomly
            transform.position = Vector2.MoveTowards(transform.position, destination, enemySpeed * Time.deltaTime);
        }

        // Roate enemy to face player
        Vector2 direction = player.transform.position - transform.position;
        direction.Normalize();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(Vector3.forward * angle);


    }



    void SpawnAttack()
    {
        // Generate enemy attack
        Instantiate(enemyProjectile, transform.position, transform.rotation);

    }

    void SpawnDestination()
    {
        // Generate random destination
        destination = new Vector2(Random.Range(-xRange, xRange), Random.Range(-yRange, yRange));
    }


}
