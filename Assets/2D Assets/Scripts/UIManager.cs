using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [Header("Health UI")]
    public Image[] healthHearts = new Image[3];
    public Sprite fullHeart;
    public Sprite emptyHeart;
    
    [Header("Timer UI")]
    public Text timerText;
    private float gameTime = 0f;
    private bool isGameRunning = true;
    
    [Header("Pause Menu")]
    public GameObject pauseMenuCanvas;
    public CanvasGroup pauseCanvasGroup;
    
    [Header("References")]
    public PlayerHealth playerHealth;
    
    private PlayerInputActions playerInputActions;
    
    private bool isPaused = false;
    private float pauseCooldown = 0.25f;
    private float lastPauseTime = -1f;


    void Start()
    {
        // Initialize UI
        UpdateHealthDisplay();
        
        // Make sure pause menu starts hidden
        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.alpha = 0f;
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }
        
        // Initialize and enable input actions
        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
        playerInputActions.Player.Pause.performed += OnPauseInput;

        // Subscribe to player health changes if available
        if (playerHealth != null)
        {
            // Update health display every frame to catch changes
            InvokeRepeating("UpdateHealthDisplay", 0f, 0.1f);
        }
    }

    void OnEnable()
    {
        if (playerInputActions != null)
        {
            playerInputActions.Enable();
            playerInputActions.Player.Pause.performed += OnPauseInput;
        }
    }
    
    void OnDisable()
    {
        if (playerInputActions != null)
        {
            playerInputActions.Player.Pause.performed -= OnPauseInput;
            playerInputActions.Disable();
        }
    }
    
    void Update()
    {
        // Update timer
        if (isGameRunning && !isPaused)
        {
            gameTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }
    
    void OnPauseInput(InputAction.CallbackContext context)
    {
        if (playerHealth != null && playerHealth.GetCurrentHealth() <= 0)
            return;

        if (context.performed && Time.unscaledTime - lastPauseTime > pauseCooldown)
        {
            lastPauseTime = Time.unscaledTime;
            TogglePause();
        }
    }
    
    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {


            int minutes = Mathf.FloorToInt(gameTime / 60f);
            int seconds = Mathf.FloorToInt(gameTime % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    
    public void UpdateHealthDisplay()
    {
        if (playerHealth == null || healthHearts == null) return;
        
        int currentHealth = playerHealth.GetCurrentHealth();
        
        Debug.Log("Updating health display. Current health: " + currentHealth);
        
        for (int i = 0; i < healthHearts.Length; i++)
        {
            if (healthHearts[i] != null)
            {
                // Show full heart if player has this much health, empty heart otherwise
                if (i < currentHealth)
                {
                    healthHearts[i].sprite = fullHeart;
                    Debug.Log("Setting heart " + i + " to full");
                }
                else
                {
                    healthHearts[i].sprite = emptyHeart;
                    Debug.Log("Setting heart " + i + " to empty");
                }
            }
        }
    }
    
    // Helper method removed since we're using the public getter now
    
   public void TogglePause()
    {
        // Do not open the pause menu while another screen (win or game over) has already frozen the game
        if (!isPaused && Time.timeScale == 0f)
        {
            return;
        }
        
        isPaused = !isPaused;
        
        if (isPaused)
        {
            ShowPauseMenu();
        }
        else
        {
            HidePauseMenu();
        }
    }
    
    void ShowPauseMenu()
    {
        Time.timeScale = 0f;
        
        if (pauseCanvasGroup != null)
        {
            StartCoroutine(FadeCanvasGroup(pauseCanvasGroup, 0f, 1f, 0.2f));
            pauseCanvasGroup.interactable = true;
            pauseCanvasGroup.blocksRaycasts = true;
        }
    }
    
    void HidePauseMenu()
    {
        Time.timeScale = 1f;
        
        if (pauseCanvasGroup != null)
        {
            StartCoroutine(FadeCanvasGroup(pauseCanvasGroup, 1f, 0f, 0.2f));
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }
    }
    
    IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration)
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime; // Use unscaled time since game is paused
            float normalizedTime = elapsedTime / duration;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, normalizedTime);
            yield return null;
        }
        
        canvasGroup.alpha = endAlpha;
    }
    
    // Call this when game stops (player dies, level complete, etc.)
    public void StopTimer()
    {
        isGameRunning = false;
    }
    
    // Call this to resume timer
    public void StartTimer()
    {
        isGameRunning = true;
    }
    
    void OnDestroy()
    {
        if (playerInputActions != null)
        {
            playerInputActions.Dispose();
        }
    }
}