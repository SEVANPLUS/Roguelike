using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    InventorySlotUI currentItemToEquip;
    public static EquipmentManager Instance;
    InventoryManager inventoryManager;
    public EquipmentSlotUI[] headSlots;
    public EquipmentSlotUI[] weaponSlots;
    public EquipmentSlotUI[] legsSlots;
    public EquipmentSlotUI[] bootSlots;
    public EquipmentSlotUI[] bodySlots;
    public EquipmentSlotUI[] handSlots;
    List<EquipmentSlotUI> highlightedSlots = new List<EquipmentSlotUI>();


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        inventoryManager = GetComponent<InventoryManager>();
    } 

    void ClearHighlight()
    {
        foreach (var slot in highlightedSlots)
        {
            slot.SetHighlight(false);
        }
        highlightedSlots.Clear();
    }

    public void HighleightValidSlots(Item item, bool highlight)
    {
        ClearHighlight();
        List<EquipmentSlotUI> validSlots = GetValidSlots(item);
        if (validSlots == null)
        {
            return;
        }
        foreach (var slot in validSlots)
        {
            slot.SetHighlight(highlight);
            if (highlight)
            {
                highlightedSlots.Add(slot);
            }
        }
    }

    public void EquipToSelectedSlot(EquipmentSlotUI targetSlot)
    {
        if (this.currentItemToEquip == null || this.currentItemToEquip.item == null)
        {
            return;
        }
        Item currentItemToEquip = this.currentItemToEquip.item;
        if (targetSlot.CanEquip())
        {
            if (weaponSlots.Contains(targetSlot))
            {

                Check2HandedWeaponEquip(weaponSlots[0], currentItemToEquip.is2handed);
                Check2HandedWeaponEquip(weaponSlots[1], currentItemToEquip.is2handed);
                if (!currentItemToEquip.is2handed)
                {
                    if (targetSlot.EquipedItem != null)
                    {
                        inventoryManager.AddItem(targetSlot.EquipedItem, 1);
                    }
                }
            }
            else
            {
                if (targetSlot.EquipedItem != null)
                {
                    
                    inventoryManager.AddItem(targetSlot.EquipedItem, 1);
                }
            } 
            targetSlot.Equip(currentItemToEquip);
            this.currentItemToEquip.CleanSlot();
            inventoryManager.RemoveItem(1);
        }
        ClearHighlight();
        this.currentItemToEquip = null;
    }

    List<EquipmentSlotUI> GetValidSlots(Item item)
    {
        if (!item.isEquipment)
        {
            return null;
        }
        List<EquipmentSlotUI> validSlots = new List<EquipmentSlotUI>();
        switch (item.equipmentType)
        {
            case EquipmentType.head: AddValidSlotsToList(headSlots, validSlots); break;
            case EquipmentType.body: AddValidSlotsToList(bodySlots, validSlots); break;
            case EquipmentType.boot: AddValidSlotsToList(bootSlots, validSlots); break;
            case EquipmentType.hands: AddValidSlotsToList(handSlots, validSlots); break;
            case EquipmentType.legs: AddValidSlotsToList(legsSlots, validSlots); break;
            case EquipmentType.weapon: AddValidSlotsToList(weaponSlots, validSlots); break;
        }
        return validSlots;
    }

    void AddValidSlotsToList(EquipmentSlotUI[] equipmentSlots, List<EquipmentSlotUI> validSlots)
    {
        foreach (EquipmentSlotUI equipmentSlot in equipmentSlots)
        {
            validSlots.Add(equipmentSlot);
        }
    }

    public void EquipItem(InventorySlotUI inventorySlot)
    {
        if (inventorySlot == null || inventorySlot.item == null)
        {
            return;
        }
        Item itemToEquip = inventorySlot.item;
        EquipmentSlotUI targetSlot = FindEquipSlot(itemToEquip);
    }

    public EquipmentSlotUI FindEquipSlot(Item item)
    {
        switch (item.equipmentType)
        {
            case EquipmentType.head: return CheckSlots(headSlots);
            case EquipmentType.body: return CheckSlots(weaponSlots);
            case EquipmentType.boot: return CheckSlots(bootSlots);
            case EquipmentType.weapon: return CheckSlots(weaponSlots);
            case EquipmentType.hands: return CheckSlots(handSlots);
            case EquipmentType.legs: return CheckSlots(legsSlots);
            default: return null;
        }
    }

    public EquipmentSlotUI CheckSlots(EquipmentSlotUI[] slots)
    {
        foreach (EquipmentSlotUI slot in slots)
        {
            if (slot.EquipedItem == null)
            {
                return slot;
            }
        }
        return null;
    }

    public void SetCurrentItemToEquip(InventorySlotUI slot)
    {
        currentItemToEquip = slot;
    }

    void Check2HandedWeaponEquip(EquipmentSlotUI weaponSlot, bool is2handed)
    {
        Item slotItem = weaponSlot.EquipedItem;
        if (slotItem != null)
        {
            if (slotItem.is2handed)
            {
                inventoryManager.AddItem(slotItem, 1);
                weaponSlot.UnEquip();
                return;
            }
            if (is2handed)
            {
                inventoryManager.AddItem(slotItem, 1);
                weaponSlot.UnEquip();
            }
        }
        
    }

}
