using UnityEngine;

public class HPManager : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;
    public static HPManager Instance { get; private set; }
    [SerializeField] AudioClip PlayerDeathSE;
    private bool PlayerDeathSECount = true;
    private void Awake()
    {
        // 初期HPを設定
        currentHP = maxHP;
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
    }
}
