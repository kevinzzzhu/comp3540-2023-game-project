using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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

    // get all non-zero fields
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
