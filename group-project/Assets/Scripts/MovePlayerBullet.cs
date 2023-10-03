using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MovePlayerBullet : MonoBehaviour
{
    public GameObject[] allEnemy;
    private int nearestDiatance = 100000;
    public GameObject nearestEnemy;
    private Rigidbody2D rb;
    private PlayerController playerVar;
    public GameObject goldObject;

    private int speed = 5;



    // Start is called before the first frame update
    void Start()
    {
        playerVar = GameObject.Find("Player").GetComponent<PlayerController>();

        // Find all enemies
        allEnemy = GameObject.FindGameObjectsWithTag("Enemy");

        // Find nearest enemy
        for (int i = 0; i < allEnemy.Length; i++)
        {
            // Floor of the distance
            int distance = (int) Math.Floor(Vector2.Distance(this.transform.position, allEnemy[i].transform.position));
            if (distance < nearestDiatance)
            {
                nearestDiatance = distance;
                nearestEnemy = allEnemy[i];
            }
        }


        // Move towards nearest enemy
        rb = GetComponent<Rigidbody2D>();
        Vector2 direction = nearestEnemy.transform.position - transform.position;
        rb.velocity = direction.normalized * speed;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            // Destroy enemy when hp turns 0
            Enemy enemy = collision.GetComponent<Enemy>();
            enemy.enemyHp -= playerVar.playerAttack;
            if (enemy.enemyHp <= 0)
            {
                Destroy(collision.gameObject);

                // Add exp and instantiate gold
                playerVar.exp += 50;
                Instantiate(goldObject, transform.position, transform.rotation);
            }

            // Destroy bullet when hit enemy
            Destroy(gameObject);
        }
    }


}
