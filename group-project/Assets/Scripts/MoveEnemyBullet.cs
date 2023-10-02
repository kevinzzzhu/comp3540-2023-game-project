using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveEnemyBullet : MonoBehaviour
{

    private float speed = 10.0f;

    private GameObject player;
    private PlayerController playerVar;
    private Enemy enemy;
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        playerVar = player.GetComponent<PlayerController>();
        //enemy = GameObject.Find("Enemy").GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();

        Vector2 direction = player.transform.position - transform.position;
        rb.velocity = direction.normalized * speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Once hit, destroy bullets
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
            //playerVar.hp -= enemy.enemyBulletAttack;
        }
    }
}
