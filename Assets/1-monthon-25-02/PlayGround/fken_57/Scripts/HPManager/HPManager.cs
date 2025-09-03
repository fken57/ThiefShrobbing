using UnityEngine;

public class HPManager : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;
    public static HPManager Instance { get; private set; }
    [SerializeField] AudioClip PlayerDeathSE;
    [SerializeField] AudioClip PlayerDamageSE;
    private bool PlayerDeathSECount = true;
    private int previousHP;
    private void Awake()
    {
        // 初期HPを設定
        currentHP = maxHP;
        previousHP = currentHP;
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (currentHP <= 0)
        {
            if (PlayerDeathSECount)
            {
                //デスした時のSEをながす
                AudioManager.Instance.PlaySfx(PlayerDeathSE);
                PlayerDeathSECount = false;
            }

            Debug.Log("HPが0になりました。ゲームオーバーです。");
            GameManager.Instance.GameOver();
        }
        else
        {
            if (currentHP < previousHP)
            {
                AudioManager.Instance.PlaySfx(PlayerDamageSE);
                previousHP = currentHP;
            }
        }
    }
}
