
using UnityEngine;

public class Zombie : MonoBehaviour
{
    [SerializeField] private float stopDistance = 1.5f;
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 10f;

    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1.5f;
    private float nextAttacktime;
    private Health playerHealth;
    private Animator animator;
    private Health health;
    private SpriteRenderer spriteRenderer;
    private bool deathHandled = false;
    private ZombieSpawner zombieSpawner;
    private GameManager gameManager;
    private Rigidbody2D rb;

    private void Awake()
    {

        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
        }

        zombieSpawner = FindAnyObjectByType<ZombieSpawner>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void Start()
    {
        if (health == null || gameManager == null)
            return;

        if (gameManager.easyMode)
        {
            health.SetMaxHealth(50);
        }
        else
        {
            health.SetMaxHealth(60);
        }
    }

    private void Update()
    {
        if (gameManager != null && !gameManager.gameStarted)
        {
            return;
        }

        if (health != null && health.IsDead)
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsAttacking", false);

            if (!deathHandled)
            {
                deathHandled = true;

                if (zombieSpawner != null)
                {
                    zombieSpawner.ZombieKilled();
                }

                GetComponent<Collider2D>().enabled = false;
                Destroy(gameObject, 1.5f);
            }

            return;
        }

        if (player == null)
            return;

        spriteRenderer.flipX = player.position.x >= transform.position.x;

        float distance = Mathf.Abs(player.position.x - transform.position.x);
        float heighDifference = Mathf.Abs(player.position.y - transform.position.y);


        if (distance > stopDistance)
        {
            float direction = Mathf.Sign(player.position.x - transform.position.x);

            float speed = moveSpeed;

            if (gameManager != null && !gameManager.easyMode)
            {
                speed = moveSpeed * 1.5f;
            }
            rb.MovePosition(rb.position + Vector2.right * direction * speed * Time.deltaTime);

            animator.SetBool("IsWalking", true);
            animator.SetBool("IsAttacking", false);
        }
        else
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsAttacking", heighDifference < 1f);

            if (heighDifference < 1f && playerHealth != null && Time.time >= nextAttacktime)
            {
                int damage = attackDamage;

                playerHealth.TakeDamage(damage);
                nextAttacktime = Time.time + attackCooldown;
            }
        }

    }

}
