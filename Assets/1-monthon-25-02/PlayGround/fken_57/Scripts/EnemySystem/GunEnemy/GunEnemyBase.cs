using UnityEngine;

public class GunEnemyBase : ChaseEnemyBase, IDamageble, IShootble
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int shootDamage = 100;
    [SerializeField] float shootInterval = 6f;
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
    }


    public void AddDamage(int shootDamage)
    {
        Debug.Log("プレイヤーに" + shootDamage + "!");
    }

    public void IShootble(GameObject obj)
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
        Vector2 bulletDirection = (playerTransform.position - bulletOutTransform.position).normalized;

        
    }
}
