using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnityStandardAssets._2D
{
    [RequireComponent(typeof(PlatformerCharacter2D))]
    public class Platformer2DUserControl : MonoBehaviour
    {
        private PlatformerCharacter2D m_Character;
        private PlayerInputActions playerInputActions;
        
        private Vector2 moveInput;
        private bool jumpInput;
        
        // Attack buffering
        private float inputBufferTime = 0.15f;
        private float lastAttack1Input = -1f;

        private void Awake()
        {
            m_Character = GetComponent<PlatformerCharacter2D>();
            playerInputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            playerInputActions.Enable();
            
            // Movement
            playerInputActions.Player.Move.performed += OnMove;
            playerInputActions.Player.Move.canceled += OnMove;
            
            // Jump
            playerInputActions.Player.Jump.performed += OnJump;
            
            // Attacks
            playerInputActions.Player.Attack1.performed += OnAttack1;
        }

        private void OnDisable()
        {
            playerInputActions.Player.Move.performed -= OnMove;
            playerInputActions.Player.Move.canceled -= OnMove;
            
            playerInputActions.Player.Jump.performed -= OnJump;
            
            playerInputActions.Player.Attack1.performed -= OnAttack1;
            
            playerInputActions.Disable();
        }

        private void OnDestroy()
        {
            playerInputActions?.Dispose();
        }

        // Input callbacks
        private void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            jumpInput = context.ReadValueAsButton();
        }

        private void OnAttack1(InputAction.CallbackContext context)
        {
            lastAttack1Input = Time.time;
        }

        private void Update()
        {
            // Handle attack input buffering
            if (m_Character.CanAttack())
            {
                if (ShouldBufferAttack(lastAttack1Input))
                {
                    m_Character.Attack1();
                    lastAttack1Input = -1f;
                }
            }
            
            // Clear old buffered inputs
            if (lastAttack1Input > 0 && (Time.time - lastAttack1Input) > inputBufferTime)
                lastAttack1Input = -1f;
        }

        private bool ShouldBufferAttack(float inputTime)
        {
            return inputTime > 0 && (Time.time - inputTime) < inputBufferTime;
        }

        private void FixedUpdate()
        {
            // Check if player is knocked back - if so, don't process movement input
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            if (playerHealth != null && playerHealth.IsKnockedBack())
             {
                // Still allow jump to be reset but don't process movement
                jumpInput = false;
                return;
                }

            // Send input to character
            m_Character.Move(moveInput.x, false, jumpInput);
            jumpInput = false; // Reset jump
        }

        // UI button methods (for mobile/UI)
        public void Attack1Input()
        {
            m_Character.Attack1();
        }
    
        public void ClearInputs()
{
    moveInput = Vector2.zero;
    jumpInput = false;
    lastAttack1Input = -1f;
}

public void ForceStopMovement()
{
    moveInput = Vector2.zero;
}

    }

    
}