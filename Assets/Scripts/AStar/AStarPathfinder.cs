using System;
using UnityEngine;

public class AStarPathfinder : MonoBehaviour
{
    [SerializeField] private int width = 20;
    [SerializeField] private int height = 15;
    [SerializeField] private float cellSize = 1f;


    [SerializeField] private LayerMask obstacleMask;

    private Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public Vector2Int WorldToCell(Vector3 position)
    {
        return new Vector2Int(
            Mathf.FloorToInt((position.x - transform.position.x) / cellSize),
            Mathf.FloorToInt((position.y - transform.position.y) / cellSize)
        );
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return transform.position + new Vector3(
            (cell.x + 0.5f) * cellSize,
            (cell.y + 0.5f) * cellSize,
            0
        );
    }

    public bool IsWalkable(Vector2Int cell)
    {
        if(cell.x < 0 || cell.x >= width ||
            cell.y < 0 || cell.y >= height)
        {
            return false;
        }

        Vector3 position = CellToWorld(cell);

        Collider2D obstacle = Physics2D.OverlapCircle(
            position,
            cellSize * 0.3f,
            obstacleMask
        );

        return obstacle == null;
    }
}
