using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float attackRNG;
    float moveSpeed = 1f;

    [SerializeField] int damage;
    int currentWayPointIndex;

    List<Vector3Int> pathToPlayer = new List<Vector3Int>();

    Pathfinder pathfinder; 
    Player player;
    TileManager tileManager;
    GameManager gm;

    private void Start()
    {
        pathfinder = Pathfinder.instance;
        player = FindAnyObjectByType<Player>();
        tileManager = TileManager.instance;
        gm = FindAnyObjectByType<GameManager>();
    }

    private void Update()
    {
        CheckEnemyAttackRange();
        //MoveToPlayer();
    }

    void CheckEnemyAttackRange()
    {
        Vector3Int playerPos = tileManager.GetPlayerPos(player.transform);
        Vector3Int enemyPos = tileManager.GetPlayerPos(transform);
        float distance = Vector3.Distance(enemyPos, playerPos);
        if (distance <= attackRNG)
        {
            print("player is in attack range");
            player.RemoveHealth(damage);
        }
    }

    void MoveToPlayer()
    {
        if (pathToPlayer.Count == 0 || currentWayPointIndex >= pathToPlayer.Count)
        {
            TurnHandler.instance.StartTurn();
            return;
        }
        Vector3Int targetPos = pathToPlayer[currentWayPointIndex];
        Vector3 targetWorldPos = tileManager.floorTilemap.CellToWorld(targetPos) + new Vector3(0.5f, 0.5f, 0);
        //float speed = MoveDistance(transform.position, targetWorldPos);
        //transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, speed);
        transform.position = targetWorldPos;
        currentWayPointIndex++;
        TurnHandler.instance.StartTurn();
    }

    public float MoveDistance(Vector3 startPoint, Vector3 endPoint)
    {
        float distance = Vector3.Distance(startPoint, endPoint);
        if (distance > 1.1f)
        {
            return moveSpeed * Mathf.Sqrt(2);
        }
        else
        {
            return moveSpeed;
        }
    }

    void BuildPathToPLayer()
    {
        Vector3Int playerPos = tileManager.GetPlayerPos(player.transform);
        Vector3Int enemyPos = tileManager.GetPlayerPos(transform);
        pathToPlayer = pathfinder.FindPath(enemyPos, playerPos);
        if (pathToPlayer != null)
        {
            currentWayPointIndex = 0;
        }
        else
        {
            print("can't found path");
        }
    }

    public void TakeEnemyTurn()
    {
        gm.Log("Enemy's turn");
        CheckEnemyAttackRange();
        BuildPathToPLayer();
        if (pathToPlayer.Count > 0 && currentWayPointIndex < pathToPlayer.Count)
        {
            MoveToPlayer();
        }
        else
        {
            TurnHandler.instance.StartTurn();
        }
    }
}
