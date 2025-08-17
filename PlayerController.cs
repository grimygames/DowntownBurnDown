using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float dashSpeed = 10f;
    public float dashDuration = 0.5f;

    [Header("Stamina")]
    public float stamina = 100f;
    public float staminaDrainRate = 20f;
    public float staminaRegenRate = 10f;
    public float dashCooldown = 2f;
    private float dashCooldownTimer = 0f;
    public UnityEngine.UI.Slider staminaBar;

    [Header("Camera")]
    public Camera mainCamera;
    public float dashZoomFactor = 0.8f;
    public float zoomSmoothTime = 0.2f;

    [Header("Combat")]
    public float pushbackForce = 50f;

    [Header("UI")]
    public GameObject canvas;
    public UnityEngine.UI.Text promptText;

    [Header("Animation")]
    public Animator animator;
    private const string AnimatorSpeedParam = "Speed";

    private Rigidbody2D rb;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private Vector2 dashDirection;

    private float originalCameraSize;
    private float targetCameraSize;
    private float currentCameraSize;
    private float zoomVelocity;
    
    // ✅ Get a reference to the PlayerHealth script to check the stagger flag
    private PlayerHealth playerHealth;

    void Start()
    {
        canvas.SetActive(false);
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();

        // ✅ Assign the PlayerHealth component on Start
        playerHealth = GetComponent<PlayerHealth>();

        if (!rb) Debug.LogError("Rigidbody2D missing!");
        if (!mainCamera) Debug.LogError("Main Camera missing!");
        else
        {
            originalCameraSize = mainCamera.orthographicSize;
            currentCameraSize = originalCameraSize;
        }
        if (!staminaBar) Debug.LogError("Stamina bar missing!");
        if (!animator) Debug.LogError("Animator component missing!");
        
        // ✅ Add a check for the PlayerHealth script
        if (!playerHealth) Debug.LogError("PlayerHealth script is missing on the player!", this.gameObject);
    }

    public void CanvasOff() => canvas.SetActive(false);

    public void Update()
    {
        // ✅ If the player is staggered, do not process any input.
        if (playerHealth != null && playerHealth.isStaggered)
        {
            return; // Exit the Update method early
        }

        // Stamina
        if (!isDashing && stamina < 100f)
        {
            stamina += staminaRegenRate * Time.deltaTime;
            stamina = Mathf.Clamp(stamina, 0f, 100f);
        }

        // Dash
        if (Input.GetKeyDown(KeyCode.Space) && stamina > 0 && dashCooldownTimer <= 0)
        {
            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            dashDirection = GetDashDirection();

            stamina -= staminaDrainRate * Time.deltaTime;
            staminaBar.value = stamina;
        }

        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (isDashing)
        {
            float staminaToDrain = staminaDrainRate * Time.deltaTime;
            stamina -= staminaToDrain;
            staminaBar.value = stamina;

            if (stamina <= 0 || dashTimer <= 0)
            {
                isDashing = false;
                stamina = Mathf.Clamp(stamina, 0f, 100f);
            }
            else
            {
                dashTimer -= Time.deltaTime;
            }
        }
        else
        {
            staminaBar.value = stamina;
        }


        // Camera Zoom
        targetCameraSize = isDashing ? originalCameraSize * dashZoomFactor : originalCameraSize;
        if (mainCamera)
        {
            currentCameraSize = Mathf.SmoothDamp(currentCameraSize, targetCameraSize, ref zoomVelocity, zoomSmoothTime);
            mainCamera.orthographicSize = currentCameraSize;
        }
    }

    Vector2 GetDashDirection()
    {
        Vector2 direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (direction.magnitude == 0)
        {
            direction = rb.linearVelocity.magnitude > 0 ? rb.linearVelocity.normalized : transform.right;
        }
        else
        {
            direction.Normalize();
        }
        return direction;
    }

    void FixedUpdate()
    {
        // ✅ If the player is staggered, stop controlling their movement.
        if (playerHealth != null && playerHealth.isStaggered)
        {
            // We can also ensure the animator shows an idle or hit state
            if (animator != null)
            {
                animator.SetFloat(AnimatorSpeedParam, 0);
            }
            return; // Exit FixedUpdate to let the stagger force take over
        }

        Vector2 moveInput = GetMoveDirection();
        float currentSpeed = isDashing ? dashSpeed : moveSpeed;
        rb.linearVelocity = isDashing ? dashDirection * currentSpeed : moveInput * currentSpeed;

        // Play animation based on movement
        if (animator != null)
        {
            animator.SetFloat(AnimatorSpeedParam, moveInput.magnitude);
        }
    }

    Vector2 GetMoveDirection()
    {
        Vector2 direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (direction.magnitude > 1) direction.Normalize();
        return direction;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("base"))
        {
            Time.timeScale = 0;
            canvas.SetActive(true);
            promptText.text = "Would you like to continue to the next scene?";
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            Vector2 pushbackDirection = transform.position - collision.transform.position;
            pushbackDirection.Normalize();
            rb.AddForce(pushbackDirection * pushbackForce, ForceMode2D.Impulse);
        }
    }
}