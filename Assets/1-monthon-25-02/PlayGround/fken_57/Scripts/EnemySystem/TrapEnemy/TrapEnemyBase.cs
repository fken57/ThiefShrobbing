using UnityEngine;

public class TrapEnemyBase : MonoBehaviour, IDamageble
{
    [SerializeField] int maxTrap = 3;
    [SerializeField] float trapGeneTime = 10;
    [SerializeField] GameObject trap;
    [SerializeField] Transform trapEnemyTransform;
    public int trapDamage=20;
    public int trapSettingAmount = 0;
    private float _trapSetInterval = 0;

    // trapLocationをクラスのフィールドとして宣言
    private Vector3 trapLocation;

    void Start()
    {
    }

    void Update()
    {
        _trapSetInterval += Time.deltaTime;

        if (_trapSetInterval >= trapGeneTime && trapSettingAmount < maxTrap)
        {
            // trapをtrapLocationに生成
            trapLocation = trapEnemyTransform.position;
            GameObject obj = Instantiate(trap, trapLocation, Quaternion.identity);
            trapSettingAmount += 1;
            _trapSetInterval = 0;
        }
    }

    public void AddDamage(int trapDamage)
    {
        Debug.Log("敵に" + trapDamage + "ダメージ");
        HPManager.Instance.currentHP -= trapDamage;
    }
}