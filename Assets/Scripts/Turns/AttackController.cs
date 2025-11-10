using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class AttackController : MonoBehaviour
{
    public int attackRadius;

    public void ShowAttackRange()
    {
        TileManager.instance.ResetTileHighlight();
        List<Vector3Int> attackTiles = GetAttackRange(TileManager.instance.GetPlayerPos(gameObject.transform));
        TileManager.instance.HighlightTiles(attackTiles);
        //доделать подсветку тайлов и сделать текстовое поле для логирование информации, чтобы не занимать консоль
    }

    public List<Vector3Int> GetAttackRange(Vector3Int playerPos)
    {
        List<Vector3Int> range = new List<Vector3Int>();
        for (int x = -attackRadius; x<=attackRadius; x++)
        {
            for (int y = -attackRadius; y <= attackRadius; y++)
            {
                Vector3Int offset = new Vector3Int(x, y, 0);
                Vector3Int targetPos = playerPos + offset;
                float distance = Vector3.Distance(playerPos, targetPos); 
                if (distance <= attackRadius)
                {
                    range.Add(targetPos);
                }
            } 
        }
        return range;
    }
}
