using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MoveEnemyBullet : MonoBehaviour
{

    private float speed = 10.0f;

    private GameObject player;
    private PlayerController playerVar;
    private Rigidbody2D rb;
    private float enemyBulletAttack = 5.0f;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        playerVar = player.GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();

        Vector2 direction = player.transform.position - transform.position;
        rb.velocity = direction.normalized * speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Once hit, destroy bullets and reduce player's hp
        if (collision.CompareTag("Player"))
        {
            GameObject.Find("BulletHit").GetComponent<AudioSource>().Play();
            Destroy(gameObject);
            playerVar.hp -= (int) Math.Round(enemyBulletAttack);
        }
    }
}
