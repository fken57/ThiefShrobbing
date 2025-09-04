using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    // グリッドサイズの設定
    public float tileSize = 1.0f;
    public int gridWidth = 10;
    public int gridHeight = 10;
    private GameObject[] obstacles;

    // プレイヤー追跡とランダムウォークを切り替えるフラグ
    public bool isLookingPlayer = false;
    [SerializeField] int randomRadius = 10;

    [SerializeField] float intervalTime = 6f;
    [SerializeField] BfsPathfinding bfs;
    [SerializeField] EnemyMover mover;

    // プレイヤーのTransformを格納する変数
    private Transform playerTransform;
    private Vector2Int randomPosition;

    // 自身のTransform
    private Transform enemyTransform;

    // 障害物の位置を格納するリスト
    private List<Vector2Int> obstaclePositions = new List<Vector2Int>();
    
    void Start()
    {
        InvokeRepeating(nameof(EnemyMoving), 0f, intervalTime);
    }

    void EnemyMoving()
    {
        // 自身のTransformを取得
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
        
        // 障害物リストをクリアし、再取得
        obstaclePositions.Clear();
        obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        foreach (GameObject obs in obstacles)
        {
            Collider2D collider = obs.GetComponent<Collider2D>();
            if (collider != null)
            {
                Bounds bounds = collider.bounds;
                
                // 障害物の境界が占めるグリッドの最小座標と最大座標を計算
                // WorldToGridがVector2Intを返すように変更
                Vector2Int minGrid = WorldToGrid(bounds.min);
                Vector2Int maxGrid = WorldToGrid(bounds.max);

                // 障害物が占めるすべてのグリッド座標をobstaclePositionsに追加
                for (int x = minGrid.x+1; x <= maxGrid.x; x++)
                {
                    for (int y = minGrid.y+1; y <= maxGrid.y; y++)
                    {
                        Vector2Int pos = new Vector2Int(x, y);
                        if (!obstaclePositions.Contains(pos))
                        {
                            obstaclePositions.Add(pos);
                        }
                    }
                }
            }
        }

        // グリッドマップを生成
        int[,] gridMap = CreateGridMap();

        // プレイヤー追跡とランダムウォークの切り替え
        if (isLookingPlayer)
        {
            // プレイヤーを追跡する
            FindPathToPlayer(gridMap);
        }
        else
        {
            // ランダムな位置に移動する
            FindPathToRandomPosition(gridMap);
        }
        
        // ログ出力とグリッド表示（デバッグ用）
        Debug.Log("Enemy Grid Position: " + WorldToGrid(enemyTransform.position));
        Debug.Log("Player Grid Position: " + WorldToGrid(playerTransform.position));
        Debug.Log("Obstacle Count: " + obstaclePositions.Count);
        DebugGrid(gridMap);
    }
    
    /// <summary>
    /// プレイヤーを追跡するためのパスを計算
    /// </summary>
    private void FindPathToPlayer(int[,] gridMap)
    {
        if (bfs == null)
        {
            Debug.LogError("BfsPathfindingコンポーネントが見つかりません。Enemyオブジェクトにアタッチしてください。");
            return;
        }

        bfs.Setup(gridMap, WorldToGrid(playerTransform.position), WorldToGrid(enemyTransform.position));
        List<Vector2Int> path = bfs.FindPath();
        
        if (path != null)
        {
            Debug.Log("Path found! Path length: " + path.Count);
            mover?.SetPath(path);
        }
        else
        {
            Debug.Log("プレイヤーへのパスが見つかりませんでした。");
        }
    }
    
    /// <summary>
    /// ランダムな位置に移動するためのパスを計算
    /// </summary>
    private void FindPathToRandomPosition(int[,] gridMap)
    {
        if (bfs == null)
        {
            Debug.LogError("BfsPathfindingコンポーネントが見つかりません。Enemyオブジェクトにアタッチしてください。");
            return;
        }
        
        // グリッドの中からランダムな空き座標を探索
        Vector2Int randomTarget = GetRandomEmptyGridPosition(gridMap);
        
        if(randomTarget != new Vector2Int(-1, -1)) // 無効な座標でないかチェック
        {
            bfs.Setup(gridMap, randomTarget, WorldToGrid(enemyTransform.position));
            List<Vector2Int> path = bfs.FindPath();
            
            if (path != null)
            {
                Debug.Log("Random path found! Path length: " + path.Count);
                mover?.SetPath(path);
            }
            else
            {
                Debug.Log("ランダムな位置へのパスが見つかりませんでした。");
            }
        }
    }

    /// <summary>
    /// グリッドの中からランダムで空いている座標を取得するヘルパーメソッド
    /// </summary>
    private Vector2Int GetRandomEmptyGridPosition(int[,] gridMap)
    {
        List<Vector2Int> emptyPositions = new List<Vector2Int>();
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                // 壁ではない、かつ敵やプレイヤーの位置でもない場所を探す
                if (gridMap[x, y] == 0 && !obstaclePositions.Contains(new Vector2Int(x, y)) && Vector2Int.Distance(new Vector2Int(x, y), WorldToGrid(enemyTransform.position)) <= randomRadius)
                {
                    Vector2Int enemyPos = WorldToGrid(enemyTransform.position);
                    Vector2Int playerPos = WorldToGrid(playerTransform.position);
                    if (x != enemyPos.x || y != enemyPos.y && x != playerPos.x || y != playerPos.y)
                    {
                        emptyPositions.Add(new Vector2Int(x, y));
                    }
                }
            }
        }
        
        if (emptyPositions.Count > 0)
        {
            return emptyPositions[Random.Range(0, emptyPositions.Count)];
        }
        
        Debug.LogWarning("移動可能な空きグリッドが見つかりませんでした。");
        return new Vector2Int(-1, -1); // 無効な座標を返す
    }
    
    /// <summary>
    /// ワールド座標をグリッド座標（Vector2Int）に変換する
    /// </summary>
    Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        // Mathf.FloorToInt で切り捨てを行い、グリッドの左下を基準に座標を計算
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

        Vector2Int playerGridPos = WorldToGrid(playerTransform.position);
        Vector2Int enemyGridPos = WorldToGrid(enemyTransform.position);

        for (int y = height - 1; y >= 0; y--)
        {
            string row = "";
            for (int x = 0; x < width; x++)
            {
                Vector2Int currentGridPos = new Vector2Int(x, y);

                if (currentGridPos == playerGridPos)
                {
                    row += "P ";
                }
                else if (currentGridPos == enemyGridPos)
                {
                    row += "E ";
                }
                // map配列の値を参照して障害物かどうかを判定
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