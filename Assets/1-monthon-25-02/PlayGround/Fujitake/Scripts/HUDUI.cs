using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDUI : MonoBehaviour
{
    [SerializeField] TMP_Text PlayerHPText; // 変数名を変更して分かりやすく
    [SerializeField] TMP_Text PlayerScoreText; // 変数名を変更して分かりやすく
    [SerializeField] TMP_Text PlayerWaveText; // 変数名を変更して分かりやすく
    [SerializeField] Slider healthSlider;

    // HPとスコアを更新するメソッド
    void Start()
    {
        // HPマネージャーが存在するか確認
        if (HPManager.Instance != null)
        {
            // スライダーの最大値をHPマネージャーから取得
            healthSlider.maxValue = HPManager.Instance.maxHP;
        }
        else
        {
            Debug.LogError("HPManager.Instance not found!");
        }
    }

    void Update()
    {
        // HPとスコアマネージャーから最新の情報を取得してUIを更新
        if (HPManager.Instance != null && ScoreManager.Instance != null)
        {
            UpdateContent(HPManager.Instance.currentHP, ScoreManager.Instance.sumScore,DifficultyManager.Instance.currentDifficulty);
        }
    }

        public void UpdateContent(int currentHealth, int score,int wave)
    {
        // テキスト表示を更新
        PlayerHPText.text = $"HP: {currentHealth}";
        PlayerScoreText.text = $"Score: {score}";
        PlayerWaveText.text = $"Wave:{wave}/10";
        
        // スライダーの値を更新
        healthSlider.value = currentHealth;
    }

}