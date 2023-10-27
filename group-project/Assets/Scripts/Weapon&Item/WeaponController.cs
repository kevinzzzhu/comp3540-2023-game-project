using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour {

    public Weapon[] currentWeapons = new Weapon[4];
    public GameObject playerProjectile;  
    private bool isFiring = false;


    public PlayerController player;

    public Transform playerTransform;
    // private float hp;

    private void Awake()
    {
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        playerTransform = GameObject.Find("Player").transform;

        for (int i = 0; i < currentWeapons.Length; i++)
        {
            // Debug.Log("test");
            Transform weaponTransform = playerTransform.Find("Weapons/weapon" + (i + 1));
            weaponTransform.GetComponent<SpriteRenderer>().sprite = currentWeapons[i].weaponSprite;

            // Debug.Log("weapon" + currentWeapons[i].weaponName);
        }

    }

    private void Start()
    {
        
        // currentWeapons = player.weapons;
        
        // Transform playerTransform = GameObject.Find("Player").transform;

        // Transform weapon1Transform = playerTransform.Find("Weapons/weapon1");

        // weapon1Transform.GetComponent<SpriteRenderer>().sprite = currentWeapon.weaponSprite;


    }

    private void Update()
    {
        /*
        if (currentWeapon && !isFiring)
        {
            isFiring = true;
            StartCoroutine(AutoFire());
        }*/
    }

    private IEnumerator AutoFire()
    {

        // while (isFiring)
        // {
        //     foreach (Weapon weapon in currentWeapons)
        //     {
        //         FireWeapon(weapon); 
        //     }
        //     player = GameObject.Find("Player").GetComponent<PlayerController>();
        //     float seconds = currentWeapons[0].cooldown * (1 - player.attackSpeed / 100); 
        //     yield return new WaitForSeconds(seconds);
        // }
        if(currentWeapons.Length == 0) 
        {
            Debug.LogError("No weapons in currentWeapons array");
            yield break;  
        }

        while (isFiring)
        {
            GameObject.Find("FireBullet").GetComponent<AudioSource>().Play();
            foreach (Weapon weapon in currentWeapons)
            {
                // get index of current weapon
                int index = System.Array.IndexOf(currentWeapons, weapon);
                FireWeapon(weapon, index); 
                // Debug.Log("weapon" + weapon.weaponName);
            }

            if(!player)
            {
                Debug.LogError("Player object is not assigned or is null");
                yield break; 
            }

            float seconds = currentWeapons[0].cooldown * (1 - player.attackSpeed / 100); 
            yield return new WaitForSeconds(seconds);
        }
    }

    private void FireWeapon(Weapon weapon, int index)
    {
        Transform weaponTransform = playerTransform.Find("Weapons/weapon" + (index + 1));
        LaunchProjectile(weapon, weaponTransform);
    }

    private void LaunchProjectile(Weapon weapon, Transform weaponTransform)
    {
        GameObject proj = Instantiate(playerProjectile, weaponTransform.position, weaponTransform.rotation);
        ProjectileLogic projLogic = proj.AddComponent<ProjectileLogic>();
        projLogic.weaponController = this; 
        projLogic.firedByWeapon = weapon;
    }

    public void StartFiring()
    {
        if (!isFiring && currentWeapons.Length > 0)
        {
            isFiring = true;
            StartCoroutine(AutoFire());
        }
    }

    public void StopFiring()
    {
        if (isFiring)
        {
            StopCoroutine(AutoFire());
            isFiring = false;
        }
    }

    public void UpdateSprite(){
        for (int i = 0; i < currentWeapons.Length; i++)
        {
            // Debug.Log("test");
            Transform weaponTransform = playerTransform.Find("Weapons/weapon" + (i + 1));
            weaponTransform.GetComponent<SpriteRenderer>().sprite = currentWeapons[i].weaponSprite;

            // Debug.Log("weapon" + currentWeapons[i].weaponName);
        }
    }
}