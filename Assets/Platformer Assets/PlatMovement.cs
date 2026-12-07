using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlatPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float knockBackForce = 6f;
    public float moveDir = 0;
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask PlatformLayer;
    private Animator animator;
    private SpriteRenderer sprite;
    private Vector3 spawnLocation;
    public GameObject SfxPlayer;
    public GameObject JumpSfx;
    private int CoinCount = 0;
    private TextMeshProUGUI Coins;
    void Start()
        //Telling the program what to do ^ V ^ V
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }

    void Update()
        //Left and right but with momentum
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1f;
            
        if (Input.GetKey(KeyCode.D)) moveDir = 1f;
        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || 
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
           ) { 
            moveDir = 0;
        }
            
            
        //Turns right and left, allows player to move if not touching enemy
        if (!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        //Animation for running/jumping
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));

        if (isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);

        animator.SetBool("IsJumping", !isGrounded);

        //Jump
        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            GameObject temp = Instantiate(JumpSfx, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
        }
        //If you fall puts you back at spawn
        if(transform.position.y < -4)
        {
            transform.position = spawnLocation;
        }
    }
    //Important for physics (Independant of fps)
    private void FixedUpdate()
    {
        //physics for groundcheck
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, PlatformLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, PlatformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
        //Getting coins
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(SfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
            CoinCount = CoinCount + 1;
            Coins.text = "Coins: " + CoinCount;
        }
        //enemy knockback
        else if (collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            gettingKnockback = true;
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockBackForce, knockBackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockBackForce, knockBackForce);
            }
        }
    }
}
