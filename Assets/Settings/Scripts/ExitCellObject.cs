using UnityEngine;
using UnityEngine.Tilemaps;

public class ExitCellObject : CellObject
{
    public Tile EndTile;
    private Tile m_OriginalTile;

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);
        //GameManager.Instance.BoardManager.SetCellTile(coord, EndTile);
        m_OriginalTile = (Tile)GameManager.Instance.BoardManager.GetCellTile(coord);

    }

    public override void PlayerEntered()
    {
        Debug.Log("Reached the exit cell");
        GameManager.Instance.NewLevel();

    }
}