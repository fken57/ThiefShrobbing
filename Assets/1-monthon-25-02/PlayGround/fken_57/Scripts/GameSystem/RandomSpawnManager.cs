using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RandomSpawnManager : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] DifficultyManager difficultyManager;
    [SerializeField] int spawnCountPerLevel = 3;
    private Transform playerTransform;
    [SerializeField] int stageHeight = 30;
    [SerializeField] int stageWidth = 56;
    private int lastDifficulty = 0;
    [SerializeField] float spawnRadius = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastDifficulty = difficultyManager.currentDifficulty;
    }

    // Update is called once per frame
    void Update()
    {
        if (difficultyManager.currentDifficulty != lastDifficulty)
        {
            if (playerTransform == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    playerTransform = player.transform;
                }
                else
                {
                    Debug.LogError("Playerオブジェクトが見つかりません。");
                    return;
                }
            }
            var mask = 1 << LayerMask.NameToLayer("Obstacle");
            var SpawnGap = EnemyGenerateFunction(difficultyManager.currentDifficulty) - EnemyGenerateFunction(lastDifficulty);
            for (int i = 0; i < SpawnGap; i++)
            {
                Vector3 spawnPosition;
                do
                {
                    int randomX = Random.Range(0, stageWidth);
                    int randomY = Random.Range(0, stageHeight);
                    spawnPosition = new Vector3(randomX, randomY, 0f);
                } while (Vector3.Distance(spawnPosition, playerTransform.position) < spawnRadius && Physics2D.OverlapCircle(spawnPosition, 0.5f, mask) != null);

                int randomIndex = Random.Range(0, enemyPrefabs.Length);
                GameObject obj = Instantiate(enemyPrefabs[randomIndex], spawnPosition, Quaternion.identity);
                obj.SetActive(true);
            }
            lastDifficulty = difficultyManager.currentDifficulty;
        }
    }

    int EnemyGenerateFunction(int x)
    {
        if(x==0) 
        {
            return 0;
        }
        var y= TitleDifficulty.Instance.GetTitleDifficulty();
        return Mathf.FloorToInt((y)*Mathf.Log(x,2))+3+x;
    }
}
