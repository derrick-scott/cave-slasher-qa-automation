using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;
using UnityStandardAssets._2D;
using NUnit.Framework;

  public class PlatformerCharacter2DTests
  {
     private GameObject sfxObject;
     private GameObject playerObject;
     private PlayerHealth health;
     private PlatformerCharacter2D character;

     [SetUp]
     public void SetUp()
     {
         sfxObject = new GameObject("SFXManager");
         sfxObject.AddComponent<SFXManager>();

         playerObject = new GameObject("Player");
         playerObject.SetActive(false);
         playerObject.tag = "Player";
         playerObject.AddComponent<Rigidbody2D>();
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
         Object.DestroyImmediate(playerObject);
         Object.DestroyImmediate(sfxObject);
     }

     [UnityTest]
     public IEnumerator CanAttack_WhenDead_ReturnsFalse()
     {
         yield return null;
         character.m_Dead = true;
         Assert.IsFalse(character.CanAttack());
     }

     [UnityTest]
     public IEnumerator CanAttack_AfterAttack1_ReturnsFalseUntilAttackEnds()
     {
         yield return null;
         Assert.IsTrue(character.CanAttack());
         character.Attack1();
         Assert.IsFalse(character.CanAttack());
         character.OnAttackEnd();
         Assert.IsTrue(character.CanAttack());
     }

     [UnityTest]
     public IEnumerator CanAttack_DuringKnockback_ReturnsFalse()
     {
         yield return null;
         health.ApplyKnockback(Vector2.right);
         Assert.IsFalse(character.CanAttack());
     }

     [UnityTest]
     public IEnumerator CanAttack_AfterKnockbackEnds_ReturnsTrue()
     {
         yield return null;
         character.Attack1();
         health.ApplyKnockback(Vector2.right);

         float elapsed = 0f;
         while (health.IsInKnockback() && elapsed < 3f)
         {
             elapsed += Time.deltaTime;
             yield return null;
         }

         Assert.IsFalse(health.IsInKnockback(), "Knockback never ended");
         Assert.IsTrue(character.CanAttack());
     }
 }
