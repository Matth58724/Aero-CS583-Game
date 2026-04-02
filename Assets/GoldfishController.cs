using UnityEngine;

public class GoldfishController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float rotationSpeed = 180f;
    public float swimForce = 12f;
    public float boostForce = 12f;


    private float normalSwimForce; // To remember the original speed
    private Rigidbody2D rb;
    private bool canBoost = true;

    [Header("Shield Settings")]
    public GameObject shieldVisual; // Shield Sprite
    public bool isShielded = false;
    private Coroutine shieldCoroutine;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Stop main menu music
        GameObject menuMusic = GameObject.Find("Background_Music_Menu");

        if (menuMusic != null)
        {
            Destroy(menuMusic);
        }
    }

    void Update()
    {
        HandleRotation();
        HandleSwimming();
        HandleBoost();
    }

    void HandleRotation()
    {
        // 1. Get Input
        float rotationInput = -Input.GetAxis("Horizontal");

        // 2. Calculate the new angle
        // We add to the current rotation rather than setting it
        float rotationAmount = rotationInput * rotationSpeed * Time.fixedDeltaTime;

        // 3. Apply via Rigidbody MoveRotation
        // Changed from transform.Rotate because its much smoother
        rb.MoveRotation(rb.rotation + rotationAmount);
    }

    void HandleSwimming()
    {
        // W or Up Arrow
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            // We use transform.up because in 2D, the 'forward' 
            // of a sprite is usually the Y-axis (top of the image)
            rb.AddForce(transform.up * swimForce);
        }
    }

    void HandleBoost()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canBoost)
        {
            // Impulse mode gives an immediate "kick" of speed
            rb.AddForce(transform.up * boostForce, ForceMode2D.Impulse);
            canBoost = false;

            // Visual feedback: Make the fish slightly transparent to show boost is used
            GetComponentInChildren<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if we touched the grass floor to recharge boost
        if (collision.gameObject.CompareTag("Floor"))
        {
            canBoost = true;
            GetComponentInChildren<SpriteRenderer>().color = Color.white; // Reset color
        }
    }
    public System.Collections.IEnumerator ApplySpeedBoost(float multiplier, float duration)
    {
        float originalSwim = swimForce;
        float originalBoost = boostForce;

        // Apply the change
        swimForce *= multiplier;
        boostForce *= multiplier;

        // Optional: Change fish color to show they are affected
        GetComponentInChildren<SpriteRenderer>().color = Color.yellow;

        yield return new WaitForSeconds(duration);

        // Reset to normal
        swimForce = originalSwim;
        boostForce = originalBoost;
        GetComponentInChildren<SpriteRenderer>().color = Color.white;
    }


    // Shield stuff
    public void ActivateShield(float duration)
    {
        // If a shield is already active, stop the old timer so it can restart
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }

        shieldCoroutine = StartCoroutine(ShieldTimer(duration));
    }

    private System.Collections.IEnumerator ShieldTimer(float duration)
    {
        isShielded = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);

        yield return new WaitForSeconds(duration);

        isShielded = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);
        shieldCoroutine = null;
    }
}