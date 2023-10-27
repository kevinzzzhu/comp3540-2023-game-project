using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    public WeaponController weaponController = null;
    public Weapon firedByWeapon;
    public GameManager gameManager;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) 
        {
            GameObject.Find("BulletHit").GetComponent<AudioSource>().Play();
            Enemy enemy = collision.GetComponent<Enemy>();

            if (enemy)
            {
                if (weaponController && firedByWeapon)
                {
                    float damage = firedByWeapon.CalculateDamage(weaponController.player.playerAttack, weaponController.player.critical, weaponController.player.criticalDamage);
                    enemy.TakeDamage(damage);

                    gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
                    gameManager.GenerateDamageTxt(damage, this.transform.position);

                    if (firedByWeapon.lifeSteal > 0)
                    {
                        float lifeToSteal = Mathf.Round(damage * ((firedByWeapon.lifeSteal + weaponController.player.lifeSteal)/100));
                        weaponController.player.hp += lifeToSteal;
                    }

                    if (firedByWeapon.knockback > 0)
                    {
                        Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
                        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            rb.AddForce(knockbackDirection * firedByWeapon.knockback, ForceMode2D.Impulse);
                            
                            enemy.Invoke("ResumeChase", 0.5f);

                            


                        }
                    }
                }
            }

            Destroy(gameObject);
        }
    }
}
