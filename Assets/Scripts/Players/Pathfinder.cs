using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Tilemaps;

public class Pathfinder : MonoBehaviour
{
    public static Pathfinder instance;

    private void Awake()
    {
        if (instance == null) { instance = this; }
        else { Destroy(gameObject); }
    }
    public List<Vector3Int> FindPath(Vector3Int start, Vector3Int target)
    {
        var openSet = new List<Node>();
        var closedSet = new HashSet<Vector3Int>();
        Node startNode = new Node(start, 0, distanceFind(start, target));
        openSet.Add(startNode);
        while (openSet.Count > 0)
        { 
            Node current = GetLowestFCost(openSet);
            openSet.Remove(current);
            closedSet.Add(current.pos);
            if (current.pos == target)
            {
                return ReconstructPath(current);
            }
            foreach (var neighbour in NeighborTiles(current.pos))
            {
                if (closedSet.Contains(neighbour))
                {
                    continue;
                }
                if (!TileManager.instance.GetTile(neighbour))
                {
                    continue;
                }
                int moveCost = current.gCost + 1;
                Node neighborNode = FindNodeInList(openSet, neighbour);
                if (neighborNode != null && moveCost >= neighborNode.gCost)
                {
                    continue;
                }
                int distance = distanceFind(neighbour, target);
                Node newNode = new Node(neighbour, moveCost, distance) { previousNode = current };
                openSet.Add(newNode);
            }
        }
        return null;
    }
    //доделать начальный узел + найти в OPENSET узел с наиманьшим FCOST и выполнять движение в сторону цели от него после чего добавить новый узел
    private int distanceFind(Vector3Int a, Vector3Int b)
    {
        return (int)(MathF.Abs(a.x - b.x) + MathF.Abs(a.y - b.y));
    }

    private Node GetLowestFCost(List<Node> nodes)
    {
        Node lowest = null;
        foreach (Node node in nodes)
        {
            if (lowest == null)
            {
                lowest = node;
            }
            else if (node.fCost < lowest.fCost)
            {
                lowest = node;
            }
        }
        return lowest;
    }
    private List<Vector3Int> ReconstructPath(Node node)
    {
        List<Vector3Int> path = new List<Vector3Int>();
        while (node != null)
        {
            path.Add(node.pos);
            node = node.previousNode;
        }
        path.Reverse();
        return path;
    }

    IEnumerable<Vector3Int> NeighborTiles(Vector3Int pos)
    {
        List<Vector3Int> neighbours = new List<Vector3Int>
        {
            pos + Vector3Int.up,
            pos + Vector3Int.down,
            pos + Vector3Int.left,
            pos + Vector3Int.right,
            pos + new Vector3Int(1, 1, 0),
            pos + new Vector3Int(-1, 1, 0),
            pos + new Vector3Int(-1, -1, 0),
            pos + new Vector3Int(1, -1, 0),
        };
        foreach (var neighbor in neighbours)
        {
            if (TileManager.instance.GetTile(neighbor) != null && !IsItWall(neighbor))
            {

                yield return neighbor;
            } 
        }
    }

    private bool IsItWall(Vector3Int pos)
    {
        TileBase tile = TileManager.instance.GetTile(pos);
        return tile != null && tile.name.Contains("Walls");
    }

    private Node FindNodeInList(List<Node> nodes, Vector3Int pos)
    {
        foreach (Node node in nodes)
        {
            if (node.pos == pos) { return node; }
        }
        return null;
    }

    //рассчет дистанции должен возвращать целое число
    private class Node : IComparable<Node>
    {
        public Vector3Int pos;
        public int gCost;
        public int fCost;
        public Node previousNode;

        public Node(Vector3Int position, int gCost_, int hCost_)
        {
            pos = position;
            gCost = gCost_;
            fCost = gCost_ + hCost_;
        }

        public int CompareTo(Node other)
        {
            return fCost.CompareTo(other.fCost);
        }
    }
}
