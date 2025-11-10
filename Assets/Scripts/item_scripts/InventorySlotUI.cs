using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using System;

public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    ContextMenuManager contextMenu;
    public Item item;
    public int itemCount;
    public Image icon;
    public TMP_Text countText;
    InventoryManager inventoryManager;
    public int slotIndex;
    bool isDragging = false;
    CanvasGroup canvasGroup;
    RectTransform rectTransfrom;
    public GameObject iconDrag;
    static InventorySlotUI dragSlot;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Start()
    {
        rectTransfrom = GetComponent<RectTransform>();
        inventoryManager = FindObjectOfType<InventoryManager>();
        contextMenu = FindAnyObjectByType<ContextMenuManager>();
    }

    public void SetSlot(Item newItem, int newCount, int index)
    {
        item = newItem;
        itemCount = newCount;
        slotIndex = index;
        if (icon != null)
        {
            if (newItem != null && newItem.icon != null)
            {
                icon.sprite = newItem.icon;
                icon.enabled = true;
            }
            else
            {
                icon.sprite = null;
                icon.enabled = false;
            }
        }
        if (countText != null) { countText.text = newItem != null && newItem.isStackAble ? newCount.ToString() : ""; }
    }

    public void CleanSlot()
    {
        icon.sprite = null;
        icon.enabled = false;
        countText.text = "";
        item = null;
        itemCount = 0;
    }

    public string GetItemName()
    {
        return item != null ? item.itemName : "none";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right && item != null)
        {
            contextMenu.ShowMenu(this, Input.mousePosition + new Vector3(90, -50, 0));
            inventoryManager.chosenSlotIndex = slotIndex;
        }
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (icon.sprite == null) { return; }
        isDragging = true;
        dragSlot = this;
        CreateDragIcon(eventData);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.7f;
    }

    public void CreateDragIcon(PointerEventData eventData)
    {
        iconDrag = new GameObject("dragIcon");
        Canvas canvas = GetComponentInParent<Canvas>();
        iconDrag.transform.SetParent(canvas.transform, false); 
        iconDrag.layer = gameObject.layer;
        RectTransform iconDragTransfrom = iconDrag.AddComponent<RectTransform>();
        iconDragTransfrom.sizeDelta = icon.GetComponent<RectTransform>().sizeDelta;
        iconDragTransfrom.position = eventData.position;
        Image dragImage = iconDrag.transform.AddComponent<Image>();
        dragImage.sprite = item.icon;
        dragImage.color = Color.white;
        CanvasGroup dragCanvasGroup = iconDrag.AddComponent<CanvasGroup>();
        dragCanvasGroup.blocksRaycasts = false;
        dragCanvasGroup.interactable = false;
        dragCanvasGroup.alpha = 0.7f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) { return; }
        iconDrag.GetComponent<RectTransform>().position = Input.mousePosition;
    }

    
    public void OnEndDrag(PointerEventData eventData)
    {
        //CloseDrag();
        if (!isDragging) { return; }
        canvasGroup.alpha = 1.0f;
        canvasGroup.blocksRaycasts = true;
        isDragging = false;
        InventorySlotUI targetSlot = GetSlotUnderMouse();
        if (targetSlot != null && targetSlot != this)
        {
            inventoryManager.SwapSlots(slotIndex, targetSlot.slotIndex);
            print($"swap {slotIndex}");
        }
        if (iconDrag != null) { Destroy(iconDrag); iconDrag = null; }
        dragSlot = null;
    }

    public InventorySlotUI GetSlotUnderMouse()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);
        foreach (RaycastResult result in results)
        {
            InventorySlotUI slot = result.gameObject.GetComponent<InventorySlotUI>();
            if (slot != null && slot != this)
            {
                return slot;
            }
        }
        return null;
    }
}
