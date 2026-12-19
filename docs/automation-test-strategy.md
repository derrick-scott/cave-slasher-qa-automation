# Automation Test Strategy: Cave Slasher

**[README](../README.md) · [Test Plan](test-plan.md) · [Test Cases](test-cases.md) · [Automation Strategy](automation-test-strategy.md) · [Bug Reports](bug-reports.md) · [Traceability](traceability-matrix.md) · [Execution Report](test-execution-report.md)**

---

## 1. Automation objectives

- Give fast feedback (minutes, not a manual playtest) when game code changes.
- Protect fixed defects from returning (regression testing).
- Verify logic and boundaries that are hard to observe by eye: health thresholds, timing windows, state flags, and configuration.
- Show a repeatable workflow: failing test first, then fix, then passing test.

---

## 2. Why these tests were selected

Tests were chosen after reading the C# source. The rule was to automate behavior that is deterministic, depends on a single component or a simple interaction, and has a clear expected value.

| Automated | Why |
|---|---|
| Health, damage, immunity, death thresholds | Numeric boundaries and timing windows |
| Attack state and knockback gating | A decision table with three inputs (dead, in knockback, mid-attack) and a known defect history |
| Enemy and boss health, detection, invincibility | Boundaries, state transitions, negative cases |
| Damage handoff between attacker and victim | Integration of two components passing a value |
| Tags, build scenes, input bindings | Cheap configuration checks that prevent runtime crashes and silently broken controls |

Not everything should be automated. These are manual only, with reasons: animation quality and feel, audio (brittle to count), menu button feedback (an Inspector setting), wall sliding (physics material setup in scenes that are not in the repository), jump and ground detection (needs real physics layers and an Animator controller), and scene loading.

---

## 3. Testing framework

Unity Test Framework 1.1.22 is Unity's wrapper around NUnit. NUnit provides attributes such as `[Test]`, `[TestCase]`, `[SetUp]`, and `[TearDown]` and the `Assert` methods. Unity adds `[UnityTest]`, which lets a test pause across frames using `yield return`, and the Test Runner window.

---

## 4. Edit Mode and Play Mode

| | Edit Mode | Play Mode |
|---|---|---|
| Runs | In the editor without playing the game | With the game loop running |
| Lifecycle | Unity generally does not run `Awake`, `Start`, or `Update` on ordinary components | `Awake`, `Start`, `Update`, physics, and coroutines all run |
| Speed | Very fast | Slower, because frames and time pass |
| Used here for | Configuration validation: tags, build scenes, input bindings | Gameplay logic and integration tests |

Most game logic lives inside MonoBehaviours that need the Play Mode lifecycle, so Play Mode is the majority of the suite. That ratio is a finding in itself, not a gap.

---

## 5. Test organization

```
Assets/
  2D Assets/Scripts/            game scripts, assembly CaveSlasher.Game
  Tests/
    EditMode/                   assembly with Editor platform only
      ProjectConfigurationTests.cs
    PlayMode/
      PlayerHealthTests.cs
      PlatformerCharacter2DTests.cs
      EnemyTests.cs
      CombatIntegrationTests.cs
      BossTests.cs
      PlayerDeathTests.cs
      UIManagerTests.cs
```

**Why an assembly definition:** test code cannot reference Unity's default assembly. The game scripts were placed in `CaveSlasher.Game` (references `Unity.InputSystem` and `UnityEngine.UI`) and each test assembly references it.

**Naming convention:** `Feature_Condition_ExpectedResult`, for example `TakeDamage_DuringImmunity_IsIgnored`. A failed test name states what broke.

---

## 6. How to run the tests

**In the editor:** open Window > General > Test Runner, choose the EditMode or PlayMode tab, and click Run All. Click a result to see failure details.

**From the command line (Windows):** close the Unity editor first, then run `tools/run-tests.ps1` from the repository root. It runs both platforms in batch mode, writes NUnit XML results to `TestResults/`, and prints totals. Add `-UnityPath` if Unity is not at the default Hub location.

**Continuous integration:** the workflow in `.github/workflows/unity-tests.yml` runs both suites with GameCI's `unity-test-runner` on an Ubuntu container whenever code is pushed to the main branch or a pull request is opened, and it can be started by hand from the Actions tab. The `Library` folder is cached to speed up later runs, and the test results are uploaded as a downloadable artifact. Unity is activated with the Unity account email, password, and license serial, stored as GitHub secrets (`UNITY_EMAIL`, `UNITY_PASSWORD`, `UNITY_SERIAL`) and never committed to the repository.

---

## 7. Assertions

- `Assert.AreEqual` for exact values, `Assert.Greater` and `Assert.Less` for direction and ordering, `Assert.IsTrue` and `Assert.IsFalse` for flags and states, `Assert.Contains` for membership.
- Assertions carry messages where a failure would otherwise be ambiguous (for example, a setup check that fails with its own message if `maxHealth` did not apply).
- Boundary-value checks cover one below, exactly at, and one above a threshold (for example, 2, 3, and 5 hits against a `maxHealth` of 3 or 5; detection range at 5, 10, and 11 units).

---

## 8. Test isolation

- `[SetUp]` builds a fresh player, enemy, or boss for every test; `[TearDown]` destroys them with `DestroyImmediate` so cleanup finishes before the next test.
- `Time.timeScale` is reset to 1 in teardown because some code under test freezes or slows time.
- Components with order-dependent startup are built on an inactive object and activated once all components exist and settings are applied. This avoids `Awake` and `Start` reading values too early.
- No test depends on another test's result or on execution order.
- A singleton `SFXManager` is created per test; without a sound prefab its play methods return immediately.

---

## 9. Test data

Tests create their data in code: stand-in objects with only the components the code needs (Rigidbody2D, Animator, colliders, tagged objects). A stand-in boss hitbox copies the real prefab's collider offset of -5 on x so that the facing logic is exercised realistically. No scenes, prefabs, or third-party assets are used.

---

## 10. Game code changes made for testability

Changes were kept small and separated from bug fixes. Examples: initializing `PlayerHealth` state in `Awake` instead of `Start`, using the cached controller instead of searching by tag, a guard in `SFXManager` for a missing sound prefab, read-only properties (`CurrentHealth`, `IsDying`, `IsDead`), and extracting boss hitbox spawning into its own method. See the commit history for each change.

---

## 11. Known limitations

- No Animator controller in tests, so animation events (such as the attack end event) never fire. A test that models an interrupted swing relies on this and was confirmed by a manual reproduction before the defect was logged.
- Tests use real time for immunity and invincibility windows (0.1 to 0.4 seconds), which could be flaky on a slow machine.
- Stand-in objects may not match the real prefabs; manual checks cover the gap.
- Audio, animation, and visual feedback are not verified automatically.
- CI depends on a Unity Personal license activated through GitHub secrets. Activation for older editors is fragile and may need maintenance.

---

## 12. Lessons learned from test failures

| Failure | Cause category | What happened |
|---|---|---|
| `Die_DisablesAllColliders` failed unexpectedly, which also made the `maxHealth` test invalid | Broken test setup | The tests set `maxHealth` after `Start` had already copied the default. Fixed by building the enemy inactive, applying settings, then activating, and adding a setup check. |
| First version of the boss hitbox tests | Wrong assumption | The tests measured the hitbox object's position, but the real prefab's shape is offset, so the position is not where it covers. Fixing the code to satisfy them would have broken the working side. Corrected to measure the collider's world-space center. |
| The attack-after-knockback test failed | Real defect (after manual reproduction) | See BUG-002 |

---

## 13. Test inventory and mapping

40 test methods, 55 test cases once `[TestCase]` rows are counted (16 in Edit Mode, 39 in Play Mode).

### Edit Mode (`ProjectConfigurationTests`)

| Test | Cases | Type and technique | Feature | Defect |
|---|---|---|---|---|
| `RequiredTag_ExistsInProject` | 6 | Configuration, equivalence partitioning | Required tags (Player, Enemy, PlayerAttack, BossAttack, Spikes, Win) | |
| `BuildSettings_EnabledScenes_ExistOnDisk` | 1 | Configuration | Build scenes | |
| `PlayerAction_HasDocumentedKeyboardBinding` | 6 | Configuration | Keyboard bindings for move, jump, attack, pause | |
| `PlayerAction_HasGenericGamepadBinding` | 3 | Configuration, negative | Gamepad bindings for jump, attack, pause | BUG-011 |

### Play Mode

| Suite | Test | Type and technique | Feature | Defect |
|---|---|---|---|---|
| PlayerHealth | `TakeDamage_WhenNotImmune_ReducesHealthByDamageAmount` | Unit, positive | Player damage | |
| PlayerHealth | `TakeDamage_EqualToCurrentHealth_ReducesHealthToZeroAndFreezesBody` | Unit, boundary value | Player death | |
| PlayerHealth | `TakeDamage_DuringImmunity_IsIgnored` | Unit, state, negative | Damage immunity | |
| PlayerHealth | `TakeDamage_AfterImmunityExpires_AppliesAgain` | Unit, state transition | Damage immunity | |
| PlatformerCharacter2D | `CanAttack_WhenDead_ReturnsFalse` | Unit, decision table | Attack gating | |
| PlatformerCharacter2D | `CanAttack_AfterAttack1_ReturnsFalseUntilAttackEnds` | Unit, state transition, regression | One attack at a time | BUG-003 |
| PlatformerCharacter2D | `CanAttack_DuringKnockback_ReturnsFalse` | Unit, decision table | Attack gating | |
| PlatformerCharacter2D | `CanAttack_AfterKnockbackEnds_ReturnsTrue` | Integration, regression | Control restoration | BUG-002 |
| Enemy | `TakeDamage_TwoHitsWhenMaxHealthIsThree_EnemySurvives` | Unit, boundary value | Enemy health | |
| Enemy | `TakeDamage_ThreeHitsWhenMaxHealthIsThree_KillsEnemy` | Unit, boundary value | Enemy health | |
| Enemy | `TakeDamage_ThreeHitsWhenMaxHealthIsFive_EnemySurvives` | Unit, equivalence partitioning, regression | Enemy health uses `maxHealth` | BUG-008 |
| Enemy | `TakeDamage_AfterDeath_DoesNotReduceHealthFurther` | Unit, negative | Dying enemy | |
| Enemy | `Die_DisablesAllColliders` | Unit, state | Dying enemy | |
| Enemy | `Update_PlayerInsideDetectionRange_EnemyMovesTowardPlayer` | Unit, boundary value | Detection | |
| Enemy | `Update_PlayerExactlyAtDetectionRange_EnemyMovesTowardPlayer` | Unit, boundary value | Detection | |
| Enemy | `Update_PlayerOutsideDetectionRange_EnemyStaysStill` | Unit, boundary value | Detection | |
| Combat integration | `Enemy_TouchingPlayer_DealsItsDamageAmount` | Integration | Enemy contact damage | |
| Combat integration | `Swing_WithDefaultAttackDamage_ReducesEnemyHealthByOne` | Integration, positive | Swing damage | |
| Combat integration | `Swing_WithAttackDamageTwo_ReducesEnemyHealthByTwo` | Integration, new capability | Attacker-owned damage | ENH-001 |
| Combat integration | `Swing_OverlappingTwoEnemies_HitsOnlyOne` | Integration, state | One hit per swing | |
| Combat integration | `Swing_IgnoresObjectsNotTaggedEnemy` | Integration, negative with control | Target filtering | |
| Combat integration | `BossAttack_HitboxOnRightOfPlayer_KnocksPlayerLeft` | Integration, equivalence partitioning | Boss knockback | BUG-010 |
| Combat integration | `BossAttack_HitboxOnLeftOfPlayer_KnocksPlayerRight` | Integration, equivalence partitioning | Boss knockback | BUG-010 |
| Boss | `TakeDamage_FirstHit_ReducesHealthByDamage` | Unit, positive | Boss health | |
| Boss | `TakeDamage_DuringInvincibility_IsIgnored` | Unit, state, negative | Invincibility window | |
| Boss | `TakeDamage_AfterInvincibilityEnds_AppliesAgain` | Unit, state transition | Invincibility window | |
| Boss | `TakeDamage_LethalHit_MarksBossDead` | Unit, boundary value | Boss death | |
| Boss | `TakeDamage_AfterDeath_IsIgnored` | Unit, negative | Boss death | |
| Boss | `SpawnAttackHitbox_PlayerOnRight_HitboxCoversRightSide` | Unit, equivalence partitioning, regression | Boss hitbox facing | BUG-009 |
| Boss | `SpawnAttackHitbox_PlayerOnLeft_HitboxCoversLeftSide` | Unit, equivalence partitioning | Boss hitbox facing | BUG-009 |
| UIManager | `UpdateHealthDisplay_ShowsOneFullHeartPerHealthPoint` (4 cases: health 3, 2, 1, 0) | Functional, boundary value | Health hearts | |
| UIManager | `TogglePause_FromRunning_FreezesTimeAndShowsMenu` | Functional, state | Pause | |
| UIManager | `TogglePause_Twice_RestoresTimeAndHidesMenu` | Functional, state transition | Pause | |
| UIManager | `TogglePause_WhenGameAlreadyFrozenByAnotherScreen_DoesNotUnfreezeIt` | Functional, state, regression | Pause with win screen | BUG-012 |
| PlayerDeath | `Die_BeforeFallbackDelay_DoesNotShowGameOverScreenYet` | Functional, boundary value (timing) | Game over screen timing | |
| PlayerDeath | `Die_WhenDeathAnimationEventNeverFires_ShowsGameOverScreenAfterFallbackDelay` | Functional, state, regression | Game over screen fallback | BUG-007 (mitigation) |

For each test, the preconditions are the fixture built in `SetUp`, the input is the call shown in the test name, and the assertion verifies the observable outcome (health value, flag, velocity sign, collider position, or time scale).

---

## 14. How these techniques apply outside games

| Technique here | Equivalent in ordinary software |
|---|---|
| Boundary-value tests on player health | Validating limits on account balances, quantities, or rate limits |
| Integration test of attacker damage reaching a victim | Verifying a value passed between two services or modules |
| Pause and win-screen state tests | Checking workflow states, such as an order that is already cancelled |
| Configuration tests on tags and bindings | Validating config files and environment settings before deployment |
| Failing test first, then fix | Regression suites in any CI pipeline |

---

## 15. Future automation opportunities

- Play Mode tests that use a real Animator controller to exercise animation events (needs assets or a purpose-built controller).
- Counting audio calls through a test spy to cover the double scream defect.
- Jump and ground detection tests with proper physics layers.
- Extending attacker-owned damage to the boss, boss attacks, and spikes, with matching tests.

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)
