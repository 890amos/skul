using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 9f;
    public float jumpForce = 15f;

    [Header("Dash")]
    public float dashSpeed = 22f;
    public float dashDuration = 0.16f;
    public float dashCooldown = 0.45f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.18f;
    public LayerMask groundLayer;

    [Header("Game Feel")]
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.12f;

    private Rigidbody2D rb;
    private float moveInput;
    private int facingDir = 1; // 1: Right, -1: Left

    private bool isGrounded;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;
    private float defaultGravity;
    private bool canJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
                EndDash();
            return;
        }

        // 입력 (방향키 / A, D)
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput != 0)
            facingDir = moveInput > 0 ? 1 : -1;

        // 좌우 반전 (나중에 뿔 위치 잡을 때 주의할 지점)
        transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        // 바닥 체크 및 코요테 타임
        isGrounded = groundCheck != null &&
            Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
            canJump = true;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (isGrounded)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        Debug.Log($"grounded={isGrounded}, coyote={coyoteCounter:F2}, buffer={jumpBufferCounter:F2}");

        // 점프 버퍼 (Space / Z)
        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // 점프 실행
        if (jumpBufferCounter > 0f && coyoteCounter > 0f && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            canJump = false;
        }

        // 대시 (Left Shift / X)
        dashCooldownTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0f)
        {
            StartDash();
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = new Vector2(facingDir * dashSpeed, 0f);
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(facingDir * dashSpeed, 0f);
    }

    void EndDash()
    {
        isDashing = false;
        rb.gravityScale = defaultGravity;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.5f, rb.linearVelocity.y);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
