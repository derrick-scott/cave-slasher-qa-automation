using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;

public class PipelineSmokeTests : MonoBehaviour
{
   [Test]
   public void Enemy_DefaultMaxHealth_IsThree()
    {
        var go = new GameObject();
        var enemy = go.AddComponent<Enemy>();
        Assert.AreEqual(3, enemy.maxHealth);
        Object.DestroyImmediate(go);
    }
}
