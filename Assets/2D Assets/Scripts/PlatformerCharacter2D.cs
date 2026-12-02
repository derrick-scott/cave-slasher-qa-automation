using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace UnityStandardAssets._2D
{
    public class PlatformerCharacter2D : MonoBehaviour
    {
        [SerializeField] private float m_MaxSpeed = 10f;
        [SerializeField] private float m_JumpForce = 400f;
        [SerializeField] private bool m_AirControl = false;
        [SerializeField] private LayerMask m_WhatIsGround;


        private Transform m_GroundCheck;
        const float k_GroundedRadius = .2f;
        private bool m_Grounded;
        private Transform m_CeilingCheck;
        const float k_CeilingRadius = .01f;
        private Animator m_Anim;
        private Rigidbody2D m_Rigidbody2D;
        private bool m_FacingRight = true;
        private bool m_Attack1;
        public bool m_Dead;
        private PlayerHealth playerHealth;
        private bool canTakeDamage = true;
        private float damageDelay = 2f;

        // UI
        public Text youWinText;
        public Button continueButton;

        // Attack System
        public GameObject attackColliderPrefab1;
        public float offsetX = 1.0f;
        public float offsetY = 0.0f;
        public int attackDamage = 1;
        
        [Header("Combat Settings")]
        public bool allowAttackMovement = true;
        public float attackMovementSpeed = 0.6f;
        
        private GameObject currentAttackCollider;
        private bool isAttacking = false;

        [Header("Combat Feel")]
        public float hitStop = 0.05f;
        public float screenShakeIntensity = 0.1f;
        [SerializeField] private AudioClip[] swingSounds;
        public AudioClip hitSound;
        public ParticleSystem hitEffect;

        private void Awake()
        {
            m_GroundCheck = transform.Find("GroundCheck");
            m_CeilingCheck = transform.Find("CeilingCheck");
            m_Anim = GetComponent<Animator>();
            m_Rigidbody2D = GetComponent<Rigidbody2D>();
            playerHealth = GetComponent<PlayerHealth>();
        }

        public bool CanAttack()
        {
            if (m_Dead) return false;
            
            // Check if player is in knockback state
            if (playerHealth != null && playerHealth.IsInKnockback())
                return false;
                
            // Simple check - can only attack when not already attacking
            return !isAttacking;
        }

        public void Attack1()
        {
            if (!m_Attack1 && !m_Dead && CanAttack())
            {
                ExecuteAttack1();
            }
        }

        private void ExecuteAttack1()
        {
            m_Attack1 = true;
            isAttacking = true;
            
            // Clean up any existing attack collider
            if (currentAttackCollider != null)
            {
                Destroy(currentAttackCollider);
                currentAttackCollider = null;
            }
            
            m_Anim.SetTrigger("Attack1");
            
            if (!allowAttackMovement)
            {
                m_Rigidbody2D.velocity = new Vector2(m_Rigidbody2D.velocity.x * 0.5f, m_Rigidbody2D.velocity.y);
            }
        }

        // Animation Events
        public void OnAttackStart()
        {
            SpawnAttackCollider();
            
            //play swing sfx
            SFXManager.instance.PlayRandomSFXClip(swingSounds, transform, 1f);
            isAttacking = true;
        }

        public void OnAttackEnd()
        {
            DestroyAttackCollider();
            isAttacking = false;
            ResetAttackFlags();
        }

        private void SpawnAttackCollider()
        {
            GameObject attackPrefab = attackColliderPrefab1;
    
            if (attackPrefab != null)
            {
                currentAttackCollider = Instantiate(attackPrefab, transform.position, Quaternion.identity);
        
                Vector3 offset = new Vector3(m_FacingRight ? offsetX : -offsetX, offsetY, 0f);
                currentAttackCollider.transform.position += offset;
        
                Vector3 eulerRotation = currentAttackCollider.transform.eulerAngles;
                eulerRotation.y = m_FacingRight ? 0f : 180f;
                currentAttackCollider.transform.eulerAngles = eulerRotation;
        
                Physics2D.IgnoreCollision(currentAttackCollider.GetComponent<Collider2D>(), GetComponent<Collider2D>());
        
                AttackCollider attackScript = currentAttackCollider.GetComponent<AttackCollider>();
                if (attackScript != null)
                {
                    attackScript.SetOwner(this);
                }
            }
        }

        private void DestroyAttackCollider()
        {
            if (currentAttackCollider != null)
            {
                Destroy(currentAttackCollider);
                currentAttackCollider = null;
            }
        }

        public void OnSuccessfulHit(Vector3 hitPosition)
        {
            StartCoroutine(HitStop());
            StartCoroutine(ScreenShake(0.1f, screenShakeIntensity));
    
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, hitPosition);
            }
    
            if (hitEffect != null)
            {
                Instantiate(hitEffect, hitPosition, Quaternion.identity);
            }
        }

        private IEnumerator HitStop()
        {
            float originalTimeScale = Time.timeScale;
            Time.timeScale = 0.1f;
            yield return new WaitForSecondsRealtime(hitStop);
            Time.timeScale = originalTimeScale;
        }

        public IEnumerator ScreenShake(float duration, float intensity)
        {
            if (Camera.main == null) yield break;
    
            Vector3 originalPos = Camera.main.transform.position;
            float elapsed = 0f;
    
            while (elapsed < duration)
            {
                float x = UnityEngine.Random.Range(-1f, 1f) * intensity;
                float y = UnityEngine.Random.Range(-1f, 1f) * intensity;
        
                Camera.main.transform.position = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
        
                elapsed += Time.deltaTime;
                yield return null;
            }
    
            Camera.main.transform.position = originalPos;
        }

        public void Move(float move, bool crouch, bool jump)
        {
            if (m_Dead) return;

            // Don't allow movement during knockback
            if (playerHealth != null && playerHealth.IsInKnockback())
            {
                return;
            }

            if (isAttacking && allowAttackMovement)
            {
                move *= attackMovementSpeed;
            }
            else if (isAttacking && !allowAttackMovement)
            {
                move *= 0.1f; // Minimal movement during attack
            }

            if (m_Grounded || m_AirControl)
            {
                m_Anim.SetFloat("Speed", Mathf.Abs(move));
                m_Rigidbody2D.velocity = new Vector2(move * m_MaxSpeed, m_Rigidbody2D.velocity.y);

                if (move > 0 && !m_FacingRight)
                {
                    Flip();
                }
                else if (move < 0 && m_FacingRight)
                {
                    Flip();
                }
            }

            if (m_Grounded && jump && m_Anim.GetBool("Ground"))
            {
                m_Grounded = false;
                m_Anim.SetBool("Ground", false);
                m_Rigidbody2D.AddForce(new Vector2(0f, m_JumpForce));
            }
        }

        private void FixedUpdate()
        {
            if (m_Dead) return;

            m_Grounded = false;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(m_GroundCheck.position, k_GroundedRadius, m_WhatIsGround);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].gameObject != gameObject)
                    m_Grounded = true;
            }
            m_Anim.SetBool("Ground", m_Grounded);
            m_Anim.SetFloat("vSpeed", m_Rigidbody2D.velocity.y);
        }

        private void Flip()
        {
            if (m_Dead) return;

            m_FacingRight = !m_FacingRight;
            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }

        private void ResetAttackFlags()
        {
            m_Attack1 = false;
        }

        public void OnAttackAnimationFinished()
        {
            ResetAttackFlags();
        }

        // Public method to force reset attack state 
        public void ForceResetAttackState()
        {
            isAttacking = false;
            ResetAttackFlags();
            DestroyAttackCollider();
        }

        private HashSet<GameObject> processedCollisions = new HashSet<GameObject>();

        private void OnTriggerEnter2D(Collider2D other)
        {
                // Prevent multiple triggers from the same object
            if (processedCollisions.Contains(other.gameObject))
                return;
           
            if (other.CompareTag("BossAttack"))
            {
                Debug.Log("Player hit by boss attack.");
                processedCollisions.Add(other.gameObject);
        
                // Clear this collision after immunity period
                StartCoroutine(ClearProcessedCollision(other.gameObject, 1.5f));

                SFXManager.instance.PlaySFXClip(hitSound, transform, 1f);
                // Push the player away from the side the attack came from
                float pushDirection = Mathf.Sign(transform.position.x - other.transform.position.x);
                Vector2 knockbackDir = new Vector2(pushDirection, 0f);
                playerHealth.ApplyKnockback(knockbackDir);              

                playerHealth.TakeDamage(1);
                
                // Reset attack state when hit
                ForceResetAttackState();
            }
            else if (other.CompareTag("Spikes"))
            {
                Debug.Log("Player collided with spikes.");
                if (canTakeDamage)
                {
                    PlayerHealth playerHealthComponent = GetComponent<PlayerHealth>();
                    if (playerHealthComponent != null)
                    {
                        playerHealth.TakeDamage(3);
                    }
                }
            }
            else if (other.CompareTag("Win"))
            {
                Debug.Log("Player reached the win condition.");
                if (youWinText != null)
                    youWinText.enabled = true;
                if (continueButton != null)
                    continueButton.gameObject.SetActive(true);
                Time.timeScale = 0;
            }
        }

        private IEnumerator DamageDelay()
        {
            canTakeDamage = false;
            yield return new WaitForSeconds(damageDelay);
            canTakeDamage = true;
        }

        private IEnumerator ClearProcessedCollision(GameObject collisionObject, float delay)
        {
            yield return new WaitForSeconds(delay);
            processedCollisions.Remove(collisionObject);
        }
    }

}