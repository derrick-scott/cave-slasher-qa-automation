# Bug Reports: Cave Slasher

**[README](../README.md) · [Test Plan](test-plan.md) · [Test Cases](test-cases.md) · [Automation Strategy](automation-test-strategy.md) · [Bug Reports](bug-reports.md) · [Traceability](traceability-matrix.md) · [Execution Report](test-execution-report.md)**

---

## Notes on this document

- **Severity** measures how much the defect harms the game. **Priority** measures how soon it should be fixed. They can differ: a rare crash can be high severity and low priority.
- All severities and priorities were **assigned retrospectively** during documentation. The original Jira values are not available.
- BUG-001 to BUG-006 come from the original Jira log. The ticket keys are not available, so only the ticket titles are recorded. BUG-007 onward were found during this project.
- "Found by" states how each defect was found. An automated test is described as confirming a defect only when it failed before the fix and passed after.
- Environment for all defects unless stated: Unity 2020.3.0f1, Windows.
- Test screenshots are in `docs/evidence/screenshots/`. The failing-run screenshots show the failing test but not always the failure message; where the message was captured, it is quoted in the report. Short recordings for BUG-002 and BUG-012 are in `docs/evidence/recordings/`; full-length videos are kept outside the repository because of their size.

---

## Summary

| ID | Title | Severity | Priority | Status | Found by |
|---|---|---|---|---|---|
| BUG-001 | Player sticks to wall colliders instead of sliding | Medium | Medium | Fixed before this project; retested, fixed | Manual playtest (Jira) |
| BUG-002 | Player cannot attack and moves slowly after being hit mid-swing | High | High | Fixed, verified | Manual playtest (Jira), confirmed by test |
| BUG-003 | Attack animation cancels when the button is pressed repeatedly | Medium | Medium | Fixed before this project; retested, fixed; automated test passing | Manual playtest (Jira) |
| BUG-004 | Boss scream plays twice if the boss is hit before the attack windup finishes | Low | Low | Fixed before this project; retested, fixed | Manual playtest (Jira) |
| BUG-005 | Boss death animation looks choppy and may restart before despawn | Low | Low | Fixed before this project; retested, fixed | Manual playtest (Jira) |
| BUG-006 | No visual feedback when navigating main menu buttons | Low | Medium | Fixed before this project; retested, fixed | Manual playtest (Jira) |
| BUG-007 | Falling animation plays instead of the death animation, and the game over screen does not appear | Medium | Medium | Mitigated: game over screen now always appears; animation glitch still occurs | Observed during manual testing |
| BUG-008 | Enemy `maxHealth` setting has no effect | Low | Low | Fixed, verified | Code review, confirmed by test |
| BUG-009 | Boss attack hitbox always covers the boss's left side | Low (latent) | Low | Fixed, verified | Manual testing, confirmed by test |
| BUG-010 | Boss attack knockback always pushes the player left | Low (latent) | Low | Fixed, verified | Manual testing, confirmed by test |
| BUG-011 | Jump, attack, and pause only bound to the DualShock layout | Medium | Low to Medium | Fixed, verified | Code review, confirmed by test |
| BUG-012 | Pause menu resumes the game behind the win screen | Medium | Low | Fixed, verified | Code review, confirmed by test and manual repro |

Also recorded: **ENH-001** (an enhancement, not a defect) and **OBS-001** (an untriaged observation).

---

## BUG-001: Player sticks to wall colliders instead of sliding

- **Source:** Jira ticket "player gets stuck on wall colliders instead of sliding" (key not available). Also failed step TC-PLAYER-008 for all 4 testers on v0.2.
- **Environment:** Windows build v0.2.
- **Preconditions:** a level with a wall or vertical collider.
- **Steps:** jump toward a wall and hold the movement direction into it.
- **Expected:** player is blocked and slides down the wall.
- **Actual:** player movement is interrupted and the player sticks (workbook note: "ensure wall collider lets player slide down").
- **Severity / Priority:** Medium / Medium.
- **Status:** Fixed before this project. Retested on the current build and no longer reproduces.
- **Note:** the fix was made before this project, so the change and commit were not recorded. Not covered by automation, because wall behavior depends on scene colliders that are not in the repository.
- **Evidence:** original workbook only.

---

## BUG-002: Player cannot attack and moves slowly after being hit mid-swing

- **Source:** Jira ticket "player becomes unable to attack and moves slowly if attack button is spammed during or right after knockback ends" (key not available).
- **Environment:** Play Mode in the editor, level1. Commit under test: `18f2cc8`.
- **Preconditions:** level1 loaded, player at full health, a Slime nearby.
- **Steps:**
  1. Walk toward a Slime while tapping attack (Z).
  2. Let the Slime touch the player while a swing is in progress.
  3. Wait for knockback to end, then stand idle.
  4. Try to attack and walk.
- **Expected:** attack works and walking speed is normal after recovery.
- **Actual:** attacks are ignored and walking is slowed; the `isAttacking` flag stays set until the level restarts.
- **Frequency:** 8 of 11 attempts; 8 of 8 when a swing was definitely in progress. (An attempt is one life from level start until death.)
- **Severity / Priority:** High / High. The player loses core combat for the rest of the level with no workaround.
- **Suspected cause:** the hit animation interrupts the swing before the `OnAttackEnd` event (frame 16), so `isAttacking` is never cleared. The enemy contact path did not reset attack state; the boss attack path did. The animator has transitions from Any State into the hit state.
- **Fix:** `PlayerHealth.RestorePlayerControl` now calls `ForceResetAttackState` (with a null check). Commit: `47659ab`.
- **Verification:** 0 of 10 attempts after the fix; `CanAttack_AfterKnockbackEnds_ReturnsTrue` failed before and passes after.
- **Failure message captured at the time:** `Expected: True But was: False`, at the final assertion in `CanAttack_AfterKnockbackEnds_ReturnsTrue`. The earlier check that knockback had ended passed, so the attack flag was the only blocker left.
- **Status:** Fixed, verified.
- **Evidence:** `docs/evidence/screenshots/BUG-002-test-red.png` and `BUG-002-tests-green.png`; short recordings `docs/evidence/recordings/BUG-002-before-fix.gif` and `BUG-002-after-fix.gif` (full-length videos are kept outside the repository).

  ![BUG-002 before the fix](evidence/recordings/BUG-002-before-fix.gif)

  ![BUG-002 after the fix](evidence/recordings/BUG-002-after-fix.gif)
- **Observation:** the interrupted swing's hitbox remains active during knockback.

---

## BUG-003: Attack animation cancels when the button is pressed repeatedly

- **Source:** Jira ticket "attack animation cancels when button is repeatedly pressed" (key not available). Also failed step TC-COMBAT-008 for testers 1 and 2 on v0.2 (testers 3 and 4 passed).
- **Steps:** press attack repeatedly during an attack animation.
- **Expected:** only one attack plays per animation cycle.
- **Actual (v0.2):** the attack animation was interrupted (workbook note: "add attack call cooldown").
- **Severity / Priority:** Medium / Medium.
- **Status:** Fixed before this project; retested on the current build and no longer reproduces. In the current code an `isAttacking` guard blocks a second attack until `OnAttackEnd` runs, and `CanAttack_AfterAttack1_ReturnsFalseUntilAttackEnds` passes. The fix commit was not recorded.
- **Evidence:** original workbook, passing automated test.

---

## BUG-004: Boss scream plays twice if hit before the attack windup finishes

- **Source:** Jira ticket "boss scream sfx plays twice if the boss is hit before completing the attack windup" (key not available).
- **Severity / Priority:** Low / Low.
- **Suspected cause (from reading the code, not verified):** `Boss.TakeDamage` plays a scream, and the attack animation also plays one through the `OnAttackScream` event; `TakeDamage` does not cancel the attack.
- **Status:** Fixed before this project. Retested on the current build and no longer reproduces.
- **Automation:** not automated (audio call counting is brittle).

---

## BUG-005: Boss death animation looks choppy and may restart before despawn

- **Source:** Jira ticket "boss death animations appears choppy and may restart before despawn" (key not available).
- **Severity / Priority:** Low / Low.
- **Status:** Fixed before this project. Retested on the current build and no longer reproduces.
- **Automation:** not automated (animation quality is a visual judgment).

---

## BUG-006: No visual feedback when navigating main menu buttons

- **Source:** Jira ticket "no visual feedback when navigation main menu buttons" (key not available). Also failed step TC-UI-002 for all 4 testers on v0.2.
- **Steps:** use the arrow keys to move between menu options.
- **Expected:** each option highlights with visual feedback.
- **Actual (v0.2):** buttons could not be highlighted (workbook note: "add btn highlight function").
- **Severity / Priority:** Low / Medium. It affects keyboard and gamepad users.
- **Status:** Fixed before this project. Retested on the current build and no longer reproduces.
- **Automation:** not automated (an Inspector color setting in a scene not included in the repository).

---

## BUG-007: Falling animation plays instead of the death animation, and the game over screen does not appear

- **Found by:** observed during manual testing, before any of the fixes in this project (the developer's recollection, so it is not believed to be caused by the BUG-002 fix). Retested on the current build: it still happens, semi-rarely, and more often than first thought. The rate was not recorded.
- **Impact:** if the death animation does not play, the game over screen (triggered from that animation) never appears and the player is stuck.
- **Severity / Priority:** Medium / Medium.
- **Suspected cause (hypothesis):** dying while airborne; the player's grounded animator value stops updating after death. Not investigated.
- **Status:** Mitigated. The game over screen now always appears, so the player is no longer stuck. The falling animation still sometimes plays instead of the death animation, especially in level 3. The root cause is not fixed, and whether it only happens when dying while airborne is not known.
- **Mitigation:** `PlayerHealth` starts a fallback timer (`deathScreenFallbackDelay`, default 3 seconds) when the player dies and shows the game over screen if the death animation event has not. Commits: `73a3f4b` (tests), `7efa47a` (fix).
- **Verification:** `Die_BeforeFallbackDelay_DoesNotShowGameOverScreenYet` and `Die_WhenDeathAnimationEventNeverFires_ShowsGameOverScreenAfterFallbackDelay` pass. The second test failed before the mitigation and passed after. Evidence: `docs/evidence/screenshots/BUG-007-test-red.png` and `BUG-007-tests-green.png` (failure message not captured). Manual recheck: the game over screen appeared when dying.
- **Residual severity:** Low (cosmetic), because the game over screen always appears.
- **Automation:** the game over screen mitigation is covered by two automated tests. The animation glitch itself is not automated, because it depends on animator transitions.

---

## BUG-008: Enemy health setting (`maxHealth`) has no effect on when enemies die

- **Found by:** code review, then confirmed by an automated test.
- **Environment:** Play Mode. Commit under test: `a3174dc`.
- **Preconditions:** an enemy (Slime, Ghost, or Spider), or an `Enemy` component on a test object, with `maxHealth` set to 5.
- **Steps:** set `maxHealth` to 5, deal 1 damage three times, observe whether the enemy is alive.
- **Expected:** the enemy survives with 2 health and needs 5 hits to die.
- **Actual:** the enemy died on the third hit regardless of `maxHealth`.
- **Impact:** not visible with shipped values, because enemies are meant to die in 3 hits. The prefabs said 100, but a separate hardcoded rule decided death, so the setting was misleading.
- **Severity / Priority:** Low / Low to Medium.
- **Cause:** `Enemy.TakeDamage` killed the enemy when `currentHealth <= 0` or when `hitsTaken >= 3`; the second condition ignored `maxHealth`.
- **Fix:** removed the `hitsTaken` rule so death depends on `currentHealth` only, and set `maxHealth` to 3 on the three enemy prefabs and level instances to keep the intended 3-hit behavior. Commit: `b3bea0c`.
- **Verification:** `TakeDamage_ThreeHitsWhenMaxHealthIsFive_EnemySurvives` failed before (with a setup check proving the enemy started with 5 health) and passes after. Manual check after the fix: Slime, Ghost, and Spider each died in 3 hits at `maxHealth` 3 in level 1. A `maxHealth` 5 enemy took 5 hits in Play Mode.
- **Failure message captured at the time:** `Expected: False But was: True`, at the death assertion. The setup check had already passed, so the enemy started with 5 health and still died after 3 hits.
- **Note:** no before-fix recording exists of the `maxHealth` 5 case, so the failing test is the before evidence. A baseline recording of hits-to-kill with `maxHealth` 100 exists.
- **Status:** Fixed, verified.
- **Evidence:** `docs/evidence/screenshots/BUG-008-test-red.png` and `BUG-008-tests-green.png`; a baseline recording of hits-to-kill is kept outside the repository.

---

## BUG-009: Boss attack hitbox always covers the boss's left side

- **Found by:** manual testing, then confirmed by automated test.
- **Preconditions:** boss level.
- **Steps:** stand to the left of the boss and let it attack; then stand to the right and repeat.
- **Expected:** the attack hits from both sides.
- **Actual:** the attack hit every attempt from the left and never from the right. Attempt counts were not recorded before the fix.
- **Cause:** `Boss.faceRight` was never updated when the boss turned (the `FlipSprite` parameter shadowed the field), and the hitbox prefab is authored for a boss facing left.
- **Why latent:** the boss is in level 3 and the player cannot jump over it, so it can only be fought from one side.
- **Severity / Priority:** Low (latent) / Low.
- **Fix:** `SpawnAttackHitbox` now derives facing from the sprite scale and mirrors the hitbox when the boss faces right; the unused `faceRight` field was removed and the `FlipSprite` parameter renamed to `faceLeft`. Commit: `5dd72a5`.
- **Verification:** `SpawnAttackHitbox_PlayerOnRight_HitboxCoversRightSide` failed before and passes after; manual check from both sides after the fix succeeded (5 of 5 attempts).
- **Test correction:** the first version of the hitbox tests measured the object's transform position instead of the collider's position and would have broken the working side. They were corrected before the fix.
- **Status:** Fixed, verified.
- **Evidence:** `docs/evidence/screenshots/BUG-009-test-red.png` and `BUG-009-tests-green.png` (failure message not captured).

---

## BUG-010: Boss attack knockback always pushes the player left

- **Found by:** manual testing, then confirmed by automated test.
- **Steps:** get hit by the boss attack from the right side.
- **Expected:** the player is knocked away from the boss.
- **Actual:** knockback direction was hardcoded to `Vector2.left`.
- **Severity / Priority:** Low (latent) / Low, for the same reason as BUG-009.
- **Fix:** `PlatformerCharacter2D.OnTriggerEnter2D` now computes the push direction from the hitbox position relative to the player. Commit: `88bee82`.
- **Verification:** `BossAttack_HitboxOnLeftOfPlayer_KnocksPlayerRight` failed before and passes after; manual check from both sides succeeded (5 of 5 attempts).
- **Status:** Fixed, verified.
- **Evidence:** `docs/evidence/screenshots/BUG-010-test-red.png` and `BUG-010-tests-green.png` (failure message not captured).

---

## BUG-011: Jump, attack, and pause only bound to the DualShock layout

- **Found by:** code review of the generated input map, then confirmed by automated test.
- **Expected:** a generic gamepad can use jump, attack, and pause, as it can use movement.
- **Actual:** the three actions were bound only to `<DualShockGamepad>` paths, so other controllers could move but not jump, attack, or pause.
- **Severity / Priority:** Medium for non-PlayStation controllers / Low to Medium.
- **Fix:** rebound the three actions to the generic gamepad paths (South, West, Start) in `PlayerInputActions.inputactions` and regenerated `PlayerInputActions.cs`. Commit: `53ab4f8`. Tests commit: `e58df8f`.
- **Verification:** `PlayerAction_HasGenericGamepadBinding` (Jump, Attack1, Pause) failed before and passes after. Verified on a non-PlayStation controller.
- **Status:** Fixed, verified.
- **Evidence:** `docs/evidence/screenshots/BUG-011-test-red.png` and `BUG-011-tests-green.png` (failure message not captured).

---

## BUG-012: Pause menu resumes the game behind the win screen

- **Found by:** code review, then confirmed by automated test and manual reproduction.
- **Steps:** reach the win screen and press Escape twice.
- **Expected:** the game stays frozen on the win screen.
- **Actual:** after the second press, `timeScale` returns to 1 and the game resumes behind the win overlay (the timer advances and the player can move).
- **Frequency:** 5 of 5 attempts.
- **Severity / Priority:** Medium / Low.
- **Fix:** `UIManager.TogglePause` no longer opens the pause menu when the game is already frozen. Commits: `ac083a7` (tests), `7f8aa92` (fix).
- **Verification:** `TogglePause_WhenGameAlreadyFrozenByAnotherScreen_DoesNotUnfreezeIt` failed before and passes after. Manual recheck after the fix: pressing Escape on the win screen neither opens the pause menu nor resumes time.
- **Status:** Fixed, verified.
- **Evidence:** `docs/evidence/screenshots/BUG-012-test-red.png` and `BUG-012-tests-green.png` (failure message not captured); a short before-fix recording is `docs/evidence/recordings/BUG-012-before-fix.gif`.

  ![BUG-012 before the fix](evidence/recordings/BUG-012-before-fix.gif)

---

## ENH-001: Attacker-owned damage value for player swings

- **Type:** enhancement, not a defect.
- **Request:** damage numbers should live on the attacker and be sent to the victim's `TakeDamage`. Before this, `AttackCollider` sent a literal 1.
- **Change:** added `PlatformerCharacter2D.attackDamage` (default 1); `AttackCollider` sends `owner.attackDamage` to `Enemy.TakeDamage`, falling back to 1 if no owner is set. Files changed: `PlatformerCharacter2D.cs`, `AttackCollider.cs`.
- **Tests:** 5 in `CombatIntegrationTests` at the time (enemy contact damage, swing damage at 1 and 2, one hit per swing, tag filtering). `Swing_WithAttackDamageTwo_ReducesEnemyHealthByTwo` failed before the change and passes after.
- **Manual check:** enemies still die in 3 hits, checked in level 1 (enemy prefabs are shared across levels).
- **Commits:** `491d46e`, `4673823`.
- **Evidence:** `docs/evidence/screenshots/ENH-001-test-red.png` and `ENH-001-tests-green.png` (failure message not captured).
- **Out of scope:** boss damage, boss attack damage, and spikes still use literal values, and `Boss.damageAmount` is unused. Candidate for future work.

---

## OBS-001: Volume slider position not consistent across levels

- **Source:** note recorded by all 4 testers on step TC-UI-006 (the step itself passed).
- **Status:** untriaged, not yet investigated. A possible cause is that slider UI values reset on scene load while the audio mixer keeps its value, but this is a guess.

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)
