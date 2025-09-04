using UnityEngine;

public class HPManager : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;
    public static HPManager Instance { get; private set; }
    private int previousHP;
    private bool isGameOverSoundPlayed = false;
    [SerializeField] AudioClip gameOverSound;
    [SerializeField] AudioClip playerDamageSound;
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
            currentHP = 0;
            if (!isGameOverSoundPlayed)
            {
                isGameOverSoundPlayed = true;
                GameManager.Instance.GameOver();
                AudioSource.PlayClipAtPoint(gameOverSound, Camera.main.transform.position);
            }
        }
        if (previousHP != currentHP)
        {
            Debug.Log($"[DEBUG] HP changed: {previousHP} -> {currentHP}");
            previousHP = currentHP;
            AudioSource.PlayClipAtPoint(playerDamageSound, Camera.main.transform.position);
        }

    }
}
