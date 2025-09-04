using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Transform parentTransform; // 親オブジェクトのTransform
    private Vector3 previousPosition;
    [SerializeField] protected Animator enemyAnimator;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] float MovingThreshold = 0.15f; // 移動とみなすための閾値
    protected void Start()
    {
        // 親のTransformをStartで取得
        if (parentTransform == null)
        {
            parentTransform = transform.parent;
        }
        previousPosition = parentTransform.position;

    }

    protected void Update()
    {
        // フレーム間の位置の変化から移動方向を計算
        Vector3 enemyDirection = parentTransform.position - previousPosition;
        enemyDirection*=10;
        //Debug.Log(("enemyDirection:"+enemyDirection));
        previousPosition = parentTransform.position;
        if (enemyDirection.magnitude > MovingThreshold)
        {
            enemyAnimator.SetBool("IsWalking", true);
            if (enemyDirection.y > 0.1f && enemyDirection.y >= Mathf.Abs(enemyDirection.x))
            {
                enemyAnimator.SetBool("IsUpMoving", true);
                enemyAnimator.SetBool("IsDownMoving", false);
                enemyAnimator.SetBool("IsRightMoving", false);
                enemyAnimator.SetBool("IsLeftMoving", false);
            }
            else if (enemyDirection.y < -0.1f && Mathf.Abs(enemyDirection.y) >= Mathf.Abs(enemyDirection.x))
            {
                enemyAnimator.SetBool("IsUpMoving", false);
                enemyAnimator.SetBool("IsDownMoving", true);
                enemyAnimator.SetBool("IsRightMoving", false);
                enemyAnimator.SetBool("IsLeftMoving", false);
            }
            else if (enemyDirection.x > 0)
            {
                enemyAnimator.SetBool("IsRightMoving", true);
                enemyAnimator.SetBool("IsLeftMoving", false);
                enemyAnimator.SetBool("IsUpMoving", false);
                enemyAnimator.SetBool("IsDownMoving", false);
            }
            else if (enemyDirection.x < 0)
            {
                enemyAnimator.SetBool("IsLeftMoving", true);
                enemyAnimator.SetBool("IsRightMoving", false);
                enemyAnimator.SetBool("IsUpMoving", false);
                enemyAnimator.SetBool("IsDownMoving", false);
            }
        }
        else
        {
            enemyAnimator.SetBool("IsWalking", false);
            enemyAnimator.SetBool("IsUpMoving", false);
            enemyAnimator.SetBool("IsDownMoving", false);
            enemyAnimator.SetBool("IsRightMoving", false);
            enemyAnimator.SetBool("IsLeftMoving", false);
        }
    }
}
