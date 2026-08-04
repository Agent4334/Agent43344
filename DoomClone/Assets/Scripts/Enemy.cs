using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 3f;
    public float damage = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;

    [Header("Detection")]
    public float detectionRange = 20f;
    public LayerMask playerLayer;

    private float currentHealth;
    private Transform player;
    private CharacterController controller;
    private float lastAttackTime = 0f;
    private bool isDead = false;
    private Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Check if player is in detection range
        if (distanceToPlayer <= detectionRange)
        {
            // Move towards player
            if (distanceToPlayer > attackRange)
            {
                Vector3 direction = (player.position - transform.position).normalized;
                direction.y = 0; // Keep enemy on ground
                controller.Move(direction * moveSpeed * Time.deltaTime);
                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
                
                if (animator != null)
                    animator.SetBool("IsWalking", true);
            }
            else
            {
                // Attack player
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                    lastAttackTime = Time.time;
                }
                
                if (animator != null)
                    animator.SetBool("IsWalking", false);
            }
        }
    }

    void Attack()
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        // Deal damage to player
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log("Enemy took damage: " + amount + ", Health: " + currentHealth);

        if (animator != null)
            animator.SetTrigger("Hit");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Enemy died!");
        
        if (animator != null)
            animator.SetTrigger("Die");

        // Disable collision and destroy after animation
        gameObject.layer = 0; // Default layer
        Destroy(gameObject, 2f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
