using UnityEngine;
public class ChaseEnemyBase : MonoBehaviour
{
    [SerializeField] protected GridManager gridManager;
    [SerializeField] SearchPlayer searchPlayer;
    [SerializeField] float intervalTime = 4f;
    private float _Time = 0;
    private bool isLookingFor = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    protected void Update()
    {
        if (isLookingFor)
        {
            _Time += Time.deltaTime;
            if (_Time >= intervalTime)
            {
                gridManager.isLookingPlayer = false;
                _Time = 0f;
                isLookingFor = false;
            }
        }
        else if (searchPlayer.SeekingEnemy())
        {
            gridManager.isLookingPlayer = true;
            isLookingFor = true;
        }
        else
        {
            gridManager.isLookingPlayer = false;
        }
    }
}

