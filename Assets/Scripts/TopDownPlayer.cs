using UnityEngine;
using UnityEngine.InputSystem;
public class TopDownPlayer : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float frameTime = 0.15f;
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
    private Vector2 moveInput;
    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        if (moveInput.y != 0f)
        {
            FacingDirection = moveInput.y > 0f ? Vector2.up : Vector2.down;
        }
        else if (moveInput.x != 0f)
        {
            FacingDirection = moveInput.x > 0f ? Vector2.right : Vector2.left;
        }
    }
    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed;
        if (FacingDirection.y > 0) { currentSprites = upSprites; }
        else if (FacingDirection.y < 0) { currentSprites = downSprites; }
        else if (FacingDirection.x < 0) { currentSprites = leftSprites; }
        else { currentSprites = rightSprites; }
        if (currentSprites == null || currentSprites.Length == 0)
        {
            return;
        }
        if (moveInput != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;
            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex += 1;
                if (frameIndex >= currentSprites.Length) { frameIndex = 0; }
            }
        }
        else { frameIndex = 0; }
        sr.sprite = currentSprites[frameIndex % currentSprites.Length];
    }
}
