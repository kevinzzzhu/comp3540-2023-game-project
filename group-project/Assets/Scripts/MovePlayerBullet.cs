using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayerBullet : MonoBehaviour
{
    public GameObject[] allEnemy;
    private float nearestDiatance = 100000;
    public GameObject nearestEnemy;
    private Rigidbody2D rb;
    private PlayerController playerVar;
    public GameObject goldObject;

    private float speed = 10.0f;



    // Start is called before the first frame update
    void Start()
    {
        playerVar = GameObject.Find("Player").GetComponent<PlayerController>();

        // Find all enemies
        allEnemy = GameObject.FindGameObjectsWithTag("Enemy");

        if (allEnemy.Length == 0)
        {
            Destroy(this.gameObject);
        }


        // Find nearest enemy
        for (int i = 0; i < allEnemy.Length; i++)
        {
            float distance = Vector2.Distance(this.transform.position, allEnemy[i].transform.position);
            if (distance < nearestDiatance)
            {
                nearestDiatance = distance;
                nearestEnemy = allEnemy[i];
            }
        }


        // Move towards nearest enemy
        if (nearestEnemy != null)
        {
            Vector2 direction = nearestEnemy.transform.position - transform.position;
            rb = GetComponent<Rigidbody2D>();
            rb.velocity = direction.normalized * speed;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*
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
    }*/


}
