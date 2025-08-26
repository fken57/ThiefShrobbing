using UnityEngine;

public class CameraController : MonoBehaviour
{
    // カメラの切り替え位置をInspectorで設定
    public float switchX = 15f;
    public float switchY = 28f;

    // 通常時のカメラの位置と回転
    public Vector3 defaultPosition;
    public Quaternion defaultRotation;

    // 特定のエリア用のカメラの位置と回転
    public Vector3 specialPosition1;
    public Vector3 specialPosition2;
    public Vector3 specialPosition3;
    public Quaternion specialRotation1;
    public Quaternion specialRotation2;
    public Quaternion specialRotation3;

    // プレイヤーオブジェクトをInspectorで設定
    public Transform player;

    void Start()
    {
        // カメラの初期位置と回転を保存
        defaultPosition = transform.position;
        defaultRotation = transform.rotation;
    }

    void Update()
    {
        // プレイヤーの位置を取得
        Vector3 playerPosition = player.position;

        // 条件チェック: プレイヤーが指定されたエリアにいるか
        if (playerPosition.x > switchX && playerPosition.y > switchY)
        {
            // 特定のエリア用の位置と回転に切り替える
            transform.position = specialPosition1;
            transform.rotation = specialRotation1;
        }
        else if (playerPosition.x > switchX && playerPosition.y < switchY)
        {
            transform.position = specialPosition2;
            transform.rotation = specialRotation2;
        }
        else if (playerPosition.x < switchX && playerPosition.y > switchY)
        {
            transform.position = specialPosition3;
            transform.rotation = specialRotation3;
        }
        else
        {
            // デフォルトの位置と回転に戻す
            transform.position = defaultPosition;
            transform.rotation = defaultRotation;
        }
    }
}


