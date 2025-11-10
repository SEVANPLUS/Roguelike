using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public enum InteractionsWithItems
{
    use, delete, equip
}

public class ContextMenuManager : MonoBehaviour
{
    [SerializeField] GameObject contextItemMenu;
    [SerializeField] TMP_InputField countInputField;
    [SerializeField] GameObject equipButton;
    [SerializeField] GameObject useButton;
    InventorySlotUI activeSlot;
    InventoryManager inventoryManager;
    RectTransform contextmenuTransform;
    RectTransform canvasTransform;
    RectTransform countMenuTransofrm;
    EquipmentManager equipmentManager;
    Vector2 mousePos;
    InteractionsWithItems interactionType;
    
    void Start()
    {
        equipmentManager = FindAnyObjectByType<EquipmentManager>();
        inventoryManager = FindAnyObjectByType<InventoryManager>();
        countMenuTransofrm = contextItemMenu.transform.Find("countPanel").GetComponent<RectTransform>();
        contextItemMenu.SetActive(false);
        canvasTransform = GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<RectTransform>();
        contextmenuTransform = contextItemMenu.GetComponent<RectTransform>();
    }


    void Update()
    {
        if (Input.GetMouseButtonDown(0) && contextItemMenu.active)
        {
            mousePos = Input.mousePosition;
            if (!IsMouseInMenu(contextmenuTransform) && !IsMouseInMenu(countMenuTransofrm))
            {
                countMenuTransofrm.gameObject.SetActive(false);
                contextItemMenu.SetActive(false);
            }
        }
    }

    public void ShowMenu(InventorySlotUI slotUI, Vector2 pos)
    {
        activeSlot = slotUI;
        if (activeSlot.item.isEquipment)
        {
            equipButton.SetActive(true);
            useButton.SetActive(false);
        }
        else
        {
            equipButton.SetActive(false);
            useButton.SetActive(true);
        }
        contextItemMenu.transform.position = pos;
        contextItemMenu.SetActive(true);
    }

    public void UseItem()
    {
        
        ShowCountPanel(InteractionsWithItems.use);
    }

    public void DestroyItem()
    {
        if (activeSlot.item.isStackAble)
        {
            ShowCountPanel(InteractionsWithItems.delete);
        }
        else
        {
            interactionType = InteractionsWithItems.delete;
            DoneButton();
        }
        
    }

    public void StartEquipmentSelection()
    {
        if (activeSlot != null && activeSlot.item != null)
        {
            contextItemMenu.SetActive(false);
        }
    }


    public void DoneButton()
    {
        if (activeSlot != null)
        {
            string inputFieldData = countInputField.text;
            countMenuTransofrm.gameObject.SetActive(false);
            int itemCount = 0;
            if (!string.IsNullOrEmpty(inputFieldData) && inputFieldData.All(char.IsDigit) && activeSlot.item.isStackAble)
            { 
                itemCount = int.Parse(inputFieldData);
                if (itemCount > activeSlot.itemCount)
                {
                    itemCount = activeSlot.itemCount;
                }
            }
            else if (!activeSlot.item.isStackAble)
            {
                itemCount = 1;
            }
            if (interactionType == InteractionsWithItems.use)
            {
                activeSlot.item.Use(itemCount);
                print($"{activeSlot.GetItemName()} has been used");
            }
            else if (interactionType == InteractionsWithItems.delete)
            {
                print($"{activeSlot.GetItemName()} has been destroyed");
            }
            inventoryManager.RemoveItem(itemCount);
            contextItemMenu.SetActive(false);
        }
    }

    bool IsMouseInMenu(RectTransform menuTransform)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(menuTransform, mousePos, null);
    }

    void ShowCountPanel(InteractionsWithItems newInteractionType)
    {
        countMenuTransofrm.gameObject.SetActive(true);
        interactionType = newInteractionType;
    }

    
    public void Equip()
    {
        if (activeSlot != null && activeSlot.item != null)
        {
            equipmentManager.HighleightValidSlots(activeSlot.item, true);
            equipmentManager.SetCurrentItemToEquip(activeSlot);
            contextItemMenu.SetActive(false);
        }
    }

}
