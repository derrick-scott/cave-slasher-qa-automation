using System;
using UnityEngine;
using System.Collections;

using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    [SerializeField] private AudioClip[] damageSoundClips;
    [SerializeField] private AudioClip[] hitSoundClips;

   [Header("Movement")]
    public float moveSpeed = 5f;
    public float detectionRange = 5f;
    public int damageAmount = 10;
    public bool shouldFlip = false;
    public int maxHealth = 3;
    public bool isFlying = false;
    
    [Header("Knockback Settings")]
    public float knockbackForce = 10f;
    public float knockbackDuration = 0.4f;
    public AnimationCurve knockbackCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.3f, 0.5f), new Keyframe(1, 0));
    
    [Header("Hit Response Timing")]
    public float hitStunDuration = 0.3f;
    public float hitFlashDuration = 0.1f;
    
    private int currentHealth;
    private bool isHit = false;
    private int hitsTaken = 0;
    private bool isKnockedBack = false;
    private float originalMoveSpeed;
    private bool isDying = false;
    private float originalDetectionRange;

    private Transform player;
    private Animator animator;
    private Rigidbody2D rb;
    private bool isMoving = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Simplified state machine
    private enum EnemyState
    {
        Normal,
        HitStun,
        Knockback,
        Dying
    }
    private EnemyState currentState = EnemyState.Normal;

    public int CurrentHealth => currentHealth;
    public bool IsDying => isDying;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        currentHealth = maxHealth;
        originalMoveSpeed = moveSpeed;
        originalDetectionRange = detectionRange;
        originalColor = spriteRenderer.color;
    }

    void Update()
    {
        // State-based update for cleaner flow
        switch (currentState)
        {
            case EnemyState.Normal:
                HandleNormalBehavior();
                break;
            case EnemyState.HitStun:
                HandleHitStunBehavior();
                break;
            case EnemyState.Knockback:
                // Knockback is handled entirely by coroutine
                break;
            case EnemyState.Dying:
                // Do nothing, death animation is playing
                break;
        }
    }

    private void HandleNormalBehavior()
    {
        // Check if player is within detection range
        if (Vector3.Distance(transform.position, player.position) <= detectionRange)
        {
            Vector3 direction;

            if (isFlying)
            {
                direction = (player.position - transform.position).normalized;
            }
            else
            {
                direction = new Vector3(player.position.x - transform.position.x, 0f, 0f).normalized;
            }

            // Move using rigidbody velocity
            if (isFlying)
            {
                rb.velocity = new Vector2(direction.x * moveSpeed, direction.y * moveSpeed);
            }
            else
            {
                rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
            }

            isMoving = true;
            animator.SetBool("walk", true);

            // Handle sprite flipping
            if (direction.x > 0 && transform.localScale.x > 0)
            {
                FlipSprite(false);
            }
            else if (direction.x < 0 && transform.localScale.x < 0)
            {
                FlipSprite(true);
            }
        }
        else
        {
            // Stop movement
            if (isFlying)
            {
                rb.velocity = Vector2.zero;
            }
            else
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
            }
            
            isMoving = false;
            animator.SetBool("walk", false);
        }
    }

    private void HandleHitStunBehavior()
    {
        // Stop movement during hit stun
        if (isFlying)
        {
            rb.velocity = Vector2.zero;
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
        
        animator.SetBool("walk", false);
    }

    // PUBLIC METHOD - Called by AttackCollider when player hits this enemy
    public void OnHitByPlayer(Vector2 knockbackDirection)
    {
        if (currentState == EnemyState.Dying) return;
        
        //play SFX
        SFXManager.instance.PlayRandomSFXClip(hitSoundClips, transform, 1f);
        SFXManager.instance.PlayRandomSFXClip(damageSoundClips, transform, 1f);
        
        Debug.Log("Enemy hit by player's attack.");
        
        // Start the hit response
        StartCoroutine(HitResponse(knockbackDirection));
    }

    private IEnumerator HitResponse(Vector2 knockbackDir)
    {
        // Immediate hit response for better game feel
        currentState = EnemyState.HitStun;
 
        // Trigger hit animation
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("takehit"))
        {
            animator.SetTrigger("takehit");
        }
        
        // Visual feedback - flash red briefly
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;

        // Apply knockback after visual feedback
        ApplyKnockback(knockbackDir);
        
        // Wait for hit stun duration
        yield return new WaitForSeconds(hitStunDuration - hitFlashDuration);
        
        // Reset hit trigger
        animator.ResetTrigger("takehit");
        
        // Return to normal state if not being knocked back
        if (currentState == EnemyState.HitStun)
        {
            currentState = EnemyState.Normal;
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentState == EnemyState.Dying) return;
        
        currentHealth -= damage;
        hitsTaken++;

        if (currentHealth <= 0 || hitsTaken >= 3)
        {
            Die(); 
        }
    }

    public void Die()
    {
        if (isDying) return; // Prevent multiple death calls
        
        isDying = true;
        currentState = EnemyState.Dying;
        
        // Stop all movement and physics
        isKnockedBack = false;
        detectionRange = 0f;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        
        // Disable ALL colliders to prevent any interactions
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
    {
        col.enabled = false;
    }
    

        animator.SetTrigger("death");
    }

    public void ClearEnemy()
    {
        gameObject.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && currentState != EnemyState.Dying)
        {
            // Early exit if enemy is dying or dead
            if (currentState == EnemyState.Dying || isDying) return;

            Debug.Log("Enemy collided with player");
            
            // Calculate knockback direction from enemy to player
            Vector2 knockbackDir = (collision.transform.position - transform.position).normalized;
            
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                // Apply knockback first, then damage
                playerHealth.ApplyKnockback(knockbackDir);
                
                playerHealth.TakeDamage(damageAmount);
            }
        }
    }

    void FlipSprite(bool faceLeft)
    {
        Vector3 scale = transform.localScale;
        scale.x = faceLeft ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    public void ApplyKnockback(Vector2 direction)
    {
        if (isKnockedBack || currentState == EnemyState.Dying) return;
        
        Debug.Log("Applying knockback to enemy with direction: " + direction);
        
        isKnockedBack = true;
        currentState = EnemyState.Knockback;
        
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
        Vector2 knockbackVelocity = new Vector2(
            knockbackDir.x * knockbackForce,
            isFlying ? knockbackDir.y * knockbackForce : knockbackForce * 0.6f // Upward force for grounded enemies
        );
        rb.velocity = knockbackVelocity;
        
        // Gradually reduce knockback over time using the curve
        while (knockbackTimer < knockbackDuration)
        {
            knockbackTimer += Time.deltaTime;
            float normalizedTime = knockbackTimer / knockbackDuration;
            
            float forceMultiplier = knockbackCurve.Evaluate(normalizedTime);
            
            if (isFlying)
            {
                // Flying enemies get both horizontal and vertical control
                rb.velocity = new Vector2(
                    knockbackDir.x * knockbackForce * forceMultiplier,
                    knockbackDir.y * knockbackForce * forceMultiplier
                );
            }
            else
            {
                // Ground enemies only get horizontal control, gravity handles vertical
                rb.velocity = new Vector2(
                    knockbackDir.x * knockbackForce * forceMultiplier,
                    rb.velocity.y
                );
            }
            
            yield return null;
        }
        
        // Simple wait period before restoring AI (no complex grounding checks)
        yield return new WaitForSeconds(0.2f);
        
        // Restore AI control
        RestoreEnemyAI();
    }
    
    private void RestoreEnemyAI()
    {
        isKnockedBack = false;
        moveSpeed = originalMoveSpeed;
        detectionRange = originalDetectionRange;
        currentState = EnemyState.Normal;
    }
}