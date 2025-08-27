using UnityEngine;

public class HoldEnemyBase : ChaseEnemyBase, IDamageble
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int holdDamage = 100;
    public bool isHoldEnemyHolding { get; private set; } = false;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }


    public void AddDamage(int holdDamage)
    {
        Debug.Log("プレイヤーに" + holdDamage + "!");
        HPManager.Instance.currentHP -= holdDamage;
        isHoldEnemyHolding = true;
    }


}
