using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class PlayerDeathTests
{
    private GameObject sfxObject;
    private GameObject playerObject;
    private GameObject gameOverObject;
    private Text gameOverText;
    private PlayerHealth health;

    [SetUp]
    public void SetUp()
    {
        Time.timeScale = 1f;

        sfxObject = new GameObject("SFXManager");
        sfxObject.AddComponent<SFXManager>();

        gameOverObject = new GameObject("GameOverText");
        gameOverText = gameOverObject.AddComponent<Text>();
        gameOverText.enabled = false;

        playerObject = new GameObject("Player");
        playerObject.SetActive(false);
        playerObject.tag = "Player";
        playerObject.AddComponent<Rigidbody2D>();
        playerObject.AddComponent<Animator>();
        health = playerObject.AddComponent<PlayerHealth>();
        health.gameOverText = gameOverText;
        playerObject.SetActive(true);
    }

    [TearDown]
    public void TearDown()
    {
        // The death screen freezes time, so always restore it
        Time.timeScale = 1f;

        Object.DestroyImmediate(playerObject);
        Object.DestroyImmediate(gameOverObject);
        Object.DestroyImmediate(sfxObject);
    }

    [UnityTest]
    public IEnumerator Die_BeforeFallbackDelay_DoesNotShowGameOverScreenYet()
    {
        yield return null;
        health.TakeDamage(3);
        yield return new WaitForSecondsRealtime(0.5f);
        Assert.IsFalse(gameOverText.enabled);
    }

    [UnityTest]
    public IEnumerator Die_WhenDeathAnimationEventNeverFires_ShowsGameOverScreenAfterFallbackDelay()
    {
        yield return null;
        health.TakeDamage(3);
        yield return new WaitForSecondsRealtime(3.5f);
        Assert.IsTrue(gameOverText.enabled, "Game over screen never appeared");
        Assert.AreEqual(0f, Time.timeScale);
    }
}