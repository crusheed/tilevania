using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1;
    [SerializeField] private float jumpSpeed = 1;
    [SerializeField] private float deathJumpForce = 10f;
    [SerializeField] private float deathPushForce = 5f;
    [SerializeField] private float shootSpeed;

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
    }

    void Update()
    {
        if (isDead) return;
        Run();
        Climb();
        Die();
    }

    private void OnMove(InputValue value)
    {
        if (isDead) return;
        moveInput = value.Get<Vector2>();
        FlipSprite();
    }

    private void OnJump(InputValue value)
    {
        if (isDead) return;
        if (!feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground"))) return;
        rb.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
    }

    private void OnAttack(InputValue value)
    {
        if (isDead) return;
        ShootStar();
    }

    private void Run()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        animator.SetBool("isRunning", moveInput.x != 0);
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
            float pushDirection = transform.localScale.x > 0 ? -1 : 1;
            Vector2 deathForce = new Vector2(pushDirection * deathPushForce, deathJumpForce);
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(deathForce, ForceMode2D.Impulse);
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

}
