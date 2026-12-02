using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BossTests
{
    private GameObject sfxObject;
    private GameObject playerObject;
    private GameObject hitboxTemplate;
    private GameObject bossObject;
    private Boss boss;

    [SetUp]
    public void SetUp()
    {
        sfxObject = new GameObject("SFXManager");
        sfxObject.AddComponent<SFXManager>();

        // The boss only walks toward a player that has PlayerHealth and is alive
        playerObject = new GameObject("Player");
        playerObject.SetActive(false);
        playerObject.tag = "Player";
        playerObject.AddComponent<PlayerHealth>();
        playerObject.transform.position = new Vector3(50f, 0f, 0f);
        playerObject.SetActive(true);

        // Stand-in for the BossAttackCollider prefab: a plain trigger box, kept far away
        hitboxTemplate = new GameObject("HitboxTemplate");
        hitboxTemplate.transform.position = new Vector3(1000f, 1000f, 0f);
        // Mirrors the real prefab: the shape is offset 5 units to the left at no rotation
        var templateBox = hitboxTemplate.AddComponent<BoxCollider2D>();
        templateBox.isTrigger = true;
        templateBox.offset = new Vector2(-5f, 0f);
        // Boss is built inactive so settings apply before Start runs
        bossObject = new GameObject("Boss");
        bossObject.SetActive(false);
        bossObject.AddComponent<Animator>();
        var body = bossObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        bossObject.AddComponent<BoxCollider2D>();
        boss = bossObject.AddComponent<Boss>();
        boss.attackColliderPrefab = hitboxTemplate;
        boss.detectionRange = 10f;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(bossObject);
        Object.DestroyImmediate(hitboxTemplate);
        Object.DestroyImmediate(playerObject);
        Object.DestroyImmediate(sfxObject);
    }

    private IEnumerator StartBoss(int maxHealth)
    {
        boss.maxHealth = maxHealth;
        bossObject.SetActive(true);
        yield return null;
    }

    [UnityTest]
    public IEnumerator TakeDamage_FirstHit_ReducesHealthByDamage()
    {
        yield return StartBoss(3);
        boss.TakeDamage(1);
        Assert.AreEqual(2, boss.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_DuringInvincibility_IsIgnored()
    {
        yield return StartBoss(3);
        boss.TakeDamage(1);
        boss.TakeDamage(1);
        Assert.AreEqual(2, boss.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_AfterInvincibilityEnds_AppliesAgain()
    {
        boss.invincibilityDuration = 0.1f;
        yield return StartBoss(3);
        boss.TakeDamage(1);
        yield return new WaitForSeconds(0.25f);
        boss.TakeDamage(1);
        Assert.AreEqual(1, boss.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_LethalHit_MarksBossDead()
    {
        yield return StartBoss(1);
        boss.TakeDamage(1);
        Assert.IsTrue(boss.IsDead);
        Assert.AreEqual(0, boss.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_AfterDeath_IsIgnored()
    {
        boss.invincibilityDuration = 0.05f;
        yield return StartBoss(1);
        boss.TakeDamage(1);
        yield return new WaitForSeconds(0.15f);
        int healthAtDeath = boss.CurrentHealth;
        boss.TakeDamage(1);
        Assert.AreEqual(healthAtDeath, boss.CurrentHealth);
    }

      // Where the hitbox actually covers: the collider's center in world space
    private float HitboxCenterX(GameObject hitbox)
    {
        var box = hitbox.GetComponent<BoxCollider2D>();
        return hitbox.transform.TransformPoint(box.offset).x;
    }

    [UnityTest]
    public IEnumerator SpawnAttackHitbox_PlayerOnRight_HitboxCoversRightSide()
    {
        playerObject.transform.position = new Vector3(6f, 0f, 0f);
        yield return StartBoss(3);
        for (int i = 0; i < 3; i++) yield return null;

        GameObject hitbox = boss.SpawnAttackHitbox();

        Assert.Greater(HitboxCenterX(hitbox), boss.transform.position.x);
    }

    [UnityTest]
    public IEnumerator SpawnAttackHitbox_PlayerOnLeft_HitboxCoversLeftSide()
    {
        playerObject.transform.position = new Vector3(-6f, 0f, 0f);
        yield return StartBoss(3);
        for (int i = 0; i < 3; i++) yield return null;

        GameObject hitbox = boss.SpawnAttackHitbox();

        Assert.Less(HitboxCenterX(hitbox), boss.transform.position.x);
    }
}