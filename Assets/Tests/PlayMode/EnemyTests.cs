using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyTests
{
    private GameObject playerObject;
    private GameObject enemyObject;
    private Enemy enemy;
    private Rigidbody2D enemyBody;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("Player");
        playerObject.tag = "Player";

        // Build the enemy while inactive so Start() cannot run until the test is ready
        enemyObject = new GameObject("Enemy");
        enemyObject.SetActive(false);
        enemyObject.AddComponent<SpriteRenderer>();
        enemyObject.AddComponent<Animator>();
        enemyBody = enemyObject.AddComponent<Rigidbody2D>();
        enemyBody.gravityScale = 0f;
        enemy = enemyObject.AddComponent<Enemy>();
        enemy.detectionRange = 10f;
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(enemyObject);
        Object.DestroyImmediate(playerObject);
    }

    // Applies maxHealth, then activates the enemy so Start() runs with that value
    private IEnumerator StartEnemy(int maxHealth)
    {
        enemy.maxHealth = maxHealth;
        enemyObject.SetActive(true);
        yield return null;
    }

    [UnityTest]
    public IEnumerator TakeDamage_TwoHitsWhenMaxHealthIsThree_EnemySurvives()
    {
        yield return StartEnemy(3);
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        Assert.IsFalse(enemy.IsDying);
        Assert.AreEqual(1, enemy.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_ThreeHitsWhenMaxHealthIsThree_KillsEnemy()
    {
        yield return StartEnemy(3);
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        Assert.IsTrue(enemy.IsDying);
        Assert.AreEqual(0, enemy.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_ThreeHitsWhenMaxHealthIsFive_EnemySurvives()
    {
        yield return StartEnemy(5);
        Assert.AreEqual(5, enemy.CurrentHealth, "Setup check: Start did not apply maxHealth");
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        Assert.IsFalse(enemy.IsDying);
        Assert.AreEqual(2, enemy.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator TakeDamage_AfterDeath_DoesNotReduceHealthFurther()
    {
        yield return StartEnemy(3);
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        enemy.TakeDamage(1);
        int healthAtDeath = enemy.CurrentHealth;
        enemy.TakeDamage(1);
        Assert.AreEqual(healthAtDeath, enemy.CurrentHealth);
    }

    [UnityTest]
    public IEnumerator Die_DisablesAllColliders()
    {
        var collider = enemyObject.AddComponent<BoxCollider2D>();
        yield return StartEnemy(1);
        enemy.TakeDamage(1);
        Assert.IsTrue(enemy.IsDying, "Die did not run");
        Assert.IsFalse(collider.enabled, "Die ran but the collider is still enabled");
    }

    [UnityTest]
    public IEnumerator Update_PlayerInsideDetectionRange_EnemyMovesTowardPlayer()
    {
        playerObject.transform.position = new Vector3(5f, 0f, 0f);
        yield return StartEnemy(3);
        yield return null;
        Assert.Greater(enemyBody.velocity.x, 0f);
    }

    [UnityTest]
    public IEnumerator Update_PlayerExactlyAtDetectionRange_EnemyMovesTowardPlayer()
    {
        playerObject.transform.position = new Vector3(10f, 0f, 0f);
        yield return StartEnemy(3);
        yield return null;
        Assert.Greater(enemyBody.velocity.x, 0f);
    }

    [UnityTest]
    public IEnumerator Update_PlayerOutsideDetectionRange_EnemyStaysStill()
    {
        playerObject.transform.position = new Vector3(11f, 0f, 0f);
        yield return StartEnemy(3);
        yield return null;
        Assert.AreEqual(0f, enemyBody.velocity.x);
    }
}