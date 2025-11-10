using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnHandler : MonoBehaviour

{   
    Queue<GameObject> turnQueue = new Queue<GameObject>();
    public static TurnHandler instance;
    bool isCoroutineRunning = false;
    public bool turnOnDelay = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddToQueue(GameObject obj)
    {
        turnQueue.Enqueue(obj);
    }

    //надо изменить функцию StartTurn()
    
    public void StartTurn()
    {
        StartCoroutine(TurnCoroutine());
    }

    IEnumerator TurnCoroutine()
    {
        isCoroutineRunning = true;
        yield return new WaitForSeconds(0.1f);
        if (turnQueue.Count > 0)
        {
            GameObject currentObj = turnQueue.Dequeue();
            turnQueue.Enqueue(currentObj);
            if (currentObj.CompareTag("Player"))
            {
                Player player = currentObj.GetComponent<Player>();
                if (player != null) { player.TakeTurn(); }
            }   
            else if (currentObj.CompareTag("Enemy"))
            {
                Enemy enemy = currentObj.GetComponent<Enemy>();
                if (enemy != null) enemy.TakeEnemyTurn();
            }
        }
        yield return new WaitForSeconds(0.1f);
        isCoroutineRunning = false;
    }
}
