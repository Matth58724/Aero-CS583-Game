using UnityEngine;


[System.Serializable]
public class FishSkinData
{
    public string skinName;      // Give it a name like "Shark" or "Nano"
    public Sprite sprite;        // The actual image
    public float scale = 1.0f;   // Custom size for this fish
    public float rotationZ = 0f; // Custom tilt (e.g., 90 if it faces up)
    public bool flipX = false;   // Check this if the art faces the wrong way
    public float shieldScale = 1.0f;    // So shield doesn't look weird
    public float shieldRotationZ = 0f;  // Rotate the shield
}

public class GoldfishController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float rotationSpeed = 180f;
    public float swimForce = 12f;
    public float boostForce = 12f;


    private float normalSwimForce; // To remember the original speed
    private Rigidbody2D rb;
    private bool canBoost = true;
    // FPS issues:
    private float rotationInput;
    private bool isSwimming;


    [Header("Shield Settings")]
    public GameObject shieldVisual; // Shield Sprite
    public bool isShielded = false;
    private Coroutine shieldCoroutine;

    [Header("Skins")]
    public SpriteRenderer fishSpriteRenderer; // Main Skin
    public FishSkinData[] skinList; // Different skins




    void Awake()
    {
        // Make sure we have the renderer
        if (fishSpriteRenderer == null)
            fishSpriteRenderer = GetComponentInChildren<SpriteRenderer>();

        int selectedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);

        if (skinList != null && selectedSkin < skinList.Length)
        {
            ApplySkin(skinList[selectedSkin]);
        }
    }

    void ApplySkin(FishSkinData data)
    {
        // Apply the image
        fishSpriteRenderer.sprite = data.sprite;

        // Apply the custom transform (Scale and Flip)
        fishSpriteRenderer.transform.localScale = new Vector3(data.scale, data.scale, 1);
        fishSpriteRenderer.flipX = data.flipX;

        // Apply the custom rotation
        fishSpriteRenderer.transform.localRotation = Quaternion.Euler(0, 0, data.rotationZ);

        // Fix shield size bug
        if (shieldVisual != null)
        {
            shieldVisual.transform.localScale = new Vector3(data.shieldScale, data.shieldScale, 1);
            // Set the new rotation!
            shieldVisual.transform.localRotation = Quaternion.Euler(0, 0, data.shieldRotationZ);
        }
    }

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
        // Just store the "intent" here
        rotationInput = -Input.GetAxis("Horizontal");
        isSwimming = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

        HandleBoost(); // Keep Boost in Update because GetKeyDown works best there
    }

    // Apply the physics in FixedUpdate
    void FixedUpdate()
    {
        // Apply Rotation
        float rotationAmount = rotationInput * rotationSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation + rotationAmount);

        // Apply Swimming
        if (isSwimming)
        {
            rb.AddForce(transform.up * swimForce);
        }
    }

    /* Old. FPS bound 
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
                // Multiply by Time.deltaTime to make it frame-rate independent
                rb.AddForce(transform.up * swimForce * Time.deltaTime);
            }
        }
    */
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