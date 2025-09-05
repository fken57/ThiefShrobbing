using UnityEngine;
using System.Collections;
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
    private Transform playerTransform;
    private float _Timer = 0f;
    public bool isGunEnemyShooting { get; private set; } = false;
    void Start()
    {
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
                    LaunchGunfire(bullet);
                    AudioSource.PlayClipAtPoint(gunShotSound, shootPointTransform.position);
                    var obj=Instantiate(vfx_GunShot, shootPointTransform.position, shootPointTransform.rotation);
                    obj.SetActive(true);
                    Destroy(obj, 1f);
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
        }
        else
        {
            Debug.LogError("Playerオブジェクトが見つかりません。タグが正しく設定されているか確認してください。");
            return;
        }

        // プレイヤーから発射地点への方向ベクトルを計算
        Vector3 bulletDirection = (playerTransform.position - bulletOutTransform.position).normalized;

        // 銃弾の向きを発射方向と一致させるための回転を計算
        // 2Dの場合、Vector3.up を基準に角度を計算し、Quaternion.EulerでZ軸を回転させる
        float angle = Mathf.Atan2(bulletDirection.y, bulletDirection.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        GameObject shotObj = Instantiate(obj, bulletOutTransform.position, rotation);
        shotObj.SetActive(true);
        Destroy(shotObj, bulletDistraction);

        // プレイヤーの方向に向けて銃弾を飛ばす
        shotObj.GetComponent<Rigidbody2D>().linearVelocity = bulletDirection * ballSpeed;
    }

    IEnumerator ShootIntervalCoroutine()
    {
        isGunEnemyShooting = true;
        yield return new WaitForSeconds(shootTakeTime);
        isGunEnemyShooting = false;
    }
}