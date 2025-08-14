using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    // グリッドサイズの設定
    public float tileSize = 1.0f;
    public int gridWidth = 10;
    public int gridHeight = 10;
    private GameObject[] obstacles;

    [SerializeField] float intervalTime=6f;
    [SerializeField] BfsPathfinding bfs;
    [SerializeField] EnemyMover mover;

    // プレイヤーのTransformを格納する変数
    private Transform playerTransform;

    // 自身のTransform
    private Transform enemyTransform; 

    // 障害物の位置を格納するリスト
    private List<Vector2Int> obstaclePositions = new List<Vector2Int>();
    void Start()
    {
         InvokeRepeating(nameof(EnemyMoving), 0f,intervalTime);
    }
    void EnemyMoving()
    {
        // 自身のTransformを取得（このスクリプトがアタッチされたオブジェクト）
        enemyTransform = this.transform;

        // Playerをタグで探す
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogError("Playerオブジェクトが見つかりません。タグが正しく設定されているか確認してください。");
            return;
        }
        obstaclePositions.Clear();
        // Obstacleのタグが付いた全てのオブジェクトを探す
        obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        // 障害物のグリッド座標を取得し、リストに格納
        foreach (GameObject obs in obstacles)
        {
            obstaclePositions.Add(WorldToGrid(obs.transform.position));
        }

        // グリッドマップを生成
        int[,] gridMap = CreateGridMap();

        // 取得した座標のログ出力（確認用）
        Debug.Log("Enemy Grid Position: " + WorldToGrid(enemyTransform.position));
        Debug.Log("Player Grid Position: " + WorldToGrid(playerTransform.position));
        Debug.Log("Obstacle Count: " + obstaclePositions.Count);
        DebugGrid(gridMap);
        
        // BfsPathfindingスクリプトにグリッド情報を渡す
        if (bfs != null)
        {
            bfs.Setup(gridMap, WorldToGrid(playerTransform.position), WorldToGrid(enemyTransform.position));
        
            // 経路探索を開始
            List<Vector2Int> path = bfs.FindPath();
            if (path != null)
            {
                Debug.Log("Path found! Path length: " + path.Count);
                if (mover != null)
                {
                    mover.SetPath(path);
                }
                else
                {
                    Debug.LogError("BfsPathfindingコンポーネントがありません");
                }
            }
        }
        else
        {
             Debug.LogError("BfsPathfindingコンポーネントが見つかりません。Enemyオブジェクトにアタッチしてください。");
        }
    }

    /// <summary>
    /// ワールド座標をグリッド座標（Vector2Int）に変換する
    /// </summary>
    Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        int gridX = Mathf.FloorToInt(worldPosition.x / tileSize);
        int gridY = Mathf.FloorToInt(worldPosition.y / tileSize);

        return new Vector2Int(gridX, gridY);
    }
    
    /// <summary>
    /// 障害物情報を含むグリッドマップを生成するヘルパーメソッド
    /// </summary>
    private int[,] CreateGridMap()
    {
        int[,] map = new int[gridWidth, gridHeight];
        // 障害物の位置をマップに設定
        foreach (Vector2Int pos in obstaclePositions)
        {
            if (pos.x >= 0 && pos.x < gridWidth && pos.y >= 0 && pos.y < gridHeight)
            {
                map[pos.x, pos.y] = 1; // 1を壁とする
            }
        }
        return map;
    }

    /// <summary>
    /// グリッドの状態をコンソールに出力するメソッド
    /// </summary>
    private void DebugGrid(int[,] map)
    {
        string log = "Grid Map:\n";
        int width = map.GetLength(0);
        int height = map.GetLength(1);

        for (int y = height - 1; y >= 0; y--) // Y座標を上から下にループ
        {
            string row = "";
            for (int x = 0; x < width; x++)
            {
                // プレイヤーの位置を'P'、敵の位置を'E'、障害物を'#'、空を'.'で表示
                if (playerTransform != null && x == WorldToGrid(playerTransform.position).x && y == WorldToGrid(playerTransform.position).y)
                {
                    row += "P ";
                }
                else if (enemyTransform != null && x == WorldToGrid(enemyTransform.position).x && y == WorldToGrid(enemyTransform.position).y)
                {
                    row += "E ";
                }
                else if (map[x, y] == 1)
                {
                    row += "# ";
                }
                else
                {
                    row += ". ";
                }
            }
            log += row + "\n";
        }
        Debug.Log(log);
    }
}