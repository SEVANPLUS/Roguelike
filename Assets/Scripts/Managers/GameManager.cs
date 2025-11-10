using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public List<GameObject> enemies;
    [SerializeField] public float tileWidth = 1;
    [SerializeField] Text characterInfo;
    [SerializeField] GameObject player;
    [SerializeField] GameObject inventory;
    [SerializeField] GameObject equipment;
    void Start()
    {
        inventory.SetActive(false);
        equipment.SetActive(false); 
        TurnsInitialize();
    }

    void Update()
    {
        WindowShowAndHide(KeyCode.Tab, inventory);
        WindowShowAndHide(KeyCode.Q, equipment);
    }

    public void ShowInfo(string info)
    {
        characterInfo.text = info;
        characterInfo.gameObject.SetActive(true);
    }

    public void HideInfo()
    {
        characterInfo.text = "";
        characterInfo.gameObject.SetActive(false);
    }


    void WindowShowAndHide(KeyCode key, GameObject panel)
    {
        if (Input.GetKeyDown(key))
        {
            if (!panel.active)
            {
                panel.SetActive(true);
            }
            else
            {
                panel.SetActive(false);
            }
        }
    }

    public void Log(string info)
    {
        if (LogManager.Instance != null)
        {
            LogManager.Instance.AddLog(info);
        }
    }

    void TurnsInitialize()
    {
        TurnHandler.instance.AddToQueue(player);
        foreach (GameObject enemie in enemies)
        {
            if (enemie != null)
            {
                TurnHandler.instance.AddToQueue(enemie);
            } 
        }
        TurnHandler.instance.StartTurn();
    }

    public bool CanIMoveWithMouse()
    {
        return !inventory.active && !equipment.active;
    }
}
