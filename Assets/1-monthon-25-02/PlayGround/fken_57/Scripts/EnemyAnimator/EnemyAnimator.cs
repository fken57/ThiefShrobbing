using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] Transform parentTransform;
    private Vector3 previousPosition;
    [SerializeField] protected Animator enemyAnimator;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] float MovingThreshold = 0.02f;

    protected void Start()
    {
        if (parentTransform == null)
        {
            parentTransform = transform.parent;
            // 親オブジェクトが存在しない場合、このGameObjectのTransformを使用する
            if (parentTransform == null)
            {
                parentTransform = transform;
            }
        }
        previousPosition = parentTransform.position;
    }

    protected void Update()
    {
        Vector3 enemyDirection = (parentTransform.position - previousPosition);
        Debug.Log("enemyDirection:" + enemyDirection);

        // 現在の位置を保存
        previousPosition = parentTransform.position;

        bool isWalking = enemyDirection.magnitude >= MovingThreshold;
        enemyAnimator.SetBool("IsWalking", isWalking);

        if (isWalking)
        {
            // 垂直方向の移動が水平方向の移動より大きいかを判定
            if (Mathf.Abs(enemyDirection.y) >= Mathf.Abs(enemyDirection.x))
            {
                if (enemyDirection.y > 0)
                {
                    enemyAnimator.SetBool("IsUpMoving", true);
                    enemyAnimator.SetBool("IsDownMoving", false);
                }
                else
                {
                    enemyAnimator.SetBool("IsUpMoving", false);
                    enemyAnimator.SetBool("IsDownMoving", true);
                }
                enemyAnimator.SetBool("IsRightMoving", false);
                enemyAnimator.SetBool("IsLeftMoving", false);
            }
            else // 水平方向の移動が垂直方向より大きい
            {
                if (enemyDirection.x > 0)
                {
                    enemyAnimator.SetBool("IsRightMoving", true);
                    enemyAnimator.SetBool("IsLeftMoving", false);
                }
                else
                {
                    enemyAnimator.SetBool("IsRightMoving", false);
                    enemyAnimator.SetBool("IsLeftMoving", true);
                }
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