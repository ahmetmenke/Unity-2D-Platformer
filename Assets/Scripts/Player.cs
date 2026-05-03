using UnityEngine;
using UnityEngine.UI; // UI bileşenlerine (Image) erişmek için şart! [00:02:13]
using UnityEngine.SceneManagement; 
using System.Collections; 

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public int extraJumpsValue = 1; 
    private int extraJumps;
    public int coins; // Toplanan altın sayısını tutar

    [Header("Health & UI Settings")]
    public int health = 100; // Mevcut can değerimiz [00:01:32]
    public Image healthImage; // Müdahale edeceğimiz yeşil bar (UI Image) [00:02:22]
    private SpriteRenderer spriteRenderer; 

    [Header("Components")]
    private Rigidbody2D rb;
    private Animator anim;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;

    private float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        
        extraJumps = extraJumpsValue;
    }

    void Update()
    {
        // --- CAN BARINI GÜNCELLEME --- [00:02:32]
        // Can değerini (0-100), Image'ın fillAmount değerine (0-1) dönüştürür.
        if (healthImage != null)
        {
            healthImage.fillAmount = health / 100f; // "f" harfi ondalıklı işlem için kritiktir!
        }

        // Hareket ve Yön Çevirme
        moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);

        // Zıplama Mantığı
        if (isGrounded) extraJumps = extraJumpsValue;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (extraJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                extraJumps--;
            }
        }

        SetAnimation(moveInput);
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Hasar Algılama (Tag: Damage) [00:01:53]
        if (collision.gameObject.CompareTag("Damage"))
        {
            health -= 25; // Her çarpmada 25 can gider [00:02:13]
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // Geri tepme
            StartCoroutine(BlinkRed());

            if (health <= 0)
            {
                Die();
            }
        }
    }

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red; 
        yield return new WaitForSeconds(0.1f); 
        spriteRenderer.color = Color.white; 
    }

   void Die()
{
    // Aktif sahnenin adını alarak o sahneyi baştan yükler [00:01:26]
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}

    void SetAnimation(float _moveInput)
    {
        if (isGrounded)
        {
            if (_moveInput == 0) anim.Play("PlayerIdle");
            else anim.Play("PlayerRun");
        }
        else
        {
            if (rb.linearVelocity.y > 0) anim.Play("PlayerJump");
            else anim.Play("PlayerFall");
        }
    }
}