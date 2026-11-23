using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

  public class PlayerHealthTests
  {
    private GameObject sfxObject;
    private GameObject playerObject;
    private PlayerHealth health;

     [SetUp]
     public void SetUp()
     {
         sfxObject = new GameObject("SFXManager");
         sfxObject.AddComponent<SFXManager>();
         playerObject = new GameObject("Player");
         playerObject.tag = "Player";
         playerObject.AddComponent<Rigidbody2D>();
         playerObject.AddComponent<Animator>();
         health = playerObject.AddComponent<PlayerHealth>();
     }

     [TearDown]
     public void TearDown()
     {
         Object.DestroyImmediate(playerObject);
         Object.DestroyImmediate(sfxObject);
     }

     [UnityTest]
     public IEnumerator TakeDamage_WhenNotImmune_ReducesHealthByDamageAmount()
     {
         yield return null;
         health.TakeDamage(1);
         Assert.AreEqual(2, health.GetCurrentHealth());
     }

     [UnityTest]
     public IEnumerator TakeDamage_EqualToCurrentHealth_ReducesHealthToZeroAndFreezesBody()
     {
         yield return null;
         health.TakeDamage(3);
         Assert.AreEqual(0, health.GetCurrentHealth());
         Assert.IsTrue(playerObject.GetComponent<Rigidbody2D>().isKinematic);
     }

     [UnityTest]
     public IEnumerator TakeDamage_DuringImmunity_IsIgnored()
     {
         yield return null;
         health.TakeDamage(1);
         health.TakeDamage(1);
         Assert.AreEqual(2, health.GetCurrentHealth());
     }

     [UnityTest]
     public IEnumerator TakeDamage_AfterImmunityExpires_AppliesAgain()
     {
         yield return null;
         health.damageImmunityDuration = 0.3f;
         health.TakeDamage(1);
         yield return new WaitForSeconds(0.4f);
         health.TakeDamage(1);
         Assert.AreEqual(1, health.GetCurrentHealth());
     }
 }