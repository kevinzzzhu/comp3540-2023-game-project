using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.UI.Image;

public class PlayerController : MonoBehaviour
{
    public int moveSpeed = 5; // Adjust this to control the player's movement speed.
    public int speed = 5;
    public int hp = 100;
    public int level = 1;
    public int exp = 0;
    public int playerAttack = 5;
    private int gold = 0;


    private Rigidbody2D rb;
    public GameObject playerProjectile;



    public TextMeshProUGUI hpText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI goldText;
    public HealthBarTopLeftUI healthBar;




    // Start is called before the first frame update
    void Start()
    {
        // Set max hp of health bar
        healthBar.SetMaxHealth(hp);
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

        // Update hp, level, gold
        // TODO: put the text into the health bar
        hpText.text = "HP: " + hp;
        LevelCalculator();
        levelText.text = "Level" + level + ": " + exp + "/" + level*50;
        goldText.text = "Gold: " + gold;


    }


    void SpawnAttack()
    {
        // Generate enemy attack
        Instantiate(playerProjectile, transform.position, transform.rotation);

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Increase gold when hit
        if (collision.CompareTag("Gold"))
        {
            gold += 5;
            Destroy(collision.gameObject);
        }
    }


    private void LevelCalculator()
    {
        // Calculate level and exp
        int need = level * 50;
        if (exp >= need)
        {
            level += 1;
            exp -= need;
        }
    }

}
