using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] GunEnemyBase bombEnemyBase; // シリアライズフィールドではなく、コードで参照を取得
    [SerializeField] GameObject bomb_BulletHit;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("GunEnemy"))
        {
            if (other.CompareTag("Player"))
            {
                // gunEnemyBaseが有効なオブジェクトか確認
                if (bombEnemyBase != null)
                {
                    bombEnemyBase.AddDamage(bombEnemyBase.shootDamage);
                }
            }
            Destroy(gameObject);
            var obj = Instantiate(bomb_BulletHit, transform.position, transform.rotation);
            obj.SetActive(true);
            Destroy(obj, 1f);
        }
    }
}
