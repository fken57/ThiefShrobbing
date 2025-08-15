using UnityEngine;

public class SearchRotation : MonoBehaviour
{
    [SerializeField] Transform parentTransform; // 親オブジェクトのTransform
    private Vector3 previousPosition;

    void Start()
    {
        // 親のTransformをStartで取得
        if (parentTransform == null)
        {
            parentTransform = transform.parent;
        }
        previousPosition = parentTransform.position;
    }

    void Update()
    {
        // フレーム間の位置の変化から移動方向を計算
        Vector3 enemyDirection = parentTransform.position - previousPosition;
        previousPosition = parentTransform.position;

        if (enemyDirection != Vector3.zero)
        {
            float angle = Mathf.Atan2(enemyDirection.y, enemyDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
}
