using UnityEngine;
public class GunEnemyBase : ChaseEnemyBase, IDamageble, IShootble
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int shootDamage = 100;
    [SerializeField] float shootInterval = 6f;
    [SerializeField] float ballSpeed = 2f;
    [SerializeField] GameObject bullet;
    [SerializeField] Transform bulletOutTransform;
    private Transform playerTransform;
    private float _Timer = 0f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        _Timer += Time.deltaTime;
        if (_Timer >= shootInterval)
        {
             _Timer = 0;
            if (gridManager.isLookingPlayer)
            {
                LaunchGunfire(bullet);
            }
        }
    }


    public void AddDamage(int shootDamage)
    {
        Debug.Log("プレイヤーに" + shootDamage + "!");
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

        GameObject shotObj = Instantiate(obj, bulletOutTransform.position, Quaternion.identity);

        // プレイヤーの方向に向けて銃弾を飛ばす
        // Rigidbodyの速度はVector3で指定するため、Vector2からVector3にキャストするか、最初からVector3で計算する
        shotObj.GetComponent<Rigidbody2D>().linearVelocity = bulletDirection * ballSpeed;
    }
}
