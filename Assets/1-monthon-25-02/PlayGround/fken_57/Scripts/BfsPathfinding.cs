using System.Collections.Generic;
using UnityEngine;

public class BfsPathfinding : MonoBehaviour
{
    // グリッド情報と座標を外部から受け取る
    public int[,] grid;
    public Vector2Int playerPos;
    public Vector2Int enemyPos;
    
    // 上下左右の移動方向
    Vector2Int[] directions = {
        new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 0), new Vector2Int(-1, 0)
    };

    /// <summary>
    /// BfsPathfindingスクリプトを初期化する
    /// </summary>
    public void Setup(int[,] map, Vector2Int player, Vector2Int enemy)
    {
        this.grid = map;
        this.playerPos = player;
        this.enemyPos = enemy;
    }

    /// <summary>
    /// BFSアルゴリズムを使って最短経路を探索する
    /// </summary>
    public List<Vector2Int> FindPath()
    {
        if (grid == null)
        {
            Debug.LogError("Grid is not initialized.");
            return null;
        }

        int width = grid.GetLength(0);
        int height = grid.GetLength(1);
        bool[,] visited = new bool[width, height];
        Vector2Int[,] parent = new Vector2Int[width, height];
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        // スタート地点をキューに追加
        queue.Enqueue(enemyPos);
        visited[enemyPos.x, enemyPos.y] = true;
        parent[enemyPos.x, enemyPos.y] = new Vector2Int(-1, -1); // 始点には親はいない

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            // ゴールに到達したら探索を終了
            if (current == playerPos)
            {
                return ReconstructPath(parent, current);
            }

            // 4方向に探索
            foreach (var dir in directions)
            {
                Vector2Int neighbor = current + dir;

                // 範囲内か、壁ではないか、未探索かチェック
                if (neighbor.x >= 0 && neighbor.x < width &&
                    neighbor.y >= 0 && neighbor.y < height &&
                    grid[neighbor.x, neighbor.y] == 0 &&
                    !visited[neighbor.x, neighbor.y])
                {
                    visited[neighbor.x, neighbor.y] = true;
                    parent[neighbor.x, neighbor.y] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }
        
        // 経路が見つからなかった場合
        return null;
    }

    /// <summary>
    /// parent配列を使って経路を逆順に復元する
    /// </summary>
    private List<Vector2Int> ReconstructPath(Vector2Int[,] parent, Vector2Int end)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = end;
        while (current != enemyPos)
        {
            path.Add(current);
            current = parent[current.x, current.y];
        }
        path.Add(enemyPos);
        path.Reverse();
        return path;
    }
}