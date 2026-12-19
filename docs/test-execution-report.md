# Test Execution Report: Cave Slasher

**[README](../README.md) · [Test Plan](test-plan.md) · [Test Cases](test-cases.md) · [Automation Strategy](automation-test-strategy.md) · [Bug Reports](bug-reports.md) · [Traceability](traceability-matrix.md) · [Execution Report](test-execution-report.md)**

Only real results are recorded in this report. The automated totals come from the Unity Test Runner window.

---

## 1. Latest automated run

| Field | Value |
|---|---|
| Execution date | 2026-12-10, 8:57 pm |
| Software version | Repository commit `7efa47a` |
| Environment | Unity 2020.3.0f1, Windows 11 (10.0.26300, build 26300), Unity Test Framework 1.1.22 |
| How it was run | Unity Test Runner window |

| Suite | Total cases | Passed | Failed | Skipped |
|---|---|---|---|---|
| Edit Mode | 16 | 16 | 0 | 0 |
| Play Mode | 39 | 39 | 0 | 0 |
| **Total** | 55 | 55 | 0 | 0 |

The totals follow the test code: 40 methods, 55 cases once `[TestCase]` rows are counted. All tests passed in that run. A command-line run of `tools/run-tests.ps1` on 2026-12-15 gave the same totals: Edit Mode 16 of 16 and Play Mode 39 of 39 passed.

**Continuous integration:** the `Unity Tests` workflow on GitHub Actions runs both suites on every push and pull request. Its latest run passed. [TBD: CI run date and commit hash]

Defects identified by this run: none.

---

## 2. Defect history captured by failing runs

A test that fails before a fix and passes after it is the project's strongest evidence. These runs were captured as screenshots, stored in `docs/evidence/screenshots/`.

| Defect | Test that failed first | Failed as expected | Passed after fix | Evidence |
|---|---|---|---|---|
| BUG-002 | `CanAttack_AfterKnockbackEnds_ReturnsTrue` | Yes | Yes | `BUG-002-test-red.png`, `BUG-002-tests-green.png` |
| BUG-008 | `TakeDamage_ThreeHitsWhenMaxHealthIsFive_EnemySurvives` | Yes | Yes | `BUG-008-test-red.png`, `BUG-008-tests-green.png` |
| BUG-009 | `SpawnAttackHitbox_PlayerOnRight_HitboxCoversRightSide` | Yes | Yes | `BUG-009-test-red.png`, `BUG-009-tests-green.png` |
| BUG-010 | `BossAttack_HitboxOnLeftOfPlayer_KnocksPlayerRight` | Yes | Yes | `BUG-010-test-red.png`, `BUG-010-tests-green.png` |
| BUG-011 | `PlayerAction_HasGenericGamepadBinding` (3 cases) | Yes | Yes | `BUG-011-test-red.png`, `BUG-011-tests-green.png` |
| BUG-012 | `TogglePause_WhenGameAlreadyFrozenByAnotherScreen_DoesNotUnfreezeIt` | Yes | Yes | `BUG-012-test-red.png`, `BUG-012-tests-green.png` |
| ENH-001 (enhancement) | `Swing_WithAttackDamageTwo_ReducesEnemyHealthByTwo` | Yes | Yes | `ENH-001-test-red.png`, `ENH-001-tests-green.png` |
| BUG-007 (mitigation) | `Die_WhenDeathAnimationEventNeverFires_ShowsGameOverScreenAfterFallbackDelay` | Yes | Yes | `BUG-007-test-red.png`, `BUG-007-tests-green.png` |

---

## 3. Manual execution

### Original playtest (build v0.2, 2025-07-28 to 2025-08-02)

4 testers, 49 scripted steps: 196 step executions, 186 pass, 10 fail.

| Failed step | Testers failing | Defect |
|---|---|---|
| TC-UI-002 (menu highlighting) | 4 of 4 | BUG-006 |
| TC-PLAYER-008 (wall contact) | 4 of 4 | BUG-001 |
| TC-COMBAT-008 (repeated attack presses) | 2 of 4 | BUG-003 |

All four testers also noted that volume slider values were not consistent across levels (OBS-001).

### Post-fix manual verification (current build)

| Check | Result |
|---|---|
| BUG-002: attack and walking after being hit mid-swing | 0 of 10 attempts showed the defect after the fix (8 of 11 before) |
| BUG-008: hits to kill, Slime, Ghost, Spider at `maxHealth` 3 | 3 hits each, level 1 |
| BUG-008: Slime with `maxHealth` 5 (Play Mode only) | 5 hits |
| BUG-009 and BUG-010: boss attack from both sides | Hit and knocked away from the boss on both sides (5 of 5 attempts each) |
| BUG-011: jump, attack, pause on a non-PlayStation controller | Verified |
| ENH-001: enemies still die in 3 hits | Level 1 (enemy prefabs are shared across levels) |
| BUG-012: pause on win screen after the fix | Pass: Escape on the win screen neither opens the pause menu nor resumes time |
| BUG-001, 003, 004, 005, 006 retest | All five fixed on the current build (the fixes were made before this project) |
| BUG-007 recheck | Still reproduces, semi-rarely; frequency not recorded |
| BUG-007 mitigation: game over screen after dying | The game over screen appears; the falling animation glitch still occurs sometimes, especially in level 3 |

---

## 4. Relevant observations

- Two test setup flaws were found and corrected during development (see `automation-test-strategy.md`, section 12). Failing tests were investigated before any game code was changed.
- Several automated runs used real time (0.1 to 0.4 seconds); no flaky or unusually slow runs have been observed.

---

## 5. Known limitations

- Automated tests use stand-in objects with no Animator controller, so animation events are not exercised.
- Audio, animation quality, and visual feedback are checked manually only.
- CI depends on a Unity Personal license activated through GitHub secrets. Activation for older editors is fragile and may need maintenance.
- The original manual run was performed by the developer and three other playtesters, on build v0.2.

---

## 6. How to reproduce a run

1. Open the project in Unity 2020.3.0f1.
2. In Window > General > Test Runner, run the EditMode tab and then the PlayMode tab. Or close the editor and run `tools/run-tests.ps1`, which writes NUnit XML results to `TestResults/` and prints totals.
3. Or open the repository's Actions tab and view the latest `Unity Tests` run, which runs both suites and keeps the results as an artifact.

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)
