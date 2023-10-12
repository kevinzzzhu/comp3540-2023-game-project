using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Item", order = 0)]
public class Item : ScriptableObject
{

    public Sprite itemSprite;
    public string itemName;
    public string itemDetail;

    public Rarity rarity;
    public float hp;

    public float damage;

    public float speed;
    public float attackSpeed;
    public float knockback;
    public float range;
    public float critChance;
    public float critDamage;

    public float lifeSteal;

    public float price;
}
