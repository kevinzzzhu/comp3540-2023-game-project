using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    public WeaponController weaponController = null;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) 
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy)
            {
                if (weaponController)
                {
                    float damage = weaponController.currentWeapon.CalculateDamage();
                    bool critical = weaponController.currentWeapon.IsCriticalHit();
                    enemy.TakeDamage(damage, critical);

                    if (weaponController.currentWeapon.lifeSteal > 0)
                    {
                        float lifeToSteal = damage * weaponController.currentWeapon.lifeSteal;
                        weaponController.player.hp += lifeToSteal;
                    }

                    if (weaponController.currentWeapon.knockback > 0)
                    {
                        // Vector2 knockbackDirection = (enemy.transform.position - transform.position).normalized;
                        Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
                        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            rb.AddForce(knockbackDirection * weaponController.currentWeapon.knockback, ForceMode2D.Impulse);

                        }
                        // enemy.GetComponent<Rigidbody2D>().AddForce(knockbackDirection * weaponController.currentWeapon.knockback, ForceMode2D.Impulse);
                    }
                }


            }

            Destroy(gameObject);
        }
    }
}
