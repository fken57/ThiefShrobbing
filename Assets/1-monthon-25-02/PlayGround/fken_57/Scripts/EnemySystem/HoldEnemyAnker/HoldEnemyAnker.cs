using UnityEngine;

public class HoldEnemyAnker : MonoBehaviour
{
    [SerializeField] private GameObject holdEnemy;
    public bool isDetectedByCamera = false;
    [SerializeField] float detectionInterval = 10f; // カメラの検出間隔
    private float detectionTimer = 10f;
    [SerializeField] AudioClip CameraSirenSE;
    [SerializeField] AudioClip DoorOpenSE;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        detectionTimer += Time.deltaTime;
        if (isDetectedByCamera)
        {
            if(detectionTimer >= detectionInterval)
            {
                detectionTimer = 0f;
                // カメラがプレイヤーを検出した場合の処理
                if (holdEnemy != null)
                {
                    Instantiate(holdEnemy, transform.position, Quaternion.identity);
                }
                else
                {
                    Debug.LogError("HoldEnemyオブジェクトが設定されていません。");
                }
                Debug.Log("カメラがプレイヤーを検出しました。HoldEnemyを召喚します。");
                
                //見つかった時のSEと扉があくSEをながす
                AudioManager.Instance.PlaySfx(CameraSirenSE);
                AudioManager.Instance.PlaySfx(DoorOpenSE);
            }
        }
    }
}
