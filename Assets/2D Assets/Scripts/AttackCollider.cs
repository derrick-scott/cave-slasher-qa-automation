using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets._2D;

public class AttackCollider : MonoBehaviour
{
    private PlatformerCharacter2D owner;
    private bool hasHit = false; // Prevent multiple hits per swing
    
    public void SetOwner(PlatformerCharacter2D playerController)
    {
        owner = playerController;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return; // One hit per swing
        
        if (other.CompareTag("Enemy"))
        {
            hasHit = true;
            
            // Get hit position for effects
            Vector3 hitPosition = other.ClosestPoint(transform.position);
            
            // Notify owner of successful hit for screen shake and effects
            if (owner != null)
            {
                owner.OnSuccessfulHit(hitPosition);
            }
            
            // Apply damage and hit response to enemy
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
                
                // Trigger the full hit response (includes color flash, animations, etc.)
                enemy.OnHitByPlayer(knockbackDir);
                
                // Apply damage using the attacker's damage value (falls back to 1 if no owner was set)
                int damage = owner != null ? owner.attackDamage : 1;
                enemy.TakeDamage(damage);
            }
            
            Debug.Log("Attack hit enemy - should trigger screen shake and color flash");
        }
    }
    
    void Start()
    {
        // Make sure this collider is tagged as "PlayerAttack" so enemies can detect it
        if (!gameObject.CompareTag("PlayerAttack"))
        {
            Debug.LogWarning("AttackCollider should be tagged as 'PlayerAttack'");
        }
    }

    void Update()
    {
        
    }
}