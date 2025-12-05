using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 5f;
    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isChasing = false;

    // tambahkan dua collider
    public Collider2D triggerCollider; // untuk tembus tembok
    public Collider2D bodyCollider;    // untuk tabrak player
    public Transform stopPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // pastikan default
        triggerCollider.isTrigger = true;
        bodyCollider.isTrigger = false;
    }

    void Update()
    {
        if (player == null) return;

        if (isChasing)
        {
            ChasePlayer();
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= chaseRange)
        {
            StartChase();
        }
    }

    void ChasePlayer()
    {
        animator.SetBool("isRunning", true);

        if(transform.position.x >= stopPoint.position.x)
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("isRunning", false);
            isChasing = false;
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );

        // musuh melihat ke arah player
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }

    public void StartChase()
    {
        if (isChasing) return;

        isChasing = true;

        triggerCollider.enabled = true;
        bodyCollider.enabled = true;

        triggerCollider.isTrigger = true; // tembus tembok
        bodyCollider.isTrigger = false;   // tabrak player

        Debug.Log("Enemy mulai mengejar!");
    }

    public void StopChase()
    {
        isChasing = false;
        animator.SetBool("isRunning", false);

        triggerCollider.isTrigger = true;
        bodyCollider.isTrigger = false;
    }

    // PERBAIKAN → gunakan Collider2D, bukan Collision2D
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Player>().TakeDamage(100);
        }
    }
}
