using System.Collections;
using UnityEngine;

public class ZombieHand : MonoBehaviour
{
    [SerializeField] private int damage = 5;
    [SerializeField] private float pauseAt = 0.5f;
    [SerializeField] private float stayDuration = 2f;

    private Animator animator;
    private bool hasPaused;
    private float originalSpeed;

    private void Start()
    {
        animator = GetComponent<Animator>();
        originalSpeed = animator.speed;
    }

    private void Update()
    {
        if (animator == null || hasPaused)
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (state.IsName("zombie-hand") &&
        state.normalizedTime >= pauseAt)
        {
            hasPaused = true;
            StartCoroutine(FinishAnimation());
        }
    }

    private IEnumerator FinishAnimation()
    {
        animator.speed = 0f;

        yield return new WaitForSeconds(stayDuration);

        animator.speed = originalSpeed;

        yield return new WaitUntil(() =>
        animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponent<Health>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }
}
