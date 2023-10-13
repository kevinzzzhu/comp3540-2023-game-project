using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.UI.Image;
using System;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.0f; // Adjust this to control the player's movement speed.
    public float attackSpeed = 2.0f;
    public float maxHp = 100.0f;
    public float hp = 100.0f;
    public int level = 1;
    public float exp = 0f;
    public float playerAttack = 5f;
    public float gold = 0f;
    public float lifeSteal = 0;
    public float critical = 0;
    public float criticalDamage = 0;

    public int lvlDiff = 0;
    public int goldDiff = 0;


    public Rigidbody2D rb;
    public GameObject playerProjectile;



    public TextMeshProUGUI hpText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI goldText;
    public HealthBarTopLeftUI healthBar;
    public HealthBarTopLeftUI healthBarCharacter;

    public GameManager gameManager;
    public UIManager uiManager;
    public UIAnimController animController;

    public WeaponController weaponController;




    // Start is called before the first frame update
    void Start()
    {
        // store the initial stats in UI
        uiManager = GameObject.FindGameObjectWithTag("UI").GetComponent<UIManager>();
        animController = GameObject.FindGameObjectWithTag("LV").GetComponent<UIAnimController>();
        GameObject.FindGameObjectWithTag("UI").SetActive(false);
        uiManager.UpdateStats();

        // Set max hp of health bar
        healthBar.SetMaxHealth((int)Math.Round(maxHp));
        healthBarCharacter.SetMaxHealth((int)Math.Round(maxHp));
        rb = GetComponent<Rigidbody2D>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

    
        // InvokeRepeating("SpawnAttack", 5, attackSpeed);
        weaponController = GetComponent<WeaponController>();

        if (weaponController){
            weaponController.StartFiring();
        }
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
            healthBarCharacter.transform.localScale = new Vector3(-0.5f, 0.5f, 0.5f);
    
            
        }
        else if (moveDirection.x > 0)
        {
            // Flip the player sprite to face right.
            transform.localScale = new Vector3(1f, 1f, 1f);
            healthBarCharacter.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }

        // Update hp, level, gold
        hpText.text = hp + " / " + maxHp;
        healthBar.SetHealth((int) Math.Round(hp));
        healthBarCharacter.SetHealth((int) Math.Round(hp));
        LevelCalculator();
        levelText.text = "Level" + level + ": " + exp + "/" + level*50;
        goldText.text = "Gold: " + gold;


    }


    void SpawnAttack()
    {
        // Generate enemy attack

        if (gameManager.isGameEnd)
        {
            CancelInvoke("SpawnAttack");
        }
        else
        {
            Instantiate(playerProjectile, transform.position, transform.rotation);

        }

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Increase gold when hit
        if (collision.CompareTag("Gold"))
        {
            gold += 5;
            goldDiff += 5;
            Destroy(collision.gameObject);
        }
    }


    private void LevelCalculator()
    {
        // Calculate level and exp
        float need = level * 50;
        if (exp >= need)
        {
            level += 1;
            lvlDiff += 1;
            exp -= need;
        }
    }

    // Below are some functions to generate properties level up values
    public float hpIncrease()
    {
        float sum = 0;

        for(int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(10f, 20f);
            sum += gained;
        }

        return sum;
    }
    public float speedIncrease()
    {
        float sum = 0;

        for (int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(0.1f, 0.2f);
            sum += gained;
        }

        return sum;
    }

    public float atkIncrease()
    {
        float sum = 0;

        for (int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(1f, 1.5f);
            sum += gained;
        }

        return sum;
    }

    public float atkSpdIncrease()
    {
        float sum = 0;

        for (int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(0.05f, 0.1f);
            sum += gained;
        }

        return sum;
    }

    public float lifeStealIncrease()
    {
        float sum = 0;

        for (int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(0.5f, 0.8f);
            sum += gained;
        }

        return sum;
    }

    public float critIncrease()
    {
        float sum = 0;

        for (int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(1f, 1.5f);
            sum += gained;
        }

        return sum;
    }

    public float critDmgIncrease()
    {
        float sum = 0;

        for (int i = 0; i < lvlDiff; i++)
        {
            float gained = UnityEngine.Random.Range(2f, 3f);
            sum += gained;
        }

        return sum;
    }
}
