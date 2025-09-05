using UnityEngine;

public class Bomb : MonoBehaviour
{// シリアライズフィールドではなく、コードで参照を取得
    [SerializeField] GameObject bomb_BulletHit;
    [SerializeField] GameObject bomb_ShockWavePrefab;
    bool hasExploded = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("GunEnemy"))
        {
            if (hasExploded) return; // 既に爆発している場合は何もしない
            hasExploded = true; // 爆発フラグを立てる
            var shockWave = Instantiate(bomb_ShockWavePrefab, transform.position, transform.rotation);
            shockWave.SetActive(true);
            var obj = Instantiate(bomb_BulletHit, transform.position, transform.rotation);
            obj.SetActive(true);
            Destroy(obj, 2f);
        }
    }
}
