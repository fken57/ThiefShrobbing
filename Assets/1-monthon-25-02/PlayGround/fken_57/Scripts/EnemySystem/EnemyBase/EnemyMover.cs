using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    protected List<Vector2Int> path;
    public float moveSpeed = 5f;
    public float tileSize;
    protected GridManager gridManager;

    [SerializeField] protected float EnemyDistanceThreshold = 0.01f; // 地点に近づく距離の閾値
    [SerializeField] protected Rigidbody2D rb2D;

    protected void Start()
    {        // GridManagerがnullでないことを確認し、tileSizeを取得
        if (gridManager == null)
        {
            gridManager = FindObjectOfType<GridManager>();
        }

        if (gridManager != null)
        {
            tileSize = gridManager.tileSize;
        }
        else
        {
            Debug.LogError("GridManagerが見つかりません。");
        }
        
        // Rigidbody2Dがアタッチされていることを確認
        if (rb2D == null)
        {
            rb2D = GetComponent<Rigidbody2D>();
        }
    }

    /// <summary>
    /// BFSから計算された経路リストを受け取る
    /// </summary>
    public void SetPath(List<Vector2Int> newPath)
    {
        this.path = newPath;
        if (path != null && path.Count > 1)
        {
            StopAllCoroutines();
            StartCoroutine(FollowPath());
        }
    }

    /// <summary>
    /// 経路に沿って移動するコルーチン
    /// </summary>
    protected virtual IEnumerator FollowPath()
    {
        // 最初のタイル（現在地）はスキップ
        for (int i = 1; i < path.Count; i++)
        {
            Vector2Int currentGridPos = path[i];

            // 次の目標地点をワールド座標で計算（グリッドの中心）
            Vector3 targetWorldPos = new Vector3(
                currentGridPos.x * tileSize,
                currentGridPos.y * tileSize,
                transform.position.z
            );
            
            // 目的地に到達するまで移動
            while (Vector3.Distance(transform.position, targetWorldPos) > EnemyDistanceThreshold)
            {
                // 目的地へ向かう方向ベクトルを計算し、正規化する
                Vector3 direction = (targetWorldPos - transform.position).normalized;
                
                // Rigidbody2D.MovePosition()を使って、物理演算と同期しながら移動
                rb2D.MovePosition(rb2D.position + (Vector2)direction * moveSpeed * Time.fixedDeltaTime);
                
                // 物理演算の更新を待つ
                yield return new WaitForFixedUpdate();
            }
            
            // 目標地点に到達した位置で停止
            rb2D.linearVelocity = Vector2.zero;
        }
        
        Debug.Log("経路の終点に到達しました。");
    }
}