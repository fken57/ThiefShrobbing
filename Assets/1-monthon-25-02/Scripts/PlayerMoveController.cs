#if UNITY_EDITOR
using UnityEditor.Rendering.LookDev;
#endif
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveController : MonoBehaviour
{
    Rigidbody2D rb2d;
    InputAction walkAction;
    InputAction dashAction;
    [SerializeField] float walkSpeed;
    [SerializeField] float dashSpeed;
    [SerializeField] float exhaustedSpeed;
    PlayerStaminaController psc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        walkAction = InputSystem.actions["Move"];
        dashAction = InputSystem.actions["Sprint"];
        psc = GetComponent<PlayerStaminaController>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
    void Move()
    {
        var x = walkAction.ReadValue<Vector2>().x;
        var y = walkAction.ReadValue<Vector2>().y;
        if (dashAction.IsPressed() && psc.CanDash)
        {
            rb2d.linearVelocityX = x * dashSpeed;
            rb2d.linearVelocityY = y * dashSpeed;
            if (x != 0 || y != 0)//静止を除外
            {
                psc.IsDashing = true;
            }
            else
            {
                psc.IsDashing = false;
            }
        }
        else if (psc.CanDash == false)
        {
            rb2d.linearVelocityX = x * exhaustedSpeed;
            rb2d.linearVelocityY = y * exhaustedSpeed;
            psc.IsDashing = false;
        }
        else
        {
            rb2d.linearVelocityX = x * walkSpeed;
            rb2d.linearVelocityY = y * walkSpeed;
            psc.IsDashing = false;
        }
    }
}
