using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayerBullet : MonoBehaviour
{
    public GameObject[] allEnemy;
    private float nearestDiatance = 100000;
    public GameObject nearestEnemy;
    private Rigidbody2D rb;
    //private GameObject player;

    private float speed = 5.0f;



    // Start is called before the first frame update
    void Start()
    {

        // Find all enemies
        allEnemy = GameObject.FindGameObjectsWithTag("Enemy");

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
        // Destroy bullet when hit enemy
        if (collision.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }


}
