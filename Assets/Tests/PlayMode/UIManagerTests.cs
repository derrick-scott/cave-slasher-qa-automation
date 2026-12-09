using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class UIManagerTests
{
    private GameObject sfxObject;
    private GameObject playerObject;
    private PlayerHealth health;
    private GameObject uiObject;
    private UIManager ui;
    private CanvasGroup pauseGroup;
    private Image[] hearts;
    private Texture2D texture;
    private Sprite fullHeart;
    private Sprite emptyHeart;
    private List<GameObject> extraObjects;

    [SetUp]
    public void SetUp()
    {
        Time.timeScale = 1f;
        extraObjects = new List<GameObject>();

        sfxObject = new GameObject("SFXManager");
        sfxObject.AddComponent<SFXManager>();

        playerObject = new GameObject("Player");
        playerObject.tag = "Player";
        playerObject.AddComponent<Rigidbody2D>();
        playerObject.AddComponent<Animator>();
        health = playerObject.AddComponent<PlayerHealth>();

        // Two distinct sprites so tests can tell a full heart from an empty one
        texture = new Texture2D(2, 2);
        fullHeart = Sprite.Create(texture, new Rect(0, 0, 2, 2), Vector2.zero);
        emptyHeart = Sprite.Create(texture, new Rect(0, 0, 2, 2), Vector2.zero);

        hearts = new Image[3];
        for (int i = 0; i < hearts.Length; i++)
        {
            var heartObject = new GameObject("Heart" + i);
            hearts[i] = heartObject.AddComponent<Image>();
            extraObjects.Add(heartObject);
        }

        uiObject = new GameObject("UIManager");
        pauseGroup = uiObject.AddComponent<CanvasGroup>();
        pauseGroup.interactable = false;
        pauseGroup.blocksRaycasts = false;
        ui = uiObject.AddComponent<UIManager>();
        ui.healthHearts = hearts;
        ui.fullHeart = fullHeart;
        ui.emptyHeart = emptyHeart;
        ui.playerHealth = health;
        ui.pauseCanvasGroup = pauseGroup;
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;

        Object.DestroyImmediate(uiObject);
        foreach (var go in extraObjects)
        {
            Object.DestroyImmediate(go);
        }
        Object.DestroyImmediate(playerObject);
        Object.DestroyImmediate(sfxObject);
        Object.DestroyImmediate(fullHeart);
        Object.DestroyImmediate(emptyHeart);
        Object.DestroyImmediate(texture);
    }

    [TestCase(3, 3)]
    [TestCase(2, 2)]
    [TestCase(1, 1)]
    [TestCase(0, 0)]
    public void UpdateHealthDisplay_ShowsOneFullHeartPerHealthPoint(int currentHealth, int expectedFullHearts)
    {
        int damage = 3 - currentHealth;
        if (damage > 0)
        {
            health.TakeDamage(damage);
        }

        ui.UpdateHealthDisplay();

        for (int i = 0; i < hearts.Length; i++)
        {
            Sprite expected = i < expectedFullHearts ? fullHeart : emptyHeart;
            Assert.AreSame(expected, hearts[i].sprite, "Heart " + i + " shows the wrong sprite");
        }
    }

    [Test]
    public void TogglePause_FromRunning_FreezesTimeAndShowsMenu()
    {
        ui.TogglePause();

        Assert.AreEqual(0f, Time.timeScale);
        Assert.IsTrue(pauseGroup.interactable);
        Assert.IsTrue(pauseGroup.blocksRaycasts);
    }

    [Test]
    public void TogglePause_Twice_RestoresTimeAndHidesMenu()
    {
        ui.TogglePause();
        ui.TogglePause();

        Assert.AreEqual(1f, Time.timeScale);
        Assert.IsFalse(pauseGroup.interactable);
        Assert.IsFalse(pauseGroup.blocksRaycasts);
    }

    [Test]
    public void TogglePause_WhenGameAlreadyFrozenByAnotherScreen_DoesNotUnfreezeIt()
    {
        // The win screen freezes the game with Time.timeScale = 0
        Time.timeScale = 0f;

        ui.TogglePause();
        ui.TogglePause();

        Assert.AreEqual(0f, Time.timeScale, "Pausing and unpausing on a frozen screen resumed the game");
    }
}