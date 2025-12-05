using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private float moveInput;

    public Animator animator;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;
    public int maxHealth = 100;
    public int currentHealth = 100;
    public Image HealthFill;
    private float regenTimer;
    
    public float slideSpeed = 10f;
    public float speed = 5f;
    public float slideDuration = 0.5f;
    private bool isSliding = false;
    private float slideTimer = 0f;
    public BoxCollider2D normalCollider;
    public BoxCollider2D slideCollider;
    public bool hasKeyItem = false;
    public void PickItem()
    {
        hasKeyItem = true;
    }
    
   

    IEnumerator Slide()
    {
        isSliding = true;
        normalCollider.enabled = false;
        slideCollider.enabled = true;

        animator.SetBool("isSliding", true);

        yield return new WaitForSeconds(slideDuration);

        animator.SetBool("isSliding", false);
        slideCollider.enabled = false;
        normalCollider.enabled = true;

        isSliding = false;
    }


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Ambil input horizontal (-1 ke kiri, 1 ke kanan)
        moveInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q ditekan!");
            animator.SetBool("isSliding", true);
    Debug.Log("isSliding Animator Value = " + animator.GetBool("isSliding"));
        }

         isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isSliding)
        {
            rb.velocity = new Vector2 (rb.velocity.x, jumpForce);
        }
           
            moveInput = Input.GetAxisRaw("Horizontal");
            if(!isSliding)
            {
            bool running = Mathf.Abs (moveInput) > 0.1f;
            animator.SetBool("isRunning", running);
            }
            
            if (!isSliding)
            {
            if  (moveInput > 0)
            {
                  transform.localScale  = new Vector3 (1, 1, 1);
            }
            else if (moveInput < 0)
            {
                transform.localScale = new Vector3 (-1, 1, 1);
            }
            }
            animator.SetBool("isJumping", !isGrounded);

            regenTimer += Time.deltaTime;
            if (regenTimer >= 5f)
        {
            Heal(5);
            regenTimer = 0f;
        }
        if (Input.GetKeyDown(KeyCode.Q) && !isSliding)
        {
            StartSlide(moveInput);
        }
        if (isSliding)
        {
            SlideUpdate();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Q) && !isSliding)
        {
            StartCoroutine(Slide());
        }
        

    
    }
    void StartSlide(float direction)
    {
        isSliding = true;
        slideTimer = slideDuration;
        normalCollider.enabled = false;
    slideCollider.enabled = true;

        rb.velocity = new Vector2(direction * slideSpeed, rb.velocity.y);
        animator.SetBool("isSliding", true);
    }
    void SlideUpdate()
    {
        slideTimer -= Time.deltaTime;

        if(slideTimer <= 0f)
        {
            EndSlide();
        }
    }
    void EndSlide()
    {
        isSliding = false;
        slideCollider.enabled = false;
    normalCollider.enabled = true;
        animator.SetBool("isSliding", false);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

            if (currentHealth == 0)
        {
            Die();
        }

            HealthFill.fillAmount = (float)currentHealth / maxHealth;
            Debug.Log("Player terkena damage:" + damage + "Sisa HP:" + currentHealth);

            UpdateHealthUI();           
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if ( currentHealth > maxHealth)
             currentHealth = maxHealth;
            
            UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        HealthFill.fillAmount = (float)currentHealth / maxHealth;
    }

    void Die()
{
    Debug.Log("Player Mati!");

    
    rb.velocity = Vector2.zero;
    moveSpeed = 0;

   
    this.enabled = false;

   
    animator.SetBool("isDead", true);
    Invoke("RestartLevel", 2f);

}
    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void FixedUpdate()
    {
        if(isSliding)
        return;        
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        
    }

    void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("EnemyAI"))
    {
        GetComponent<Player>().TakeDamage(100);
    }
}
}

