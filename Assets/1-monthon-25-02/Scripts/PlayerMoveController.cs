using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveController : MonoBehaviour
{
    Rigidbody2D rb2d;
    InputAction walkAction;
    InputAction dashAction;
    [SerializeField] float walkSpeed;
    [SerializeField] float dashSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        walkAction = InputSystem.actions["Move"];
        dashAction = InputSystem.actions["Sprint"];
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
        if (dashAction.IsPressed())
        {
            rb2d.linearVelocityX = x * dashSpeed;
            rb2d.linearVelocityY = y * dashSpeed;
        }
        else
        {
            rb2d.linearVelocityX = x * walkSpeed;
            rb2d.linearVelocityY = y * walkSpeed;
        }
    }
}
