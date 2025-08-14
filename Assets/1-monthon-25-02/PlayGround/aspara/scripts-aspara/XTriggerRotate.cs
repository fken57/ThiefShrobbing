using UnityEngine;
using UnityEngine.InputSystem;

public class XTriggerRotate : MonoBehaviour
{
    InputAction MoveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveAction = InputSystem.actions["Move"];
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        var x = MoveAction.ReadValue<Vector2>().x;
        var y = MoveAction.ReadValue<Vector2>().y;
        //=0を含めないことでプレイヤーが静止する直前の向きを取得、斜めは未実装
        if (x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }
        if (x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        if (y > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        if (y < 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
    }
}
