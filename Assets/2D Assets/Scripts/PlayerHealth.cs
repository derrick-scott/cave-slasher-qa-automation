using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets._2D;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    private Animator animator;
    private bool canMove = true;
    private Rigidbody2D rb;
    public Text gameOverText;

    public Button Restart;
    public Button Quit;
    public AudioClip hitSound;

    public PlayerHealth playerHealth;

    [Header("Knockback Settings")]
    public float knockbackForce = 18f;
    public float knockbackDuration = 0.4f; // Reduced from 0.6f
    public float minimumGroundedTime = 0.2f; // New: minimum time before control can be restored
    public AnimationCurve knockbackCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.3f, 0.5f), new Keyframe(1, 0));

    [Header("Damage Immunity")]
    public float damageImmunityDuration = 1f;
    public bool isDamageImmune = false;
    private float damageImmunityTimer = 0f;

    [Header("Death Screen")]
    public float deathScreenFallbackDelay = 3f;
    private bool deathScreenShown = false;

    private bool isKnockedBack = false;
    private float knockbackTimer = 0f;
    private Vector2 knockbackDirection;
    private PlatformerCharacter2D playerController;
    private Platformer2DUserControl inputController;
    private bool wasGroundedWhenHit = false;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerController = GetComponent<PlatformerCharacter2D>();
        inputController = GetComponent<Platformer2DUserControl>();
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
    }
    
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public void TakeDamage(int damage)
    {
        // Check for damage immunity
        if (isDamageImmune)
        {
            Debug.Log("Player is immune to damage");
            return;
        }
        
        if (playerController != null)
        {
            StartCoroutine(playerController.ScreenShake(0.1f, 0.2f));
        }

        Debug.Log("Player took damage: " + damage);

        currentHealth -= damage;
        
        // Start damage immunity period
        StartCoroutine(DamageImmunity());

        SFXManager.instance.PlaySFXClip(hitSound, transform, 1f);


        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Trigger damage animation if the trigger is not already set
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("takehit"))
            {
                animator.SetTrigger("takehit");
                
                // Turn off the "TakeHit" trigger after a delay
                StartCoroutine(ResetTakeHitTrigger());
                // ignore player collision for short time
                StartCoroutine(IgnorePlayerCollisions());
            }   
        }
    }
   
        // Add this new coroutine method:
    private IEnumerator DamageImmunity()
    {
        isDamageImmune = true;
        damageImmunityTimer = 0f;
        
        // Optional: Add visual feedback (flashing)
        StartCoroutine(DamageFlashing());
        
        yield return new WaitForSeconds(damageImmunityDuration);
        
        isDamageImmune = false;
        Debug.Log("Damage immunity ended");
    }

    // Add visual feedback during immunity:
    private IEnumerator DamageFlashing()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) yield break;
        
        // Calculate flash interval to perfectly fit the immunity duration
        int totalFlashes = Mathf.FloorToInt(damageImmunityDuration / 0.2f);
        float actualFlashInterval = damageImmunityDuration / (totalFlashes * 2); // *2 because each cycle has on+off
        
        float elapsed = 0f;
        Color originalColor = spriteRenderer.color;
        
        while (elapsed < damageImmunityDuration)
        {
            // Flash to semi-transparent
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);
            yield return new WaitForSeconds(actualFlashInterval);
            
            // Flash back to normal
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(actualFlashInterval);
            
            elapsed += actualFlashInterval * 2;
        }
        
        // Ensure we end on full opacity
        spriteRenderer.color = originalColor;
    }

    private IEnumerator ResetTakeHitTrigger()
    {
        Debug.Log("Resetting hit animation trigger.");
        yield return new WaitForSeconds(2f); 
        animator.ResetTrigger("takehit");
    }
    
    private IEnumerator IgnorePlayerCollisions()
    {
        // Get all colliders attached to the GameObject
        Collider2D[] colliders = GetComponents<Collider2D>();

        // Find all colliders tagged as "Player"
        Collider2D[] playerColliders = GameObject.FindGameObjectWithTag("Player").GetComponents<Collider2D>();

        // Temporarily ignore collisions between the enemy and the player
        foreach (Collider2D enemyCollider in colliders)
        {
            foreach (Collider2D playerCollider in playerColliders)
            {
                Physics2D.IgnoreCollision(enemyCollider, playerCollider, true);
            }
        }

        yield return new WaitForSeconds(1f); // Adjust the duration as needed

        // Re-enable collisions between the enemy and the player
        foreach (Collider2D enemyCollider in colliders)
        {
            foreach (Collider2D playerCollider in playerColliders)
            {
                Physics2D.IgnoreCollision(enemyCollider, playerCollider, false);
            }
        }
    }

    public void Die()
    {
        // Perform actions for player death
        PlayDeathAnimation();
        canMove = false;
       
        rb.velocity = Vector2.zero; // Set the velocity to zero
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;
        rb.isKinematic = true; // Set the Rigidbody2D to kinematic to prevent further movement
    
        if (playerController != null)
        {
            playerController.m_Dead = true;
        }

        StartCoroutine(ShowDeathScreenFallback());
    }
    
    // Safety net: the death screen normally appears from an animation event at the end of the
    // death animation. If that animation never plays (BUG-007), show the screen anyway.
    private IEnumerator ShowDeathScreenFallback()
    {
        yield return new WaitForSeconds(deathScreenFallbackDelay);

        if (!deathScreenShown)
        {
            DeathScreen();
        }
    }

    public void ApplyKnockback(Vector2 direction)
    {
        if (isDamageImmune || isKnockedBack || (playerController != null && playerController.m_Dead)) return;
        
        Debug.Log("Applying knockback to player with direction: " + direction);
        
        // Check if player is grounded when hit
        wasGroundedWhenHit = IsGrounded();
        
        isKnockedBack = true;
        knockbackTimer = 0f;
        knockbackDirection = direction.normalized;

        // Clear input state to prevent input persistence
        if (inputController != null)
        {
            inputController.ClearInputs();
        }

        // Disable player controller and input during knockback
        if (playerController != null)
        {
            playerController.enabled = false;
        }
        
        if (inputController != null)
        {
            inputController.enabled = false;
        }
        
        // Apply knockback impulse once - let physics handle the rest
        Vector2 knockbackForce2D = new Vector2(
            knockbackDirection.x * knockbackForce,
            wasGroundedWhenHit ? knockbackForce * 0.6f : knockbackForce * 0.3f // More upward force if grounded
        );
        
        rb.velocity = knockbackForce2D;
        
        // Start the knockback coroutine
        StartCoroutine(HandleKnockback());
    }

    private IEnumerator HandleKnockback()
    {
        // Phase 1: Initial knockback with reduced control over physics
        while (knockbackTimer < knockbackDuration)
        {
            knockbackTimer += Time.deltaTime;
            float normalizedTime = knockbackTimer / knockbackDuration;
            
            // Only apply horizontal force reduction, let gravity handle vertical naturally
            float horizontalForce = knockbackCurve.Evaluate(normalizedTime);
            rb.velocity = new Vector2(
                knockbackDirection.x * knockbackForce * horizontalForce,
                rb.velocity.y // Let gravity work naturally
            );
            
            yield return null;
        }
        
        // Phase 2: Wait for landing or minimum air time before restoring control
        yield return StartCoroutine(WaitForSafeControlRestoration());
        
        // Restore control
        RestorePlayerControl();
    }
    
    private IEnumerator WaitForSafeControlRestoration()
    {
        float waitTimer = 0f;
        
        // Wait for either:
        // 1. Player to be grounded AND minimum time has passed
        // 2. Maximum wait time exceeded (safety fallback)
        while (waitTimer < 1f) // Maximum 1 second wait
        {
            waitTimer += Time.deltaTime;
            
            // If player is grounded and minimum time has passed, we can restore control
            if (IsGrounded() && waitTimer >= minimumGroundedTime)
            {
                break;
            }
            
            yield return null;
        }
    }
    
    public bool IsInKnockback()
{
    return isKnockedBack;
}

    private void RestorePlayerControl()
    {
        // reset attack state
        if (playerController != null)
        {
            playerController.ForceResetAttackState();
        }

        isKnockedBack = false;
        knockbackTimer = 0f;
        
        // Clear any lingering input before re-enabling
        if (inputController != null)
        {
            inputController.ClearInputs();
        }

        // Re-enable player controller and input
        if (playerController != null)
        {
            playerController.enabled = true;
        }
        
        if (inputController != null)
        {
            inputController.enabled = true;
        }
    }
    
    // Helper method to check if player is grounded
    private bool IsGrounded()
    {
        // Use the same ground check as PlatformerCharacter2D
        Transform groundCheck = transform.Find("GroundCheck");
        if (groundCheck != null)
        {
            LayerMask groundLayer = LayerMask.GetMask("Default"); // Adjust layer as needed
            return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        }
        
        // Fallback: simple raycast downward
        return Physics2D.Raycast(transform.position, Vector2.down, 1.1f, LayerMask.GetMask("Default"));
    }

    private void PlayDeathAnimation()
    {
        // Play the death animation
        animator.SetTrigger("death");        
    }
    
    public void DeathScreen()
    {
        deathScreenShown = true;

        // Disable the animator
        animator.enabled = false;

        gameOverText.enabled = true;
            
        // This freezes the game
        Time.timeScale = 0;
        
        if (Restart != null)
        {
             Restart.gameObject.SetActive(true);
        }

        if (Quit != null)
        {
             Quit.gameObject.SetActive(true);
        }
    }

    // Getter for knockback state - useful for other scripts
    public bool IsKnockedBack()
    {
        return isKnockedBack;
    }
   
    void Update()
    {
        
    }
}