using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 15;
    [SerializeField] private Sprite openSprite;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            if (player.IsFullAmmo)
            {
                return;
            }
            collected = true;

            Debug.Log("Ammo-kistje opgepakt! Geeft: " + ammoAmount + " kogels");

            player.AddAmmo(ammoAmount);

            GetComponent<SpriteRenderer>().sprite = openSprite;

            Destroy(gameObject, 0.5f);
        }
    }
}
