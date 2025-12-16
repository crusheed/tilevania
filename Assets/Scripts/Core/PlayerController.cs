using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1;
    [SerializeField] private float jumpSpeed = 1;

    [Header("Double Jump")]
    [SerializeField] private int maxJumps = 2;
    private int jumpCount = 0;
    private bool hasDoubleJump = false;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    private bool hasDash = false;
    private bool isDashing = false;
    private bool canDash = true;
    private float dashCooldownTimer = 0f;

    [Header("Combat")]
    [SerializeField] private float shootSpeed;
    [SerializeField] private float deathJumpForce = 10f;
    [SerializeField] private float deathPushForce = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    private CapsuleCollider2D bodyCollider;
    private BoxCollider2D feetCollider;
    private float gravity;
    private bool isDead;
    private GameObject shootSource;
    private ObjectPool bulletPool;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<CapsuleCollider2D>();
        feetCollider = GetComponent<BoxCollider2D>();

        gravity = rb.gravityScale;
        shootSource = GameObject.Find("ShootSource");
        bulletPool = GameManager.Instance.BulletPool;

        // Check for unlocked abilities
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsPowerUpUnlocked("DoubleJump"))
            {
                hasDoubleJump = true;
            }
            if (GameManager.Instance.IsPowerUpUnlocked("Dash"))
            {
                hasDash = true;
            }
        }
    }

    void Update()
    {
        if (isDead) return;

        Run();
        Climb();
        Die();
        UpdateDashCooldown();

        // Reset jump count when grounded
        if (feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            jumpCount = 0;
            canDash = true;
        }
    }

    private void OnMove(InputValue value)
    {
        if (isDead || isDashing) return;
        moveInput = value.Get<Vector2>();
        FlipSprite();
    }

    private void OnJump(InputValue value)
    {
        if (isDead || isDashing) return;

        bool isGrounded = feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"));

        // First jump (grounded)
        if (isGrounded)
        {
            Jump();
        }
        // Double jump (in air, if unlocked)
        else if (hasDoubleJump && jumpCount < maxJumps)
        {
            Jump();
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // Reset vertical velocity
        rb.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
        jumpCount++;
    }

    private void OnDash(InputValue value)
    {
        if (isDead || !hasDash || !canDash || isDashing) return;

        StartCoroutine(PerformDash());
    }

    private IEnumerator PerformDash()
    {
        isDashing = true;
        canDash = false;
        dashCooldownTimer = dashCooldown;

        float dashDirection = transform.localScale.x > 0 ? 1 : -1;

        // If no horizontal input, dash in facing direction
        if (moveInput.x == 0)
        {
            dashDirection = transform.localScale.x > 0 ? 1 : -1;
        }
        else
        {
            dashDirection = Mathf.Sign(moveInput.x);
        }

        // Disable gravity during dash
        rb.gravityScale = 0;
        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        // Re-enable gravity
        rb.gravityScale = gravity;
        isDashing = false;
    }

    private void UpdateDashCooldown()
    {
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
            if (dashCooldownTimer <= 0)
            {
                // Cooldown finished, but can only dash again when grounded or after landing
            }
        }
    }

    private void OnAttack(InputValue value)
    {
        if (isDead) return;
        ShootStar();
    }

    private void Run()
    {
        if (!isDashing)
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
            animator.SetBool("isRunning", moveInput.x != 0);
        }
    }

    private void FlipSprite()
    {
        if (moveInput.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (moveInput.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
    }

    private void Climb()
    {
        if (feetCollider.IsTouchingLayers(LayerMask.GetMask("Ladder")))
        {
            animator.SetBool("isGoingUp", moveInput.y != 0);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, moveInput.y * moveSpeed);
            rb.gravityScale = 0;
        }
        else
        {
            animator.SetBool("isGoingUp", false);
            rb.gravityScale = gravity;
        }
    }

    private void Die()
    {
        if (bodyCollider.IsTouchingLayers(LayerMask.GetMask("Enemy", "Spike")) && !isDead)
        {
            isDead = true;
            animator.SetTrigger("isDead");

            // Push player
            float pushDirection = transform.localScale.x > 0 ? -1 : 1;
            Vector2 deathForce = new Vector2(pushDirection * deathPushForce, deathJumpForce);
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(deathForce, ForceMode2D.Impulse);

            // Camera shake on death
            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.3f, 0.5f);
            }

            GameManager.Instance.TakeDamage(1);
        }
    }

    private void ShootStar()
    {
        Vector3 spawnPos = shootSource.transform.position;
        Quaternion spawnRot = Quaternion.identity;

        GameObject bullet = GameManager.Instance.BulletPool.GetObject(spawnPos, spawnRot);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        float shootDirection = transform.localScale.x > 0 ? 1 : -1;
        bulletRb.linearVelocity = new Vector2(shootDirection * shootSpeed, 0);
    }

    /// <summary>
    /// Unlock double jump ability (called by power-up)
    /// </summary>
    public void UnlockDoubleJump()
    {
        hasDoubleJump = true;
    }

    /// <summary>
    /// Unlock dash ability (called by power-up)
    /// </summary>
    public void UnlockDash()
    {
        hasDash = true;
    }

    public void TakeDamage()
    {
        // Camera shake on damage
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.ShakeDefault();
        }
    }
}
