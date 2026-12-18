using UnityEngine;
using UnityEngine.InputSystem;

// TEMPORARY screenshot helper. Do not commit.
// Freezes the game when a player swing lands on an enemy or the boss. Press F9 to resume.
public class ScreenshotFreeze : MonoBehaviour
{
    private bool hitHappened;
    private bool frozen;

    private void OnEnable()
    {
        Application.logMessageReceived += OnLog;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= OnLog;
    }

    private void OnLog(string condition, string stackTrace, LogType type)
    {
        if (condition.StartsWith("Attack hit enemy") || condition.StartsWith("Boss hit by player's attack"))
        {
            hitHappened = true;
        }
    }

    private void Update()
    {
        if (hitHappened)
        {
            hitHappened = false;
            frozen = true;
        }

        if (frozen && Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
        {
            frozen = false;
            Time.timeScale = 1f;
        }
    }

    private void LateUpdate()
    {
        // The game's own hit-stop restores time after a moment, so keep forcing it to zero
        if (frozen)
        {
            Time.timeScale = 0f;
        }
    }
}