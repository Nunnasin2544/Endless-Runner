using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField]
    private Transform footPosition;

    [SerializeField]
    private float checkRadius = 0.2f;

    [SerializeField]
    private float jumpForce = 5f;

    [SerializeField]
    private float jumpCutMultiplier = 0.5f;

    [SerializeField]
    private LayerMask groundLayer;

    [Header("Crouch Settings")]
    [SerializeField]
    private float normalScaleY = 1f;

    [SerializeField]
    private float crouchScaleY = 0.5f;

    [Header("Particle Effect")]
    [SerializeField]
    private ParticleSystem destroyEffect;

    private Rigidbody2D rb;
    private SpriteRenderer playerSprite;
    private bool isGrounded;
    private bool isCrouching = false;

    private bool jumpRequested = false;
    private bool jumpCutRequested = false;
    private bool isCollided = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isCollided)
            return;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            jumpRequested = true;

        if (Input.GetKeyUp(KeyCode.Space))
            jumpCutRequested = true;

        isCrouching = Input.GetKey(KeyCode.DownArrow) && isGrounded;
        HandleCrouchScale();
    }

    private void FixedUpdate()
    {
        if (jumpRequested)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpRequested = false;
        }

        if (jumpCutRequested)
        {
            if (rb.velocity.y > 0)
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * jumpCutMultiplier);

            jumpCutRequested = false;
        }

        isGrounded = Physics2D.OverlapCircle(footPosition.position, checkRadius, groundLayer);
    }

    private void HandleCrouchScale()
    {
        float targetScaleY = isCrouching ? crouchScaleY : normalScaleY;
        float currentScaleY = transform.localScale.y;

        if (currentScaleY != targetScaleY)
        {
            float heightDiff = (currentScaleY - targetScaleY) * 1f;
            transform.position -= new Vector3(0f, heightDiff / 2f, 0f);
        }

        transform.localScale = new Vector3(transform.localScale.x, targetScaleY, transform.localScale.z);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Obstacle"))
        {
            GameManager.Instance.OnGameOver();

            isCollided = true;
            playerSprite.enabled = false;
            rb.bodyType = RigidbodyType2D.Static;

            ParticleSystem effect = Instantiate(destroyEffect, transform);
            var main = effect.main;

            Destroy(effect, main.duration);
            Destroy(gameObject, main.duration);
        }
    }
}