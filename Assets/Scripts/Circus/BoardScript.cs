using UnityEngine;

public class BoardScript : MonoBehaviour
{
    // All tiles in the order the players walk over them, the first one is the start
    public TileScript[] tiles;

    void Awake()
    {
        // If the list was not filled in the Inspector, the child tiles are used in their order
        if (tiles == null || tiles.Length == 0)
            tiles = GetComponentsInChildren<TileScript>();

        for (int i = 0; i < tiles.Length; i++)
            tiles[i].index = i;
    }

    public int LastIndex
    {
        get { return tiles.Length - 1; }
    }

    public TileScript GetTile(int index)
    {
        return tiles[Mathf.Clamp(index, 0, LastIndex)];
    }
}
