using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;

// создавать по текстовому поле в панеле характеристик foreach характеристики 

public class PlayerStats : MonoBehaviour 
{
    public static PlayerStats insctance;

    [SerializeField] int maxmaxHP = 100;
    [SerializeField] int maxHP = 10;
    [SerializeField] int currentHP = 3;
    [SerializeField] int currentMP = 5;
    [SerializeField] int maxMP = 5;
    [SerializeField] int maxmaxMP = 100;
    [SerializeField] int strength = 1;
    [SerializeField] float crit = 0.01f;
    [SerializeField] int defense = 1;

    [SerializeField] Slider hpSlider;
    [SerializeField] Slider mpSlider;

    [SerializeField] TMP_Text hpText;
    [SerializeField] TMP_Text mpText;

    InventoryManager inventoryManager;

    public int MaxHealth
    {
        get
        {
            return maxHP;
        }
        set
        {
            if (value > 0 && value <= maxmaxHP) maxHP = value;
            else if (value > maxmaxHP)
            {
                maxHP = maxmaxHP;
            }
            else if (value <= 0)
            {
                maxHP = 1;
            }
            //hpSlider.maxValue = maxHP;
        }
        
    }
    public int CurrentHealth
    {
        get
        {
            return currentHP;
        }
        set
        {
            if (value <= maxHP && value > 0)
            {
                currentHP = value;
            }
            else if (value > maxHP)
            {
                currentHP = maxHP;
            }
            else if (value < 0)
            {
                currentHP = 0;
            }
            //hpSlider.value = currentHP;
        }
    }
    public int MaxMana
    {
        get
        {
            return maxMP;
        }
        set
        {
            if (value > 0 && value <= maxmaxMP) maxMP = value; 
            else if (value > maxmaxMP)
            {
                maxMP = maxmaxMP;
            }
            else if (value <= 0)
            {
                maxMP = 1;
            }
            //mpSlider.maxValue = maxMP;
        }
    }
    public int CurrentMana
    {
        get
        {
            return currentMP;
        }
        set
        {
            if (value <= maxMP && value > 0)
            {
                currentMP = value;
            }
            else if (value > maxMP)
            {
                currentMP = maxMP;
            }
            else if (value < 0)
            {
                currentMP = 0;
            }
            //mpSlider.value = currentMP;
        }
    }

    public float CritChance
    {
        get
        {
            return crit;
        }
        set
        {
            if (value <= 0)
            {
                crit = 0.01f;
            }
            else if (value > 1)
            {
                crit = 1;
            }
            else
            {
                crit = (float)Math.Round(value, 2);
            }
        }
    }

    public int STR { get { return strength; } set { strength = value; } }

    public int DEF { get { return defense; } set { defense = value; } }

    private void Awake()
    {
        if (insctance == null)
        {
            insctance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        inventoryManager = FindAnyObjectByType<InventoryManager>();
        SliderUpdate();
    }

    public void ChangeStats(int useCount,int addHealth, int addMaxHealth, int addMana, int addMaxMana)
    {
        Task firstTask = Task.Run(() => ChangeMaxStats(useCount, addMaxHealth, addMaxMana));
        firstTask.Wait();
        Task secondTask = Task.Run(() => ChangeCurrentStats(useCount, addHealth, addMana));
        secondTask.Wait();
        SliderUpdate();
    }

    void ChangeMaxStats(int useCount, int addMaxHealth, int addMaxMana)
    {
        MaxHealth += addMaxHealth * useCount;
        MaxMana += addMaxMana * useCount;
    }

    void ChangeCurrentStats(int useCount, int addHealth, int addMana)
    {
        CurrentHealth += addHealth * useCount;
        CurrentMana += addMana * useCount;
    }

    /*public void UpdatePlayerStats(TMP_Text critChance_, TMP_Text strength_)     
    {
        critChance_.text = $"crit chance = {CritChance * 100}%";
        strength_.text = $"strength = {strength}";
    }*/

    void SliderUpdate()
    {
        hpSlider.maxValue = MaxHealth;
        mpSlider.maxValue = MaxMana;
        hpSlider.value = CurrentHealth;
        mpSlider.value = CurrentMana;
        hpText.text = $"{CurrentHealth}/{MaxHealth}";
        mpText.text = $"{CurrentMana}/{MaxMana}";
    }

    public void AddStatsFromEQ(Item item)
    {
        CritChance += item.eqCRIT;
        strength += item.eqSTR;
        defense += item.eqDEF;
        inventoryManager.UpdatePlayerStats();
    }

    public void RemoveStatsFromEQ(Item item)
    {
        CritChance -= item.eqCRIT;
        strength -= item.eqSTR;
        defense -= item.eqDEF;
        inventoryManager.UpdatePlayerStats();
    }
}
