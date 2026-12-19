# Test Plan: Cave Slasher

**[README](../README.md) · [Test Plan](test-plan.md) · [Test Cases](test-cases.md) · [Automation Strategy](automation-test-strategy.md) · [Bug Reports](bug-reports.md) · [Traceability](traceability-matrix.md) · [Execution Report](test-execution-report.md)**

| Field | Value |
|---|---|
| Project | Cave Slasher (Unity 2D action platformer) |
| Author | Derrick Scott |
| Document status | Draft for review |
| Last updated | 2026-12-15 |
| Game version under test | Original manual build v0.2, then the current repository state (`7efa47a`) |

Each section starts with a short note on its purpose, so the plan doubles as a reference for how a test plan is organized.

---

## 1. Project overview

*Purpose: gives a reader the context needed to judge the rest of the plan.*

Cave Slasher is a 2D action platformer built in Unity 2020.3.0f1. The player has 3 health, a melee attack, and a knockback reaction when hit. Three enemy types (Slime, Ghost which flies, and Spider) die after 3 hits. A boss with 3 health attacks with a hitbox and an invincibility window after being hit. The game is PC only. It has a menu scene and three levels (the boss is in level 3), plus pause, death, and win screens.

The game was first tested manually (4 testers, 49 scripted steps, bugs tracked in Jira). This project extends that work with automated tests, written documentation, and verified fixes.

---

## 2. Testing objectives

*Purpose: states what success looks like.*

1. Verify that core gameplay logic (health, damage, knockback, attack state, enemy and boss behavior) behaves as designed.
2. Detect regressions when game code changes, using an automated suite that can be rerun in minutes.
3. Document defects professionally, with reproduction steps, severity, priority, evidence, and verification.
4. Keep every test traceable to a feature (see `traceability-matrix.md`).
5. Demonstrate the difference between a broken test setup, a real defect, and a wrong assumption.

---

## 3. Scope: features included

*Purpose: defines what is tested.*

| Area | Included features |
|---|---|
| Player | Movement, jump, health, damage, damage immunity, knockback, control restoration, attack state |
| Combat | Swing damage (including the configurable `attackDamage`), one hit per swing, target filtering by tag, boss attack hitbox and knockback |
| Enemies | Health and death, detection range, contact damage, collider disabling on death |
| Boss | Health, invincibility window, death, attack hitbox side |
| UI and game state | Health hearts, pause and unpause, behavior when another screen already froze the game, menus, death and win screens, volume sliders |
| Configuration | Required tags, enabled build scenes, input bindings (keyboard and gamepad) |

---

## 4. Scope: features excluded

*Purpose: states what is deliberately not tested, so gaps are visible rather than hidden.*

| Excluded item | Reason |
|---|---|
| Camera scripts (`Camera2DFollow`, `CameraFollow`) and `Restarter` | Unity standard assets, not authored for this project |
| `PlayerInputActions.cs` internals | Generated code; the input map is validated through configuration tests instead |
| Animation smoothness, art, audio quality, screen shake | Subjective or visual; covered by manual observation only |
| Scene loading and level design | Scenes and third-party assets are not in the repository (license restriction) |
| Jump eligibility and ground detection | Depends on physics layers and a real Animator controller; manual coverage only (see limitations) |
| Audio call counts (for example, boss scream playing twice) | Brittle to automate; manual coverage only |
| Performance, compatibility, accessibility | Out of scope for this project |

---

## 5. Testing approach

*Purpose: explains how testing is carried out.*

- **Manual testing:** scripted steps migrated from the original v0.2 playtest, plus regression cases added for each fixed defect. Execution results are recorded only when a test is actually performed.
- **Automated white-box testing:** tests written after reading the game's C# source, targeting meaningful logic and boundaries.
- **Defect workflow:** a suspected defect gets a failing test first, then a manual reproduction in the real game, then a fix in a separate commit, then a passing test. Changes to game code are made in small, separate commits.
- **Test failures are investigated, not assumed to be game bugs.** Two test setup flaws were caught and corrected during this project (documented in `automation-test-strategy.md`).

---

## 6. Testing types

*Purpose: lists the techniques used.*

Functional, unit-level (single component), integration (two components passing a value), boundary-value analysis, equivalence partitioning, state-transition testing, negative testing, regression testing, and configuration (data) validation.

---

## 7. Tools and technologies

| Tool | Use |
|---|---|
| Unity 2020.3.0f1 | Game engine and editor |
| Unity Test Framework 1.1.22 (NUnit) | Automated Edit Mode and Play Mode tests |
| Input System 1.0.2 | Game input; validated by configuration tests |
| Git and GitHub Desktop | Version control, with separate commits for tests and fixes |
| Jira | Original defect tracking (ticket keys are not available) |
| GitHub Actions and GameCI | Continuous integration: runs both suites on every push and pull request |
| Spreadsheet | Original manual test execution record |

---

## 8. Test environment

*Purpose: lets someone else reproduce the results.*

- Operating system: Windows 11 (10.0.26300)
- Unity Editor: 2020.3.0f1
- Manual runs: Windows build v0.2 (original playtest) and Play Mode in the editor (post-fix checks)
- Automated runs: Unity Test Runner in the editor. Tests build their objects in code and do not need the third-party art or audio, which are excluded from the repository.
- Continuous integration: GitHub Actions with GameCI's unity-test-runner on an Ubuntu container, running Unity 2020.3.0f1

---

## 9. Entry criteria

- Project opens in Unity 2020.3.0f1 with no compile errors.
- Unity Test Framework is installed (1.1.22).
- Game scripts compile in the `CaveSlasher.Game` assembly and test assemblies reference it.

---

## 10. Exit criteria

- All automated tests pass on the final commit, locally and in the CI run for that commit.
- All High priority manual cases have been executed against the current build.
- Every documented defect has a status backed by evidence; no High severity defect remains open.
- Remaining gaps are listed under known limitations.

---

## 11. Known limitations

- Automated tests use stand-in objects: Animators have no controller, so animation events never fire in tests, and no real prefabs are used. A stand-in boss hitbox models the real prefab's collider offset.
- Some tests use real time (for example, a 0.3 second immunity window) and could be slow or flaky on a heavily loaded machine.
- The original manual tests were run by the developer and three other playtesters; developer bias is possible.
- Several original defects (BUG-001, 004, 005, 006, and the animation part of BUG-007) are manual-only and are not covered by automation.
- Priorities and severities for defects were assigned retrospectively because the original Jira values are not available.

---

## 12. Risks and assumptions

| Risk or assumption | Mitigation |
|---|---|
| Stand-in test objects may not match real prefabs | A manual reproduction is required before any automated failure is logged as a defect |
| Original Jira data is unavailable | Defects are re-documented from the ticket titles and the original workbook; ticket keys are marked unavailable |
| Third-party assets cannot be published | Tests are designed not to need them; screenshots show only the game |
| Design intent is taken from the developer | Intent is stated in each defect report (for example, enemies die in 3 hits) |

---

## 13. Related documents

- [Test cases](test-cases.md)
- [Automation test strategy](automation-test-strategy.md)
- [Bug reports](bug-reports.md)
- [Traceability matrix](traceability-matrix.md)
- [Test execution report](test-execution-report.md)

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)
