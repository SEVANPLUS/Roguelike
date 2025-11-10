using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentContextMenuManager : MonoBehaviour
{
    EquipmentSlotUI activeSlot;
    [SerializeField] GameObject equipmentContextMenu;
    InventoryManager inventoryManager;

    private void Start()
    {
        inventoryManager = FindAnyObjectByType<InventoryManager>();
        equipmentContextMenu.SetActive(false);
    }

    public void ShowMenu(EquipmentSlotUI slotUI, Vector2 pos)
    {
        activeSlot = slotUI;
        equipmentContextMenu.transform.position = pos;
        equipmentContextMenu.SetActive(true);
    }

    public void UnEquipButton()
    {
        inventoryManager.AddItem(activeSlot.EquipedItem, 1);
        activeSlot.UnEquip();
        activeSlot = null;
        equipmentContextMenu.SetActive(false);
    }
    
}
