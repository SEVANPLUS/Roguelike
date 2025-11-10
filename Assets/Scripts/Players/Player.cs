using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Tilemaps;

public class Player : MonoBehaviour
{

    Vector3 currentTile;
    Vector3 previousTile;
    Vector3Int movementDirection;
    private List<Vector3Int> path = new List<Vector3Int>();

    Tilemap wallTileMap;

    bool wallCollision;
    bool isInMove = false;
    bool canStartMove = false;
    bool waitingForChangeMove = false;
    bool isMovingByPass = false;
    public bool canMove = false;

    private int currentWayPoint = 0;

    [SerializeField] float moveDelay = 0.1f;

    AttackController attackController;
    public PlayerStats playerStats;
    GameManager gm;

    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        wallTileMap = GameObject.Find("Walls").GetComponent<Tilemap>();
        currentTile =  transform.position;
        previousTile = currentTile;
        gm = FindObjectOfType<GameManager>();
        attackController = FindAnyObjectByType<AttackController>();
    }


    void Update()
    {
        MouseMovement();
        MovementInputs();
        if (canMove && !isMovingByPass)
        {
            Movement();
        }
    }

    bool RightSensor(LayerMask layer)
    {
        if (Physics2D.OverlapBox(transform.position + new Vector3(gm.tileWidth, 0, 0), new Vector3(gm.tileWidth, gm.tileWidth, 0), 0, 6))
        {
            return true;
        }
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Wall")
        {
            wallCollision = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Wall")
        {
            wallCollision = false;
        }
    }
    private void Move(Vector3 direction)
    {
        previousTile = wallTileMap.WorldToCell(transform.position);
        Vector3 targetPosition = transform.position + direction;
        Vector3Int targetTile = wallTileMap.WorldToCell(targetPosition);
        if (!wallTileMap.HasTile(targetTile))
        {
            if (!isInMove)
            {
                //EndTurn();
                StartCoroutine(MoveToTile(targetPosition));
            }
        }
        else
        {
            currentTile = previousTile;
        }
    }

    IEnumerator MoveToTile(Vector3 targetPos)
    {
        isInMove = true;
        Vector3 startPos = transform.position;
        float timer = 0;
        while (timer < moveDelay)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, timer / moveDelay);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos;
        attackController.ShowAttackRange();
        isInMove = false;
        currentWayPoint++;
        if (currentWayPoint >= path.Count)
        {
            path.Clear();
            currentWayPoint = 0;
            isMovingByPass = false;
        }
        EndTurn();
    }
    
    void MovementInputs()
    {
        movementDirection = Vector3Int.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKeyDown(KeyCode.W))
        {
            movementDirection += Vector3Int.up;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKeyDown(KeyCode.S))
        {
            movementDirection += Vector3Int.down;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKeyDown(KeyCode.D))
        {
            movementDirection += Vector3Int.right;
        }
        if (Input.GetKey(KeyCode.A) || Input.GetKeyDown(KeyCode.A))
        {
            movementDirection += Vector3Int.left;
        }
        /*if (movementDirection != Vector3Int.zero && !waitingForChangeMove)
        {
            waitingForChangeMove = true;
            Invoke("ChangeCanStartMove", 0.05f);
        }*/
    }
    public void Movement()
    {
        if (movementDirection == Vector3Int.zero || TurnHandler.instance.turnOnDelay)
        {
            return;
        }
        Move(movementDirection);
    }

    private void MouseMovement()
    {
        if (isMovingByPass)
        {
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            Vector3Int targetTile = TileManager.instance.GetTileUnderMouse();
            if (targetTile != Vector3Int.zero)
            {
                List<Vector3Int> newPath = Pathfinder.instance.FindPath(TileManager.instance.GetPlayerPos(gameObject.transform), targetTile);
                if (newPath != null)
                {
                    path = newPath;
                    currentWayPoint = 0;
                    isMovingByPass = true;
                    canMove = true;
                    MoveToNextWayPoint();
                }
                else
                {
                    gm.Log("Path has not been found");
                }
            }
        }
    }

    private void MoveToNextWayPoint()
    {
        if (currentWayPoint >= path.Count || isInMove || path.Count == 0)
        {
            return;
        }
        Vector3Int targetPos = path[currentWayPoint];
        Vector3 targetWorldPos = TileManager.instance.floorTilemap.CellToWorld(targetPos) + new Vector3(0.5f, 0.5f, 0);
        StartCoroutine(MoveToTile(targetWorldPos));
        //currentWayPoint++;
    }

    void ChangeCanStartMove()
    {
        canStartMove = true;
        waitingForChangeMove = false;
    }

    public void AddHealth(int addHealth)
    {
        playerStats.CurrentHealth += addHealth;
        gm.Log($"Restore {addHealth} HP");
        gm.Log($"Current HP : {playerStats.CurrentHealth}");
    }

    public void RemoveHealth(int removeHealth)
    {
        playerStats.CurrentHealth -= removeHealth;
        gm.Log($"Get {removeHealth} DMG");
        gm.Log($"Current HP : {playerStats.CurrentHealth}");
        if (playerStats.CurrentHealth <= 0) Die();
    }

    void Die()
    {
        gm.Log("You died");
    }

    public void TakeTurn()
    {
        canMove = true;
        gm.Log("Player's turn");
        if (path.Count > 0 && currentWayPoint < path.Count && isMovingByPass)
        {
            MoveToNextWayPoint();
        }
        else if (isMovingByPass)
        {
            isMovingByPass = false;
        }
    }

    public void EndTurn()
    {
        canMove = false;
        TurnHandler.instance.StartTurn();
    }
}
