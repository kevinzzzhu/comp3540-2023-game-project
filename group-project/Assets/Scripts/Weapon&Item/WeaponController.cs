using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour {

    public Weapon currentWeapon;
    public GameObject playerProjectile;  
    private bool isFiring = false;


    public PlayerController player;

    // private float hp;

    private void Start()
    {
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        // hp = player.hp;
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
        while (currentWeapon)
        {
            FireWeapon();
            player = GameObject.Find("Player").GetComponent<PlayerController>();
            float seconds = currentWeapon.cooldown * (1 - player.attackSpeed / 100);
            yield return new WaitForSeconds(seconds);
        }

        isFiring = false;
    }

    private void FireWeapon()
    {
        LaunchProjectile();
    }

    private void LaunchProjectile()
    {
        GameObject proj = Instantiate(playerProjectile, transform.position, transform.rotation);
        ProjectileLogic projLogic = proj.AddComponent<ProjectileLogic>();
        projLogic.weaponController = this; 

    }

    public void StartFiring()
    {
        if (currentWeapon && !isFiring)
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
}