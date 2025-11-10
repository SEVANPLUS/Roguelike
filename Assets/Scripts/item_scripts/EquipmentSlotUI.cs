using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Item equipedItem;
    public Image icon;
    public GameObject highlight;
    [SerializeField] Image background;
    Color backgroundEquipSlot = new Color(1,1,1, 20/255);
    Color backgroundUnEquipSlot = new Color(1,1,1, 10/255);
    [SerializeField] GameObject blockImage;
    EquipmentContextMenuManager equipmentContextMenu;
    public Item EquipedItem 
    {
        get 
        {
            return equipedItem; 
        } 
        set 
        {
            equipedItem = value; 
            ChangeColor();
        }
    }

    private void Awake()
    {
        equipmentContextMenu = FindAnyObjectByType<EquipmentContextMenuManager>();
    }

    private void Start()
    {
        ChangeColor();
    }

    public void Equip(Item newItem)
    {
        if (equipedItem != null)
        {
            UnEquip();
        }
        equipedItem = newItem;
        icon.sprite = newItem.icon;
        PlayerStats.insctance.AddStatsFromEQ(newItem);
        ChangeColor();
    }

    public void UnEquip()
    {
        PlayerStats.insctance.RemoveStatsFromEQ(equipedItem);
        equipedItem = null;
        icon.sprite = null;
        ChangeColor();
    }

    public void SetHighlight(bool highlightON)
    {
        highlight.SetActive(highlightON);
    }

    public bool CanEquip()
    {
        return highlight.active == true;
    }

    public void OnClick()
    {
        if (highlight.active)
        {
            EquipmentManager.Instance.EquipToSelectedSlot(this);
        }
    }

    public void ChangeColor()
    {
        if (equipedItem != null)
        {
            background.color = backgroundEquipSlot;
        }
        else
        {
            background.color = backgroundUnEquipSlot;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            EquipmentManager.Instance.EquipToSelectedSlot(this);
        }
        if (eventData.button == PointerEventData.InputButton.Right && equipedItem != null)
        {
            equipmentContextMenu.ShowMenu(this, Input.mousePosition + new Vector3(90, -50, 0));
        }
    }

}
