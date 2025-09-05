using UnityEngine;

public class TrapManager : MonoBehaviour
{
    [SerializeField] TrapEnemyBase trapEnemyBase;
    [SerializeField] TrapAnimator trapAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D other)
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
