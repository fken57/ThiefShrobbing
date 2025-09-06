using UnityEngine;

public class TrapManager : MonoBehaviour
{
    [SerializeField] TrapEnemyBase trapEnemyBase;
    [SerializeField] TrapAnimator trapAnimator;

    void OnTriggerEnter2D(Collider2D other) // CircleCollider2D を Collider2D に変更
    {
        if (other.CompareTag("Player"))
        {
            trapEnemyBase.AddDamage(trapEnemyBase.trapDamage);
            trapAnimator.MakingTrapAnimation();
            trapEnemyBase.trapSettingAmount -= 1;
        }
    }

    public void DestroyTrap()
    {
        Destroy(this.gameObject);
    }
}
