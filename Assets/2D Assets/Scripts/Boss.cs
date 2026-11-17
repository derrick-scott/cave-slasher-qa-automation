using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float detectionRange = 5f;
    public int damageAmount = 10;
    public float attackRange = 4f;
    public bool faceRight = true;
    public int maxHealth = 3;
    
    [Header("Knockback Settings")]
    public float knockbackForce = 8f;
    public float knockbackDuration = 0.6f;
    public AnimationCurve knockbackCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.4f, 0.6f), new Keyframe(1, 0));
    
    [Header("Damage Settings")]
    public float invincibilityDuration = 0.2f; // How long boss is invincible after taking damage
    
    private int currentHealth;
    private bool isHit = false;
    private int hitsTaken = 0;
    private bool isAttacking = false;
    private bool dead = false;
    private bool isInCooldown = false;
    private bool isKnockedBack = false;
    private bool isInvincible = false; // NEW: Invincibility flag
    private float originalMoveSpeed;
    private float originalDetectionRange;

    [SerializeField] private AudioClip[] BossSwingClips;
    [SerializeField] private AudioClip[] BossScreamClips;
    [SerializeField] private AudioClip[] BossImpactClips;
   
    public GameObject attackColliderPrefab;
    private Transform player;
    private Animator animator;
    private Rigidbody2D rb;

    private PlayerHealth playerHealth;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        originalMoveSpeed = moveSpeed;
        originalDetectionRange = detectionRange;
    }

    void Update()
    {
        // Don't do anything if attacking, in cooldown, knocked back, or dead
        if (isAttacking || isInCooldown || isKnockedBack || dead)
            return;

        Vector3 direction = Vector3.zero;

        // Check if player is within detection range & if not hit
        if (!isHit &&
            playerHealth != null &&
            playerHealth.GetCurrentHealth() > 0 &&
            Vector3.Distance(transform.position, player.position) <= detectionRange)
        {
           //Moves towards player if not in attack range
           if (Vector3.Distance(transform.position, player.position) > attackRange)
           {
            direction = (player.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime);
           }
           else
           {
            //stop walking and initiate attack animation
            animator.SetBool("walk", false);
            StartCoroutine(Attack());
           }

            // Trigger walk animation if not already walking
            if (!animator.GetBool("walk"))
            {
            StartCoroutine(TriggerWalkAnimation());
            }
        
            // Flip sprite if moving right
            if (direction.x > 0)
            {
                FlipSprite(false); // Flip sprite to face right
            }
            // Flip sprite if moving left
            else if (direction.x < 0)
            {
                FlipSprite(true); // Flip sprite to face left
            }

        }
        else
        {
            Debug.Log("Player out of detection range");
            
            // Stop walking and reset animation
            animator.SetBool("walk", false);
        }
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        animator.SetTrigger("attack");

        // Apply cooldown after the attack
        StartCoroutine(BossCooldown(0.5f));

        // Wait for the duration of the attack animation
        yield return new WaitForSeconds(1.0f);

        // Set attacking flag back to false
        isAttacking = false;
    }

    //animation event   
    public void OnAttackStart()
    {
        //play sound
        SFXManager.instance.PlayRandomSFXClip(BossSwingClips, transform, 1f);
    }
   
    //animation event   
    public void OnAttackHit()
    {
        //play sound
        SFXManager.instance.PlayRandomSFXClip(BossImpactClips, transform, 0.5f);

        //spawn attack collider
        GameObject attackCollider = null; // Declare attackCollider here

        // Check if the boss is still in the attack animation
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            // Instantiate the attack collider prefab
            attackCollider = Instantiate(attackColliderPrefab, transform.position, Quaternion.identity);
        }

        // Position the attack collider based on facing direction
        
        if (attackCollider != null)
        {
            if (faceRight)
                {
                    attackCollider.transform.position += new Vector3(1.0f, 0f, 0f); // Adjust the offset as needed
                }
            else
                {
                    attackCollider.transform.position += new Vector3(-1.0f, 0f, 0f); // Adjust the offset as needed
                }

                // Adjust rotation based on facing direction
                Vector3 eulerRotation = attackCollider.transform.eulerAngles;
                eulerRotation.y = faceRight ? 0f : 180f;
                attackCollider.transform.eulerAngles = eulerRotation;

                // Set the attack collider's owner to ignore collisions with the boss
                Physics2D.IgnoreCollision(attackCollider.GetComponent<Collider2D>(), GetComponent<Collider2D>());

                // Destroy the attack collider after a short duration
                Destroy(attackCollider, 0.05f); // Adjust the duration as needed

        }
    }

    public void OnAttackScream()
    {
      SFXManager.instance.PlayRandomSFXClip(BossScreamClips, transform, 1f);
    }

    IEnumerator BossCooldown(float cooldownDuration)
    {
        // Temporarily disable boss movement during the cooldown period
        isInCooldown = true;

        // Wait for the cooldown duration
        yield return new WaitForSeconds(cooldownDuration);

        // Re-enable boss movement after the cooldown period
        isInCooldown = false; 
    }

    private IEnumerator TriggerWalkAnimation()
    {
        // Set walk animation to true
        animator.SetBool("walk", true);

        // Wait for a short duration before resetting the walk animation
        yield return new WaitForSeconds(1.0f); 

        // Reset walk animation
        animator.SetBool("walk", false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {   
        // Check if collided with player's attack collider
        if (other.CompareTag("PlayerAttack"))
        {
            Debug.Log("Boss hit by player's attack.");
            
            // Calculate knockback direction away from player
            Vector2 knockbackDirection = (transform.position - player.position).normalized;
            
            // Apply knockback before damage for better game feel
            ApplyKnockback(knockbackDirection);
            
            // Damage the boss
            TakeDamage(1);
        }
        // Check if collided with the player
        else if (other.CompareTag("Player"))
        {
            Debug.Log("Boss hit the player.");

            // Get the PlayerHealth component from the player
            PlayerHealth playerHealth = other.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
                playerHealth.ApplyKnockback(knockbackDir);  
                playerHealth.TakeDamage(1);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (dead || isInvincible) return; // Line 1: Added invincibility check
        
        isInvincible = true; // Line 2: Set invincible immediately
        
        //play sound
        SFXManager.instance.PlayRandomSFXClip(BossScreamClips, transform, 1f);

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
             Die(); 
        }
        else
        {
            // Trigger damage animation if the trigger is not already set
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("takehit"))
            {
                StartCoroutine(PlayTakeHitAnimation());
                StartCoroutine(BossCooldown(0.5f));
            }   
        }
        
        StartCoroutine(InvincibilityFrames()); // Line 3: Start invincibility timer
    }

    // NEW: Invincibility frames coroutine
    private IEnumerator InvincibilityFrames()
    {
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    IEnumerator PlayTakeHitAnimation()
    {
        isHit = true; // Set isHit flag to true
        animator.SetTrigger("takehit");

        // Wait for the duration of the hit animation
        yield return new WaitForSeconds(1f);

        isHit = false; // Reset isHit flag to false
        animator.ResetTrigger("takehit");
    }

    public void ApplyKnockback(Vector2 direction)
    {
        if (isKnockedBack || dead) return;
        
        Debug.Log("Applying knockback to boss with direction: " + direction);
        
        isKnockedBack = true;
        
        // Disable AI behavior during knockback
        detectionRange = 0f;
        moveSpeed = 0f;
        
        // Stop current animations
        animator.SetBool("walk", false);
        
        // Start knockback coroutine
        StartCoroutine(HandleKnockback(direction));
    }
    
    private IEnumerator HandleKnockback(Vector2 direction)
    {
        float knockbackTimer = 0f;
        Vector2 knockbackDir = direction.normalized;
        
        // Apply initial knockback force
        Vector2 knockbackVelocity = new Vector2(knockbackDir.x * knockbackForce, knockbackForce * 0.5f);
        rb.velocity = knockbackVelocity;
        
        // Gradually reduce knockback over time
        while (knockbackTimer < knockbackDuration)
        {
            knockbackTimer += Time.deltaTime;
            float normalizedTime = knockbackTimer / knockbackDuration;
            
            // Apply curve-based force reduction
            float forceMultiplier = knockbackCurve.Evaluate(normalizedTime);
            
            rb.velocity = new Vector2(
                knockbackDir.x * knockbackForce * forceMultiplier,
                rb.velocity.y // Let gravity handle vertical component naturally
            );
            
            yield return null;
        }
        
        // Restore boss AI
        RestoreBossAI();
    }
    
    private void RestoreBossAI()
    {
        isKnockedBack = false;
        moveSpeed = originalMoveSpeed;
        detectionRange = originalDetectionRange;
    }

    public void Die()
    {
        dead = true;
        Debug.Log("Boss died!");

        // Set detection range to 0 or a very small value to prevent further detection
        detectionRange = 0f;

        animator.SetTrigger("death");
    }

    public void OnDeathAnimFinished()
    {
        gameObject.SetActive(false);
    }

    void FlipSprite(bool faceRight)
    {
        // Determine the direction to flip the sprite based on the argument
        float facingDirection = faceRight ? 1f : -1f;

        // Get the current local scale of the enemy
        Vector3 scale = transform.localScale;

        // Set the scale's x component to the facing direction
        scale.x = Mathf.Abs(scale.x) * facingDirection;

        // Apply the new scale to the enemy's local scale
        transform.localScale = scale;
    }
}