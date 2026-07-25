using UnityEngine;
using UnityEngine.InputSystem;

public class Jump : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float jumpForce = 8f;

    [Header("Ground")]
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;

    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Игрок всегда остаётся по центру и не вращается
        rb.constraints =
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        if (JumpPressed() && isGrounded)
        {
            PerformJump();
        }
    }

    private bool JumpPressed()
    {
        bool keyboardPressed =
            Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame;

        bool mousePressed =
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;

        bool touchPressed =
            Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame;

        return keyboardPressed || mousePressed || touchPressed;
    }

    private void PerformJump()
    {
        isGrounded = false;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        if (animator != null)
        {
            animator.SetTrigger("Jump");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (IsGroundLayer(collision.gameObject))
        {
            isGrounded = false;
        }
    }

    private void CheckGround(Collision2D collision)
    {
        if (!IsGroundLayer(collision.gameObject))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // Поверхность находится под игроком
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    private bool IsGroundLayer(GameObject objectToCheck)
    {
        return
            (groundLayer.value &
            (1 << objectToCheck.layer)) != 0;
    }
}