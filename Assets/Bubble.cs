using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType { StandardBubble, LifeChange, Shield }

    [Header("Bubble Settings")]
    public ItemType type;
    public int scoreValue = 1;
    public int lifeChange = 0; // Set to -1 or +1
    public float speedMultiplier = 1f; // Set to 0.8f for slow, 1.2f for fast
    public float duration = 5f;

    [Header("Audio")]
    public AudioClip collectSound; // Bubble Pop


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ApplyEffect(other.gameObject);
            Destroy(gameObject);
        }

        if (other.CompareTag("Floor"))
        {
            // If it's a standard bubble and hits the floor, notify the manager
            if (type == ItemType.StandardBubble)
            {
                GameManager.Instance.MissedNormalBubble();
            }
            Destroy(gameObject);
        }
    }

    void ApplyEffect(GameObject player)
    {
        // Find the AudioSource on the player
        AudioSource playerSource = player.GetComponentInParent<AudioSource>();

        // Play the sound if we found the source and have a clip assigned
        if (playerSource != null && collectSound != null)
        {
            // PlayOneShot is better for SFX because it doesn't interrupt the BGM
            playerSource.PlayOneShot(collectSound);
        }

        GoldfishController controller = player.GetComponentInParent<GoldfishController>();

        switch (type)
        {
            case ItemType.StandardBubble:
                GameManager.Instance.AddScore(scoreValue);
                break;
            case ItemType.LifeChange:
                // Shield logic
                if (controller != null && controller.isShielded && lifeChange < 0)
                {
                    Debug.Log("Shield blocked damage!");
                }
                else
                {
                    GameManager.Instance.ChangeLives(lifeChange);
                }
                break;
            case ItemType.Shield:
                if (controller != null)
                {
                    controller.ActivateShield(duration);
                    Debug.Log("Shield activated for: " + duration + " seconds");
                }
                break;
        }
    }
}