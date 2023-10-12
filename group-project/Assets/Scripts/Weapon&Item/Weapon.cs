using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon", order = 0)]
public class Weapon : ScriptableObject {
    
    public Sprite weaponSprite;
    public string weaponName;
    public string weaponSpecialSkill;

    public Rarity rarity;

    public float damage;
    public float cooldown;

    public float knockback;
    public float range;

    public float lifeSteal;

    public float price;
}
