using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileManager : MonoBehaviour
{
    [SerializeField] GameObject outlinePrefab;
    [SerializeField] Transform gridContainer;
    [SerializeField] public Tilemap floorTilemap;
    public static TileManager instance ;
    Dictionary<Vector3Int, TileBase> tiles = new Dictionary<Vector3Int, TileBase>();
    Color highlightColor = Color.red;
    List<GameObject> outlineObjects = new List<GameObject>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        GameObject[] tileParents = new GameObject[gridContainer.childCount];
        for (int i = 0; i < gridContainer.childCount; i++)
        {
            tileParents[i] = gridContainer.GetChild(i).gameObject;
        }
        InitializeTiles(floorTilemap.transform);
;        /*foreach (GameObject tileParent in tileParents)
        {
            if (tileParent.name != "Walls")
            {
                InitializeTiles(tileParent.transform);
            }
        }*/
        FindAnyObjectByType<AttackController>().ShowAttackRange();
    }

    private void InitializeTiles(Transform tilesParent)
    {
        if (tilesParent == null)
        {
            return;
        }
        Tilemap tilemap = tilesParent.GetComponent<Tilemap>();
        if (tilemap == null) { return; }
        BoundsInt bounds = tilemap.cellBounds;
        foreach (var position in bounds.allPositionsWithin)
        {
            TileBase currentTile = tilemap.GetTile(position);
            if (currentTile != null)
            {
                tiles[position] = currentTile;
            }
        }
        
    }

    public TileBase GetTile(Vector3Int pos)
    {
        return tiles.ContainsKey(pos)? tiles[pos] : null;
    }

    public Vector3Int GetTileUnderMouse()
    {
        if (floorTilemap == null)
        {
            return Vector3Int.zero;
        }
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 worldPos = ray.origin;
        return floorTilemap.WorldToCell(worldPos);
    }

    public void HighlightTiles(List<Vector3Int> highlightedTiles)
    {
        ResetTileHighlight();
        foreach (var tile in highlightedTiles)
        {
            if (tiles.ContainsKey(tile))
            {
                GameObject clonePrefab = Instantiate(outlinePrefab, floorTilemap.CellToWorld(tile), Quaternion.identity);
                clonePrefab.transform.parent = transform;
                outlineObjects.Add(clonePrefab);
            }
        }
    }

    public void ResetTileHighlight()
    {
        foreach (var highlight in outlineObjects)
        {
            Destroy(highlight);
        }
        outlineObjects.Clear();
    }

    public Vector3Int GetPlayerPos(Transform playerTransform)
    {
        if (floorTilemap == null) { return Vector3Int.zero; }
        Vector3 worldPlayerPosition = playerTransform.position;
        Vector3Int tilePlayerPosition = floorTilemap.WorldToCell(worldPlayerPosition);
        return tilePlayerPosition;
    }
}
