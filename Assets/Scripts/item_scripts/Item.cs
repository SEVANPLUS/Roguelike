using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
    head, body, legs, hands, weapon, boot
}

[CreateAssetMenu(fileName = "new item", menuName = "inventory/item")]
public class Item : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public bool isStackAble;
    public int maxCount;
    public bool isEquipment;
    public EquipmentType equipmentType;
    public bool is2handed;

    [Header("Stats")]
    public int addHealth;
    public int addMaxHealth;
    public int addMana;
    public int addMaxMana;

    [Header("EquipmentStats")]
    public int eqSTR;
    public float eqCRIT;
    public int eqDEF;

    public void Use(int useCount)
    {
        FindAnyObjectByType<PlayerStats>().ChangeStats(useCount, addHealth, addMaxHealth, addMana, addMaxMana);
    }
}
