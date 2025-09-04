using UnityEngine;
using UnityEngine.InputSystem;

public class XTriggerRotate : MonoBehaviour
{
    InputAction moveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions["Move"];
        transform.rotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.isGameOver)
        {
            Vector2 input = moveAction.ReadValue<Vector2>();
            //=0を含めないことでプレイヤーが静止する直前の向きを取得、斜めは未実装
            //斜め移動時、プレイヤーのスプライトと向きを合わせました
            if (input.y > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            else if (input.y < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 180);
            }
            else if (input.x > 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, -90);
            }
            else if (input.x < 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 90);
            }
        }
    }
}
