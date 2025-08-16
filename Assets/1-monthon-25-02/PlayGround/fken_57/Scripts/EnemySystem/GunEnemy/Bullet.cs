using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float disappearTime = 6f;
    [SerializeField] GunEnemyBase gunEnemyBase; // シリアライズフィールドではなく、コードで参照を取得

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("GunEnemy"))
        {
            if (other.CompareTag("Player"))
            {
                // gunEnemyBaseが有効なオブジェクトか確認
                if (gunEnemyBase != null)
                {
                    gunEnemyBase.AddDamage(gunEnemyBase.shootDamage);
                }
            }
            Destroy(gameObject);
        }
    }
}
