using UnityEngine;
using System.Collections;

public class TrapEnemyBase : MonoBehaviour, IDamageble
{
    [SerializeField] int maxTrap = 3;
    [SerializeField] float trapGeneTime = 10;
    [SerializeField] GameObject trap;
    [SerializeField] Transform trapEnemyTransform;
    [SerializeField] AudioClip trapSetSound;
    public int trapDamage = 20;
    public int trapSettingAmount = 0;
    private float _trapSetInterval = 0;
    public bool isTrapEnemyTrapping { get; private set; } = false;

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
            obj.SetActive(true);
            AudioSource.PlayClipAtPoint(trapSetSound, trapEnemyTransform.position);
            StartCoroutine(TrapSettingCoroutine());
            trapSettingAmount += 1;
            _trapSetInterval = 0;
        }
    }

    public void AddDamage(int trapDamage)
    {
        Debug.Log("敵に" + trapDamage + "ダメージ");
        HPManager.Instance.currentHP -= trapDamage;
        StartCoroutine(PlayerDebuffManager.Instance.MovingDebuff());
    }

    IEnumerator TrapSettingCoroutine()
    {
        isTrapEnemyTrapping = true;
        yield return new WaitForSeconds(1f); // トラップ設置にかかる時間を調整
        isTrapEnemyTrapping = false;
    }
}