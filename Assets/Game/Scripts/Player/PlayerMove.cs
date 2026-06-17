using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public Rigidbody2D rb;
    public GunRotate gunRotate;
    public Animator animator;
    public float speed = 5f;
    public Vector2 moveDir;

    public static PlayerMove instance;
    public float buffSpeed = 0;

    private void Awake()
    {
        instance = this;
    }

    public void Move(InputAction.CallbackContext cntxt)
    {
        moveDir = cntxt.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        if (Player.Instance.canMove)
        {
            rb.linearVelocity = moveDir * (speed + buffSpeed);
            MoveAnimation();
        }
    }

    private void MoveAnimation()
    {
        if (moveDir.x != 0 || moveDir.y != 0)
        {
            if (Mathf.Sign(moveDir.x) != Mathf.Sign(gunRotate.shotDirection.x))
            {
                animator.SetBool("isRunningBack", true);
                animator.SetBool("isRuning", false);
            }
            else
            {
                animator.SetBool("isRuning", true);
                animator.SetBool("isRunningBack", false);
            }
        }
        else
        {
            animator.SetBool("isRuning", false);
            animator.SetBool("isRunningBack", false);
        }
    }
}
