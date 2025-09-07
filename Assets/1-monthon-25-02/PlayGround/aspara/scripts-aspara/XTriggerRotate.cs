using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class XTriggerRotate : MonoBehaviour
{
    InputAction moveAction;
    private Vector3 playerPos;
    [SerializeField] Vector3 upPos;
    [SerializeField] Vector3 normalPos;
    [SerializeField] Vector3 downPos;
    void Start()
    {
        moveAction = InputSystem.actions["Move"];
        transform.rotation = Quaternion.identity;
    }

    void Update()
    {
        playerPos = GameObject.FindWithTag("Player").transform.position;
        if (!GameManager.Instance.isGameOver)
        {
            Vector2 input = moveAction.ReadValue<Vector2>();
            //=0を含めないことでプレイヤーが静止する直前の向きを取得、斜めは未実装
            //斜め移動時、プレイヤーのスプライトと向きを合わせました
            if (input.y > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
                transform.position = playerPos + upPos;
            }
            else if (input.y < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 180);
                transform.position = playerPos + downPos;
            }
            else if (input.x > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, -90);
                transform.position = playerPos + normalPos;
            }
            else if (input.x < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 90);
                transform.position = playerPos + normalPos;
            }
        }
    }
}
