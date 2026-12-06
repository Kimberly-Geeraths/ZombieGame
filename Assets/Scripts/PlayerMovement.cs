
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
public class PlayerMovement : MonoBehaviour
{
    private float horizontal;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int maxAmmo = 30;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private GameManager gameManager;
    private int currentAmmo;
    public bool IsFullAmmo => currentAmmo >= maxAmmo;
    private Rigidbody2D rb;
    private Animator animator;
    private Health health;


    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        currentAmmo = maxAmmo;
        updateAmmoText();

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void Update()
    {
        if (!gameManager.gameStarted)
        {
            horizontal = 0;
            return;
        }

        if (health != null && health.IsDead)
        {
            horizontal = 0;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }
        horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal < 0)
        {
            spriteRenderer.flipX = true;
            firePoint.localRotation = Quaternion.Euler(0, 0, 180);
        }
        else if (horizontal > 0)
        {
            spriteRenderer.flipX = false;
            firePoint.localRotation = Quaternion.Euler(0, 0, 0);
        }


        animator.SetBool("isWalking", horizontal != 0);
        animator.SetBool("isJumping", !IsGrounded());

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (Input.GetMouseButtonDown(0) && currentAmmo > 0 && !EventSystem.current.IsPointerOverGameObject())
        {
            animator.SetTrigger("Shooting");

            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            currentAmmo--;

            updateAmmoText();

            Debug.Log("Ammo over: " + currentAmmo);
        }

    }

    private void FixedUpdate()
    {
        if (!gameManager.gameStarted)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (health != null && health.IsDead)
            return;

        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);

    }

    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        Debug.Log("Ammo bijgevuld! Nu: " + currentAmmo);

        updateAmmoText();
    }

    public void AddHealth(int amount)
    {
        health.Heal(amount);
        Debug.Log("Health bijgevuld!");
    }
    private void updateAmmoText()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + "/" + maxAmmo;
        }
    }

}
