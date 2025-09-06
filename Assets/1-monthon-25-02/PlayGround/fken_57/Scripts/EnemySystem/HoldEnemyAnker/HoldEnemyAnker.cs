using UnityEngine;

public class HoldEnemyAnker : MonoBehaviour
{
    [SerializeField] private GameObject holdEnemy;
    [SerializeField] Transform CameraTransform;
    [SerializeField] GameObject vfx_CameraDetect;
    [SerializeField] AudioClip cameraDetectSound;
    [SerializeField] AudioClip OpeningDoorSound;
    [SerializeField] float maxSpawnAmount = 3;
    public bool isDetectedByCamera = false;
    [SerializeField] float detectionInterval = 10f; // カメラの検出間隔
    private float detectionTimer = 10f;
    private int spawnedCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        detectionTimer += Time.deltaTime;
        if (isDetectedByCamera && spawnedCount < maxSpawnAmount)
        {
            if(detectionTimer >= detectionInterval)
            {
                detectionTimer = 0f;
                // カメラがプレイヤーを検出した場合の処理
                if (holdEnemy != null)
                {
                    var enemy=Instantiate(holdEnemy, transform.position, Quaternion.identity);
                    enemy.SetActive(true);
                    AudioSource.PlayClipAtPoint(cameraDetectSound, CameraTransform.position);
                    AudioSource.PlayClipAtPoint(OpeningDoorSound, CameraTransform.position);
                    // VFXの生成
                    var obj = Instantiate(vfx_CameraDetect, CameraTransform.position, CameraTransform.rotation);
                    obj.SetActive(true);
                    Destroy(obj, 1f);
                }
                else
                {
                    Debug.LogError("HoldEnemyオブジェクトが設定されていません。");
                }
                Debug.Log("カメラがプレイヤーを検出しました。HoldEnemyを召喚します。");
            }
        }
    }
}
