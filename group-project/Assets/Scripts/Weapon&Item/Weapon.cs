using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon", order = 0)]
public class Weapon : ScriptableObject {
    
    public Sprite weaponSprite;
    public string weaponName;
    public string weaponSpecialSkill;
    public string weaponDescription;
    public Rarity rarity;

    public float damage;
    public float criticalChance;
    public float criticalDamage;
    public float cooldown;

    public float knockback;
    public float range;

    public float lifeSteal;

    public float price;
    public bool IsCriticalHit(float playerCriticalChance)

    {
        int randInt = Random.Range(0, 101);
        return randInt <= criticalChance + playerCriticalChance;

    }
    public float CalculateDamage(float playerDamage, float playerCriticalChance, float playerCriDamage)

    {
        if (IsCriticalHit(playerCriticalChance))

        {
            return Mathf.Round((damage + playerDamage) * ((criticalDamage + playerCriDamage - 100) / 100)); 
        }   

        return damage + playerDamage;

    }

    public Dictionary<string, float> GetNonZeroFields()
    {
        FieldInfo[] fields = this.GetType().GetFields();

        // Create a dictionary to store the field names and their corresponding non-zero values
        var nonZeroFields = new Dictionary<string, float>();

        foreach (FieldInfo field in fields)
        {
            if (field.FieldType == typeof(float) && field.Name != "price")
            {
                float value = (float)field.GetValue(this);
                if (System.Math.Abs(value) > float.Epsilon)
                {
                    nonZeroFields[field.Name] = value;
                }
            }
        }

        return nonZeroFields;
    }
}
