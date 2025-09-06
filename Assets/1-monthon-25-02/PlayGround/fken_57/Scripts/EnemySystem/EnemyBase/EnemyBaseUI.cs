using UnityEngine;

public class EnemyBaseUI : MonoBehaviour
{
    [SerializeField] GameObject enemyBaseUIPrefab;
    [SerializeField] GridManager gridManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(gridManager.isLookingPlayer)
        {
            enemyBaseUIPrefab.SetActive(true);
        }
        else
        {
            enemyBaseUIPrefab.SetActive(false);
        }
    }
}
