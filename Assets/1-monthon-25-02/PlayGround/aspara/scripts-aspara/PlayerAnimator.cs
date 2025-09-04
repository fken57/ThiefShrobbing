using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimator : MonoBehaviour
{
    InputAction walkAction;
    [SerializeField] Animator animator;
    void Start()
    {
        walkAction = InputSystem.actions["Move"];
    }

    void Update()
    {
        if (!GameManager.Instance.isGameOver)
        {


            Vector2 direction = walkAction.ReadValue<Vector2>();
            if (direction.x != 0 || direction.y != 0)
            {
                animator.SetBool("IsWalking", true);
            }
            else
            {
                animator.SetBool("IsWalking", false);
            }
            if (direction.y > 0)
            {
                //上向き
                animator.SetBool("IsDown", false);
                animator.SetBool("IsUp", true);
            }
            else if (direction.y < 0)
            {
                //下向き
                animator.SetBool("IsUp", false);
                animator.SetBool("IsDown", true);
            }
            else if (direction.x > 0)
            {
                //右向き
                animator.SetBool("IsUp", false);
                animator.SetBool("IsDown", false);
                animator.SetBool("IsLeft", false);
                animator.SetBool("IsRight", true);
            }
            else if (direction.x < 0)
            {
                //左向き
                animator.SetBool("IsUp", false);
                animator.SetBool("IsDown", false);
                animator.SetBool("IsRight", false);
                animator.SetBool("IsLeft", true);
            }
        }
    }
}
