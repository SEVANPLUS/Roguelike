using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    GameManager gm;
    [SerializeField] int maxSlots = 24;
    [SerializeField] GameObject slotPrefab;
    [SerializeField] GameObject inventoryPanel;
    [SerializeField] TMP_Text crit;
    [SerializeField] TMP_Text strength;
    [SerializeField] TMP_Text defense;
    List<Cell> cells = new List<Cell>();

    public int chosenSlotIndex;

    private void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
        InitializedInventory();
        UpdUI();
    }

    public void InitializedInventory()
    {
        while (cells.Count < maxSlots)
        {
            cells.Add(new Cell(null, 0));
        }
    }

    public int FindEmptySlot()
    {
        print(cells.Count);
        for (int i = 0; i < cells.Count; i++)
        {
            if (cells[i].item == null) { return i; }
        }
        return -1;
    }

    public bool AddItem(Item item, int itemCount)
    {
        if (item.isStackAble)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                Cell itemSlot = cells[i];
                if (itemSlot.item == item)
                {
                    if (itemSlot.count < item.maxCount)
                    {
                        if (itemSlot.count + itemCount <= item.maxCount)
                        {
                            itemSlot.count += itemCount;
                            itemCount = 0;
                        }
                        else 
                        {
                            int addToStack = item.maxCount - itemSlot.count;
                            itemCount -= addToStack;
                            itemSlot.count += addToStack;
                            if (itemCount > 0)
                            {
                                int emptyslotIndex = FindEmptySlot();
                                if (emptyslotIndex != -1)
                                {
                                    if (itemCount <= item.maxCount)
                                    {
                                        cells[emptyslotIndex] = new Cell(item, itemCount);
                                        itemCount = 0;
                                    }
                                    else
                                    {
                                        cells[emptyslotIndex] = new Cell(item, item.maxCount);
                                        itemCount -= item.maxCount;
                                    }
                                }
                                else
                                {
                                    gm.Log("Inventory is full!");
                                    return false;
                                }
                            }
                        }
                        break;
                    }
                }
                while (itemCount > 0)
                {
                    int emptyslotIndex = FindEmptySlot();
                    if (emptyslotIndex != -1)
                    {
                        if (itemCount <= item.maxCount)
                        {
                            cells[emptyslotIndex] = new Cell(item, itemCount);
                            itemCount = 0;
                        }
                        else
                        {
                            cells[emptyslotIndex] = new Cell(item, item.maxCount);
                            itemCount -= item.maxCount;
                        }
                    }
                    else
                    {
                        gm.Log("Inventory is full!");
                        return false;
                    }
                }
            }
        }
        else
        {
            int emptyslotIndex = FindEmptySlot();
            if (emptyslotIndex != -1)
            {
                cells[emptyslotIndex] = new Cell(item, itemCount);
            }
            else
            {
                gm.Log("Inventory is full!");
                return false;
            }
        }
        UpdUI();
        return true;
    }
    public void RemoveItem(int count)
    {
        Cell slotToRemove = cells[chosenSlotIndex];
        if (slotToRemove != null)
        {
            if (count <= 0)
            {
                gm.Log($"cant remove {count}");
            }
            else
            {
                gm.Log($"{slotToRemove.item.itemName} was dropped");
                if (slotToRemove.item.isStackAble)
                {
                    slotToRemove.count -= count;
                    if (slotToRemove.count <= 0)
                    {
                        //cells.Remove(slotToRemove);
                        slotToRemove.count = 0;
                        slotToRemove.item = null;
                    }
                }
                else
                {
                    //cells.Remove(slotToRemove);
                    slotToRemove.count = 0;
                    slotToRemove.item = null;
                }
            }
            UpdUI();
        }
    }
    public void UpdUI()
    {
        InventorySlotUI[] slotsUI = inventoryPanel.GetComponentsInChildren<InventorySlotUI>();
        for (int i = 0; i < slotsUI.Length; i++)
        {
            if (i < cells.Count)
            {
                slotsUI[i].SetSlot(cells[i].item, cells[i].count, i);
            }
            else
            {
                slotsUI[i].CleanSlot();
            }
        }
        UpdatePlayerStats();
        //PlayerStats.insctance.UpdatePlayerStats(crit, strength);
    }

    public void UpdatePlayerStats()
    {
        crit.text = $"crit chance = {PlayerStats.insctance.CritChance * 100}%";
        strength.text = $"strength = {PlayerStats.insctance.STR}";
        defense.text = $"defense = {PlayerStats.insctance.DEF}";
    }

    public void SwapSlots(int index1, int index2)
    {
        if (index1 >=0 && index1 < cells.Count && index2 >= 0 && index2 < cells.Count)
        {
            Cell temp = cells[index1];
            cells[index1] = cells[index2];
            cells[index2] = temp;
            UpdUI();
            gm.Log($"{index1} slot swaped with {index2} slot");
        }
    }
}
