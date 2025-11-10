using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


//сделать классы в которых будем наследовать этот 
//создать виртуальную функцию для использования объекта 
//дописывать эту функцию в классах наследуюзих этот
public class Collectable : MonoBehaviour
{
    [SerializeField] Item item;
    bool canPickUp = false;
    GameManager gm;
    [SerializeField] int count;

    private void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
    }

    private void Update()
    {
        if (canPickUp && Input.GetKeyDown(KeyCode.E))
        {
            InventoryManager inventory = FindObjectOfType<InventoryManager>();
            if (inventory != null)
            {
                if (inventory.AddItem(item, count))
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Player")
        {
            gm.ShowInfo("'E' to pick up");
            canPickUp = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name == "Player")
        {
            gm.HideInfo();
            canPickUp = false;
        }   
    }

}
