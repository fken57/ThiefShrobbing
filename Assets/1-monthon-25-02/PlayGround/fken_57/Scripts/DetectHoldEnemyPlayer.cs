using UnityEngine;

public class DetectHoldEnemyPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] HoldEnemyBase holdEnemyBase;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var x = holdEnemyBase.holdDamage;
            holdEnemyBase.AddDamage(x);
        }
    }
}
