using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // Adjust this to control the player's movement speed.
    private float speed = 5.0f;


    private Rigidbody2D rb;

    public GameObject playerProjectile;




    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        InvokeRepeating("SpawnAttack", 5, speed);

    }

    // Update is called once per frame
    void Update()
    {
        // Get input from the arrow keys.
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Calculate the movement direction.
        Vector2 moveDirection = new Vector2(horizontalInput, verticalInput).normalized;

        // Apply the movement to the Rigidbody2D.
        rb.velocity = moveDirection * moveSpeed;

        // Optionally, you can flip the player sprite based on the direction.
        if (moveDirection.x < 0)
        {
            // Flip the player sprite to face left.
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else if (moveDirection.x > 0)
        {
            // Flip the player sprite to face right.
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }


    void SpawnAttack()
    {
        // Generate enemy attack
        Instantiate(playerProjectile, transform.position, transform.rotation);

    }



}
