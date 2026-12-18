# Requirements Traceability Matrix: Cave Slasher

**[README](../README.md) · [Test Plan](test-plan.md) · [Test Cases](test-cases.md) · [Automation Strategy](automation-test-strategy.md) · [Bug Reports](bug-reports.md) · [Traceability](traceability-matrix.md) · [Execution Report](test-execution-report.md)**

This matrix links each feature or requirement to its manual test cases, automated tests, defects, and execution status. It shows that testing is tied to defined functionality, and it makes gaps visible: a row with no automated test is a deliberate manual-only area, not an oversight.

The requirements below were derived from the game's design as understood from the original playtest steps and the source code. They are not from a formal specification.

**Status key.** Automated: "Passing" means the test passed at the last full run (2026-12-10, commit `7efa47a`). Manual: the original v0.2 result is historical; "Retest" means the case has not been run against the current build.

| Req ID | Requirement | Manual cases | Automated tests | Defects | Status |
|---|---|---|---|---|---|
| REQ-PLR-01 | Player moves, jumps, and lands with correct animation | TC-PLAYER-001 to 007, 009 | None (physics and animator dependent) | | Manual: v0.2 pass; retest |
| REQ-PLR-02 | Player does not stick to walls | TC-PLAYER-008 | None | BUG-001 | Manual: v0.2 fail; retested pass (fixed before this project) |
| REQ-PLR-03 | Player has 3 health; damage reduces it; lethal damage kills and freezes the player | TC-UI-010, TC-ENEMY-004 | `TakeDamage_WhenNotImmune_ReducesHealthByDamageAmount`, `TakeDamage_EqualToCurrentHealth_ReducesHealthToZeroAndFreezesBody` | BUG-007 (animation glitch, manual only) | Automated: passing; manual: v0.2 pass |
| REQ-PLR-04 | Player is immune to damage for a short time after a hit | TC-ENEMY-004 | `TakeDamage_DuringImmunity_IsIgnored`, `TakeDamage_AfterImmunityExpires_AppliesAgain` | | Automated: passing |
| REQ-PLR-05 | Player is knocked back when hit and regains control afterward, able to attack and move at normal speed | TC-COMBAT-005 to 007, TC-COMBAT-010 | `CanAttack_DuringKnockback_ReturnsFalse`, `CanAttack_AfterKnockbackEnds_ReturnsTrue` | BUG-002 | Automated: passing; manual: after-fix pass (10 of 10) |
| REQ-PLR-06 | Gamepad and keyboard controls work as documented | TC-PLAYER-001 to 004, TC-PLAYER-010 | `PlayerAction_HasDocumentedKeyboardBinding`, `PlayerAction_HasGenericGamepadBinding` | BUG-011 | Automated: passing; manual: gamepad pass |
| REQ-CMB-01 | Only one attack plays at a time; no attack while dead or in knockback | TC-COMBAT-006, 008 | `CanAttack_WhenDead_ReturnsFalse`, `CanAttack_AfterAttack1_ReturnsFalseUntilAttackEnds`, `CanAttack_DuringKnockback_ReturnsFalse` | BUG-003 | Automated: passing; manual: retested pass |
| REQ-CMB-02 | A player swing damages an enemy by the attacker's damage value, hitting one enemy per swing and only tagged enemies | TC-COMBAT-009, TC-ENEMY-005 | `Swing_WithDefaultAttackDamage_ReducesEnemyHealthByOne`, `Swing_WithAttackDamageTwo_ReducesEnemyHealthByTwo`, `Swing_OverlappingTwoEnemies_HitsOnlyOne`, `Swing_IgnoresObjectsNotTaggedEnemy` | ENH-001 | Automated: passing |
| REQ-ENM-01 | Enemies die after exactly 3 hits at `maxHealth` 3, and health follows `maxHealth` | TC-ENEMY-007 to 010 | `TakeDamage_TwoHitsWhenMaxHealthIsThree_EnemySurvives`, `TakeDamage_ThreeHitsWhenMaxHealthIsThree_KillsEnemy`, `TakeDamage_ThreeHitsWhenMaxHealthIsFive_EnemySurvives` | BUG-008 | Automated: passing; manual: after-fix pass |
| REQ-ENM-02 | A dying enemy ignores further damage and disables its colliders | TC-ENEMY-009 | `TakeDamage_AfterDeath_DoesNotReduceHealthFurther`, `Die_DisablesAllColliders` | | Automated: passing |
| REQ-ENM-03 | Enemies stay idle outside detection range and move toward the player inside it, including exactly at the range | TC-ENEMY-001 to 003 | `Update_PlayerInsideDetectionRange_EnemyMovesTowardPlayer`, `Update_PlayerExactlyAtDetectionRange_EnemyMovesTowardPlayer`, `Update_PlayerOutsideDetectionRange_EnemyStaysStill` | | Automated: passing |
| REQ-ENM-04 | Touching an enemy damages the player by the enemy's damage value | TC-ENEMY-004 | `Enemy_TouchingPlayer_DealsItsDamageAmount` | | Automated: passing |
| REQ-BOSS-01 | Boss has 3 health, an invincibility window after each hit, and dies at zero | TC-BOSS-007 to 010, TC-BOSS-012 | `TakeDamage_FirstHit_ReducesHealthByDamage`, `TakeDamage_DuringInvincibility_IsIgnored`, `TakeDamage_AfterInvincibilityEnds_AppliesAgain`, `TakeDamage_LethalHit_MarksBossDead`, `TakeDamage_AfterDeath_IsIgnored` | BUG-005 (animation, manual only) | Automated: passing; manual: v0.2 pass, death animation retested pass |
| REQ-BOSS-02 | The boss attack hits from the side it faces and knocks the player away from it | TC-BOSS-004, 006, TC-BOSS-011 | `SpawnAttackHitbox_PlayerOnRight_HitboxCoversRightSide`, `SpawnAttackHitbox_PlayerOnLeft_HitboxCoversLeftSide`, `BossAttack_HitboxOnRightOfPlayer_KnocksPlayerLeft`, `BossAttack_HitboxOnLeftOfPlayer_KnocksPlayerRight` | BUG-009, BUG-010, BUG-004 (audio, manual only) | Automated: passing; manual: after-fix pass |
| REQ-UI-01 | The health hearts show one full heart per health point | TC-UI-010 | `UpdateHealthDisplay_ShowsOneFullHeartPerHealthPoint` (health 3, 2, 1, 0) | | Automated: passing; manual: v0.2 pass |
| REQ-UI-02 | Pause freezes and restores the game, and does not resume it when another screen froze it | TC-UI-005, TC-UI-013 | `TogglePause_FromRunning_FreezesTimeAndShowsMenu`, `TogglePause_Twice_RestoresTimeAndHidesMenu`, `TogglePause_WhenGameAlreadyFrozenByAnotherScreen_DoesNotUnfreezeIt` | BUG-012 | Automated: passing; manual: pass |
| REQ-UI-03 | Menus work and give visual feedback | TC-UI-001 to 004 | None | BUG-006 | Manual: v0.2 fail on TC-UI-002; retested pass |
| REQ-UI-04 | Death and win screens, level timer, and level progression work | TC-UI-007 to 009, 011, 012, TC-UI-014 | `Die_BeforeFallbackDelay_DoesNotShowGameOverScreenYet`, `Die_WhenDeathAnimationEventNeverFires_ShowsGameOverScreenAfterFallbackDelay` (game over screen only) | BUG-007 (mitigation) | Automated: passing; manual: v0.2 pass, TC-UI-014 pass |
| REQ-UI-05 | Volume controls change master, SFX, and music volume | TC-UI-006 | None | OBS-001 | Manual: v0.2 pass with note |
| REQ-CFG-01 | Tags used by the code exist and build scenes exist | None | `RequiredTag_ExistsInProject`, `BuildSettings_EnabledScenes_ExistOnDisk` | | Automated: passing |

---

## Coverage observations

- Requirements with automated coverage: REQ-PLR-03 to 06, REQ-CMB-01 and 02, REQ-ENM-01 to 04, REQ-BOSS-01 and 02, REQ-UI-01 and 02, REQ-UI-04 (game over screen only), REQ-CFG-01.
- Manual-only requirements, with reasons given in `automation-test-strategy.md`: REQ-PLR-01 and 02, REQ-UI-03 and 05.
- Defects with no automated test: BUG-001, 004, 005, 006, and the animation part of BUG-007 (its game over screen mitigation is covered).

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)
