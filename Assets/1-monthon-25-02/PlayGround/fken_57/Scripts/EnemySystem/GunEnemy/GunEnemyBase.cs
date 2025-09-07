using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class GunEnemyBase : ChaseEnemyBase, IDamageble, IShootble
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int shootDamage = 100;
    [SerializeField] float shootInterval = 6f;
    [SerializeField] float ballSpeed = 2f;
    [SerializeField] float bulletDistraction = 2f;
    [SerializeField] GameObject bullet;
    [SerializeField] Transform bulletOutTransform;
    [SerializeField] float shootTakeTime = 0.5f;
    [SerializeField] Transform shootPointTransform;
    [SerializeField] GameObject vfx_GunShot;
    [SerializeField] AudioClip gunShotSound;

    [SerializeField] float rapidFireInterval = 0.2f; // 連射の間隔
    private int rapidFireCount; // 連射の回
    // 散弾の設定
    [SerializeField] int shotgunPelletCount = 3;
    [SerializeField] float shotgunSpreadAngle = 30f;
    [SerializeField] float shotgunPelletInterval = 0.01f; // 散弾の各弾の発射間隔

    private Transform playerTransform;
    private float _Timer = 0f;
    public bool isGunEnemyShooting { get; private set; } = false;

    void Start()
    {
        rapidFireCount = TitleDifficulty.Instance.GetTitleDifficulty();
        Debug.Log($"[DEBUG] {gameObject.name}: rapidFireCount is {rapidFireCount}");
    }

    void Update()
    {
        base.Update();
        _Timer += Time.deltaTime;
        if (_Timer >= shootInterval)
        {
            _Timer = 0;
            if (gridManager.isLookingPlayer)
            {
                if (bullet != null)
                {
                    Debug.Log($"[DEBUG] {gameObject.name}: bullet is set. bullet name: {bullet.name}, bulletOutTransform: {(bulletOutTransform != null ? bulletOutTransform.name : "null")}");
                    
                    if (rapidFireCount == 3)
                    {
                        StartCoroutine(RapidFireCoroutine(rapidFireCount));
                    }
                    else if (rapidFireCount == 4)
                    {
                        StartCoroutine(RapidFireCoroutine(rapidFireCount));
                    }
                    else
                    {
                        StartCoroutine(RapidFireCoroutine(1));
                    }
                    
                    StartCoroutine(ShootIntervalCoroutine());
                }
                else
                {
                    Debug.LogError($"[DEBUG] {gameObject.name}: bullet is NULL! Inspector設定を確認してください。\n" +
                                   $"[DEBUG] bulletOutTransform: {(bulletOutTransform != null ? bulletOutTransform.name : "null")}\n" +
                                   $"[DEBUG] gridManager: {(gridManager != null ? gridManager.name : "null")}\n" +
                                   $"[DEBUG] Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}\n" +
                                   $"[DEBUG] InstanceID: {gameObject.GetInstanceID()}");
                }
            }
            else
            {
                Debug.Log($"[DEBUG] {gameObject.name}: gridManager.isLookingPlayer is FALSE");
            }
        }
    }

    public void AddDamage(int shootDamage)
    {
        Debug.Log("プレイヤーに" + shootDamage + "!");
        HPManager.Instance.currentHP -= shootDamage;
    }

    public void LaunchGunfire(GameObject obj)
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
            Vector3 bulletDirection = (playerTransform.position - bulletOutTransform.position).normalized;
            PrivateLaunchGunfire(obj, bulletDirection, 0f);
        }
        else
        {
            Debug.LogError("Playerオブジェクトが見つかりません。タグが正しく設定されているか確認してください。");
        }
    }
    
    private void PrivateLaunchGunfire(GameObject obj, Vector3 direction, float angleOffset)
    {
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float finalAngle = baseAngle + angleOffset;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, finalAngle));

        GameObject shotObj = Instantiate(obj, bulletOutTransform.position, rotation);
        shotObj.SetActive(true);
        Destroy(shotObj, bulletDistraction);
        AudioSource.PlayClipAtPoint(gunShotSound, shootPointTransform.position);
        var vfxGunShoot = Instantiate(vfx_GunShot, shootPointTransform.position, shootPointTransform.rotation);
        vfxGunShoot.SetActive(true);
        Destroy(vfxGunShoot, 1f);

        Vector3 newDirection = Quaternion.Euler(0, 0, angleOffset) * direction;
        shotObj.GetComponent<Rigidbody2D>().linearVelocity = newDirection * ballSpeed;
    }

    IEnumerator RapidFireCoroutine(int count)
    {
        for (int i = 0; i < count; i++)
        {
            // まずはプレイヤーの方向を確実に取得
            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject == null)
            {
                Debug.LogError("Playerオブジェクトが見つからなかったため、コルーチンを中断します。");
                yield break; // プレイヤーが見つからない場合は処理を終了
            }
            Vector3 playerDirection = (playerObject.transform.position - bulletOutTransform.position).normalized;

            if (count == 4)
            {
                // 散弾銃モード
                float startAngle = -shotgunSpreadAngle / 2f;
                for (int j = 0; j < shotgunPelletCount; j++)
                {
                    float angleOffset = startAngle + (shotgunSpreadAngle / (shotgunPelletCount - 1)) * j;
                    PrivateLaunchGunfire(bullet, playerDirection, angleOffset);
                    yield return new WaitForSeconds(shotgunPelletInterval);
                }
            }
            else
            {
                // 通常の連射モード
                PrivateLaunchGunfire(bullet, playerDirection, 0f); // Privateメソッドを呼び出し
            }
            yield return new WaitForSeconds(rapidFireInterval);
        }
    }

    IEnumerator ShootIntervalCoroutine()
    {
        isGunEnemyShooting = true;
        
        float totalRapidFireTime = (rapidFireCount == 4)
            ? (rapidFireCount - 1) * rapidFireInterval + (shotgunPelletCount - 1) * shotgunPelletInterval
            : (rapidFireCount - 1) * rapidFireInterval;
            
        yield return new WaitForSeconds(totalRapidFireTime + shootTakeTime);
        isGunEnemyShooting = false;
    }
}