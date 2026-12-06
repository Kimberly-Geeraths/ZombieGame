using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;
    [SerializeField] private Sprite openSprite;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Health-koffer geraakt!");

        if (collected)
            return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            Health health = player.GetComponent<Health>();

            if (health == null || health.isFullHealth)
            {
                return;
            }

            collected = true;

            player.AddHealth(healAmount);

            GetComponent<SpriteRenderer>().sprite = openSprite;

            Destroy(gameObject, 0.5f);
        }


    }


}
