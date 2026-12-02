using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityStandardAssets._2D;

public class CombatIntegrationTests
{
    private GameObject sfxObject;
    private GameObject playerObject;
    private PlayerHealth health;
    private PlatformerCharacter2D character;
    private List<GameObject> createdObjects;

    [SetUp]
    public void SetUp()
    {
        createdObjects = new List<GameObject>();

        sfxObject = new GameObject("SFXManager");
        sfxObject.AddComponent<SFXManager>();

        // Built inactive so every Awake runs after all components exist
        playerObject = new GameObject("Player");
        playerObject.SetActive(false);
        playerObject.tag = "Player";
        var body = playerObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        playerObject.AddComponent<BoxCollider2D>();
        playerObject.AddComponent<Animator>();
        var groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(playerObject.transform);
        health = playerObject.AddComponent<PlayerHealth>();
        character = playerObject.AddComponent<PlatformerCharacter2D>();
        playerObject.SetActive(true);
    }

    [TearDown]
    public void TearDown()
    {
        // A successful hit briefly slows time, so always restore it
        Time.timeScale = 1f;

        foreach (var go in createdObjects)
        {
            Object.DestroyImmediate(go);
        }
        Object.DestroyImmediate(playerObject);
        Object.DestroyImmediate(sfxObject);
    }

    private Enemy CreateEnemy(Vector3 position, int maxHealth, string tag)
    {
        var go = new GameObject("Enemy");
        go.SetActive(false);
        go.tag = tag;
        go.transform.position = position;
        go.AddComponent<SpriteRenderer>();
        go.AddComponent<Animator>();
        var body = go.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.2f, 0.2f);
        var enemy = go.AddComponent<Enemy>();
        enemy.maxHealth = maxHealth;
        go.SetActive(true);
        createdObjects.Add(go);
        return enemy;
    }

    private void CreateSwing(Vector3 position)
    {
        var go = new GameObject("PlayerSwing");
        go.tag = "PlayerAttack";
        go.transform.position = position;
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(3f, 3f);
        var swing = go.AddComponent<AttackCollider>();
        swing.SetOwner(character);
        createdObjects.Add(go);
    }

    private void CreateBossHitbox(Vector3 position)
    {
        var go = new GameObject("BossHitbox");
        go.tag = "BossAttack";
        go.transform.position = position;
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(3f, 3f);
        createdObjects.Add(go);
    }

    // Lets physics events fire and the hit-stop slowdown finish
    private IEnumerator WaitForPhysics()
    {
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        yield return new WaitForSecondsRealtime(0.15f);
    }

    [UnityTest]
    public IEnumerator Enemy_TouchingPlayer_DealsItsDamageAmount()
    {
        yield return null;
        var enemy = CreateEnemy(new Vector3(0.3f, 0f, 0f), 3, "Enemy");
        enemy.damageAmount = 2;
        yield return WaitForPhysics();
        Assert.AreEqual(1, health.GetCurrentHealth());
    }

    [UnityTest]
    public IEnumerator Swing_WithDefaultAttackDamage_ReducesEnemyHealthByOne()
    {
        yield return null;
        var enemy = CreateEnemy(new Vector3(10f, 0f, 0f), 5, "Enemy");
        yield return null;
        CreateSwing(new Vector3(10f, 0f, 0f));
        yield return WaitForPhysics();
        Assert.AreEqual(4, enemy.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Swing_WithAttackDamageTwo_ReducesEnemyHealthByTwo()
    {
        yield return null;
        character.attackDamage = 2;
        var enemy = CreateEnemy(new Vector3(10f, 0f, 0f), 5, "Enemy");
        yield return null;
        CreateSwing(new Vector3(10f, 0f, 0f));
        yield return WaitForPhysics();
        Assert.AreEqual(3, enemy.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Swing_OverlappingTwoEnemies_HitsOnlyOne()
    {
        yield return null;
        var left = CreateEnemy(new Vector3(9.5f, 0f, 0f), 5, "Enemy");
        var right = CreateEnemy(new Vector3(10.5f, 0f, 0f), 5, "Enemy");
        yield return null;
        CreateSwing(new Vector3(10f, 0f, 0f));
        yield return WaitForPhysics();
        Assert.AreEqual(9, left.CurrentHealth + right.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Swing_IgnoresObjectsNotTaggedEnemy()
    {
        yield return null;
        var tagged = CreateEnemy(new Vector3(9.6f, 0f, 0f), 5, "Enemy");
        var untagged = CreateEnemy(new Vector3(10.4f, 0f, 0f), 5, "Untagged");
        yield return null;
        CreateSwing(new Vector3(10f, 0f, 0f));
        yield return WaitForPhysics();
        Assert.AreEqual(4, tagged.CurrentHealth, "Control failed: the tagged enemy was not hit, so overlap did not happen");
        Assert.AreEqual(5, untagged.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator BossAttack_HitboxOnRightOfPlayer_KnocksPlayerLeft()
    {
        yield return null;
        CreateBossHitbox(new Vector3(1f, 0f, 0f));
        yield return WaitForPhysics();
        Assert.Less(playerObject.GetComponent<Rigidbody2D>().velocity.x, 0f);
    }

    [UnityTest]
    public IEnumerator BossAttack_HitboxOnLeftOfPlayer_KnocksPlayerRight()
    {
        yield return null;
        CreateBossHitbox(new Vector3(-1f, 0f, 0f));
        yield return WaitForPhysics();
        Assert.Greater(playerObject.GetComponent<Rigidbody2D>().velocity.x, 0f);
    }
}