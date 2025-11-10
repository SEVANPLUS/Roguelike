using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Cell
{
    public Item item;
    public int count;
    public Cell(Item item, int count)
    {
        this.item = item;
        this.count = count;
    }
}
