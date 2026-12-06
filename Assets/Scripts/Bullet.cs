using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float bulletSpeed = 12f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * bulletSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Zombie>(out Zombie zombie))
        {
            Health health = other.GetComponent<Health>();

            if (health != null)
            {
                Debug.Log("Kogel raakt: " + other.gameObject.name);

                health.TakeDamage(10);
                Destroy(gameObject);
            }

        }
    }
}
