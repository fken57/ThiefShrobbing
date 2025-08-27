using UnityEngine;

public class GunEnemyAnimator : EnemyAnimator
{
    [SerializeField] GunEnemyBase gunEnemyBase;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        if(gunEnemyBase.isGunEnemyShooting)
        {
            enemyAnimator.SetBool("IsShooting", true);
        }
        else
        {
            enemyAnimator.SetBool("IsShooting", false);
        }
    }
}
