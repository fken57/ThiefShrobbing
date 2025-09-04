using UnityEngine;

public class CameraSearch : MonoBehaviour
{

    private Transform playerTransform;
    [SerializeField] Transform searchTransform;
    [SerializeField] float radianMax = 70f;
    [SerializeField] HoldEnemyAnker holdEnemyAnker;
    [SerializeField] float searchDistance = 10f;
     // レイキャストの射程距離

    void Update()
    {
        if (SeekingEnemy())
        {
            holdEnemyAnker.isDetectedByCamera = true;
        }
        else
        {
            //Debug.Log("プレイヤーが見つかりません");
            holdEnemyAnker.isDetectedByCamera = false;
        }
    }

    public bool SeekingEnemy()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogError("Playerオブジェクトが見つかりません。タグが正しく設定されているか確認してください。");
            return false;
        }
        // プレイヤーからサーチ地点への方向ベクトルを計算
        Vector2 searchDirection = (playerTransform.position - searchTransform.position).normalized;

        // 検索方向とサーチオブジェクトの前方（ローカル座標）との角度を計算
        // ここでは、Vector2.right（X軸正方向）を前方としています
        float angle = Vector2.Angle(searchTransform.right, searchDirection);

        // 角度が設定した範囲内かチェック
        if (Mathf.Abs(angle) <= radianMax)
        {
            // 障害物レイヤーを設定
            // "Obstacle"という名前のレイヤーのIDを取得
            int obstacleLayer = LayerMask.GetMask("Obstacle");

            // レイキャストを飛ばし、障害物に当たったかどうかを判定
            RaycastHit2D hit = Physics2D.Raycast(searchTransform.position, searchDirection, searchDistance, obstacleLayer);

            // プレイヤーレイヤーを設定
            int playerLayer = LayerMask.GetMask("Player");

            // レイキャストが障害物に当たっていない場合
            if (hit.collider == null)
            {
                // 次にプレイヤーレイヤーのみを対象にレイキャスト
                RaycastHit2D playerHit = Physics2D.Raycast(searchTransform.position, searchDirection, searchDistance, playerLayer);

                if (playerHit.collider != null)
                {
                    Debug.Log("プレイヤーが検知されました");
                    return true;
                }
                else
                {
                    Debug.Log("射程圏外");
                    return false;
                }
            }
            else
            {
                // レイキャストが障害物に当たった場合
                //Debug.Log("障害物に遮られています");
                return false;
            }
        }
        else
        {
            return false;
        }
    }
}

