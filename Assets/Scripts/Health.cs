using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
public class Health : MonoBehaviour
{

    [SerializeField] private int maxHealth = 100;

    public void SetMaxHealth(int amount)
    {
        maxHealth = amount;
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
        UpdateHealthText();

    }
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private GameManager gameManager;
    private int currentHealth;
    public bool IsDead => currentHealth <= 0;
    public bool isFullHealth => currentHealth >= maxHealth;
    private Animator animator;
    private void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
        UpdateHealthText();

    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        Debug.Log(gameObject.name + "heeft nog" + currentHealth + "HP");

        if (currentHealth <= 0)
        {
            Debug.Log(gameObject.name + " is dood!");
            if (animator != null)
                animator.SetTrigger("Dies");

            if (CompareTag("Player") && gameManager != null)
            {
                StartCoroutine(DelayedGameOver());
            }
        }
        else
        {
            if (animator != null)
                animator.SetTrigger("GotHit");
        }
        UpdateHealthText();
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth + "/" + maxHealth;
        }
    }

    private IEnumerator DelayedGameOver()
    {
        yield return new WaitForSeconds(2f);

        gameManager.LoseGame();
    }
}
