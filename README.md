# Cave Slasher QA Automation

A QA automation and software testing portfolio project built around Cave Slasher, a 2D action platformer I developed in Unity. It combines manual playtesting, automated testing with the Unity Test Framework, professional QA documentation, and defect tracking with verified fixes.

![Unity](https://img.shields.io/badge/Unity-2020.3.0f1-black)
![C#](https://img.shields.io/badge/C%23-Game%20Logic-purple)
![Unity Test Framework](https://img.shields.io/badge/Unity%20Test%20Framework-1.1.22-green)
[![Unity Tests](https://github.com/derrick-scott/cave-slasher-qa-automation/actions/workflows/unity-tests.yml/badge.svg)](https://github.com/derrick-scott/cave-slasher-qa-automation/actions/workflows/unity-tests.yml)

**[Portfolio](https://derrick-scott.github.io/) · [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/) · [Test Plan](docs/test-plan.md)**

---

## Overview

This project started as a manual QA playtesting case study for Cave Slasher, which I expanded significantly beyond the original playtest.

Rather than leaving the manual results in a spreadsheet, I built a complete testing workflow around the game:

- Manual playtesting: 4 testers, 49 scripted steps, and bugs tracked in Jira
- Automated Edit Mode and Play Mode tests using the Unity Test Framework
- A defect workflow where each fix is backed by a test that failed first and passed after
- A GitHub Actions workflow that runs both test suites on a clean machine for every push and pull request

I later added a documentation layer: a test plan, migrated and improved manual test cases, a requirements traceability matrix, structured bug reports, and an execution report.

This is a self-directed portfolio project, not professional QA employment. Everything here is limited to what the repository can show.

The intended audience includes hiring managers, QA leads, and engineers evaluating how I design tests, investigate failures, and document defects.

| | |
|---|---|
| Automated tests | 40 test methods, 55 test cases (16 Edit Mode, 39 Play Mode), all passing at the latest run |
| Manual test cases | 57 (49 migrated from the original playtest, 8 added as regression cases) |
| Defects documented | 12 (BUG-001 to BUG-012), plus 1 enhancement and 1 open observation |
| Defects with a failing test that turned green after the fix | 7 (BUG-002, 007 mitigation only, 008, 009, 010, 011, 012) |
| Continuous integration | GitHub Actions runs both suites on every push and pull request |

---

## Game Description

Cave Slasher is a 2D action platformer for PC. You fight through three cave levels with a sword, defeating Slimes, Ghosts, and Spiders, and face a boss in the final level. You have 3 health, get knocked back when hit, and enemies fall after 3 hits.

![Cave Slasher Gameplay](images/gameplay.png)

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A / D or Left / Right arrows | Left stick or D-pad |
| Jump | Space, W, or Up arrow | South button |
| Attack | Z | West button |
| Pause | Escape or P | Start |

---

## Testing Question

**Can the core behavior of a small indie game be verified automatically, and can each fix be proven rather than assumed?**

This project examines:

- Player health, damage, and combat state
- Enemy and boss behavior
- UI and game state
- Project configuration

The goal is to identify where automation gives reliable regression protection and where manual testing is still the right tool.

---

## Why This Matters

Games and ordinary software fail in the same ways: boundaries are off by one, state is not reset, settings are ignored, and fixes quietly break something else.

This project demonstrates how to:

- Catch regressions quickly after a code change
- Tell a broken test setup from a real defect and from a wrong assumption
- Document defects so someone else can reproduce them
- Decide what should not be automated, and say why

---

## Testing Workflow

![Workflow Diagram](images/testing-workflow.png)

```text
Manual Playtest / Code Review → Failing Automated Test
     → Manual Reproduction in the Game
     → Fix (separate commit)
     → Passing Test
     → Documentation
```

Each defect that has an automated test follows this path. A suspected defect is not logged until it is reproduced in the real game, because test objects can differ from the real prefabs. Defects that cannot be automated are labeled as manual-only.

---

## Features

- Automated Edit Mode and Play Mode suites using the Unity Test Framework (NUnit)
- White-box tests written from the game's C# source, covering boundaries, invalid states, and state transitions
- Integration tests for damage passed between attacker and victim
- Configuration tests for required tags, build scenes, and input bindings
- Regression tests for fixed defects, each with failing-then-passing evidence
- Manual test cases migrated and improved from the original playtest, plus new regression cases
- Requirements traceability matrix linking features, manual cases, automated tests, and defects
- Tests that build their own objects in code, so the suite does not depend on licensed art or audio
- Continuous integration with GitHub Actions: both suites run on a clean machine for every push and pull request, and the results are kept as a downloadable artifact
- Honest documentation of limitations and manual-only areas

---

## Test Run Screenshots

### Test Run 1: Edit Mode Suite

![Edit Mode Suite](images/editmode-tests-pass.png)

### Test Run 2: Play Mode Suite

![Play Mode Suite](images/playmode-tests-pass.png)

### Defect Evidence: BUG-002 Before the Fix

![BUG-002 Failing Test](docs/evidence/screenshots/BUG-002-test-red.png)

### Defect Evidence: BUG-002 After the Fix

![BUG-002 Passing Tests](docs/evidence/screenshots/BUG-002-tests-green.png)

### Defect Evidence: BUG-002 Recording Before the Fix

![BUG-002 Before the Fix](docs/evidence/recordings/BUG-002-before-fix.gif)

### Defect Evidence: BUG-002 Recording After the Fix

![BUG-002 After the Fix](docs/evidence/recordings/BUG-002-after-fix.gif)

---

## Testing Questions Answered

- Do health, damage, immunity, and death behave correctly at their boundaries?
- Can the player attack again after being hit mid-swing?
- Do enemies and the boss follow their health and invincibility rules?
- Does damage reach the right target, from the right side, by the right amount?
- Does the game stay frozen on the win screen after the pause key is pressed?
- Are the tags, scenes, and input bindings the code depends on actually configured?
- Which behavior is better left to manual testing?

## Key Findings

### Player and Combat

- BUG-002: the player could not attack and moved slowly after being hit mid-swing. It reproduced in 8 of 11 attempts before the fix and 0 of 10 after.
- BUG-003: repeated attack presses once cancelled the animation. A guard against a second attack is now covered by a passing regression test.

### Enemies

- BUG-008: the enemy `maxHealth` setting had no effect, because a separate hardcoded rule decided death.

### Boss

- BUG-009 and BUG-010: the boss attack hitbox and knockback only worked from the boss's left side. This was latent, because the level design only allows fighting from one side.

### UI and Game State

- BUG-012: pressing the pause key twice on the win screen resumed the game behind it. It reproduced in 5 of 5 attempts.

### Configuration

- BUG-011: jump, attack, and pause were bound only to the PlayStation controller layout.

### Manual-Only Items

- BUG-001, 004, 005, and 006 are animation, audio, physics-setup, and menu-feedback issues. They were fixed before this project and retested on the current build, but are not covered by automation.
- BUG-007: the falling animation sometimes plays instead of the death animation, especially in level 3. This used to leave the game with no game over screen. A fallback timer now guarantees the screen appears (covered by two automated tests), but the animation glitch itself is still open.

---

## Quality Recommendations

### Treat Configuration as Testable

Tags, build scenes, and input bindings can break the game silently. Cheap Edit Mode tests catch this class of problem in a fraction of a second.

### Keep One Source of Truth

BUG-008 and BUG-009 both came from a setting or field that did nothing while a separate rule did the real work. One value for health, and one for facing direction, removes that class of bug.

### Pair Every Fix With a Regression Test

A fix is only proven when a test fails before it and passes after. That pairing is what keeps old bugs from returning.

---

## Known Limitations

- Automated tests use stand-in objects with no Animator controller, so animation events are not exercised.
- Audio, animation quality, and visual feedback are verified manually only.
- Some defect severities and priorities were assigned retrospectively. Original Jira ticket keys are not available.
- The original manual testing included the developer as one of four testers.
- CI depends on a Unity Personal license activated through GitHub secrets. Activation for older editors is fragile and may need maintenance.
- The BUG-007 animation glitch is still open and manual-only; only the game over screen mitigation is automated.

---

## Future Improvements

- Tests that use a real Animator controller to exercise animation events
- Audio call counting through a test spy
- Extending attacker-owned damage to the boss, boss attacks, and spikes
- Preventing the player from pushing the boss
- Fixing the root cause of the BUG-007 animation glitch

---

## Project Structure

```text
cave-slasher-qa-automation/
│
├── .github/
│   └── workflows/
│       └── unity-tests.yml             # runs both test suites on GitHub Actions
│
├── Assets/
│   ├── 2D Assets/Scripts/              # game scripts (assembly CaveSlasher.Game)
│   ├── Scenes/                         # Menu, level1, level2, level3
│   └── Tests/
│       ├── EditMode/
│       │   └── ProjectConfigurationTests.cs
│       └── PlayMode/
│           ├── PlayerHealthTests.cs
│           ├── PlatformerCharacter2DTests.cs
│           ├── EnemyTests.cs
│           ├── CombatIntegrationTests.cs
│           ├── BossTests.cs
│           ├── PlayerDeathTests.cs
│           └── UIManagerTests.cs
│
├── docs/
│   ├── test-plan.md
│   ├── test-cases.md
│   ├── automation-test-strategy.md
│   ├── bug-reports.md
│   ├── traceability-matrix.md
│   ├── test-execution-report.md
│   └── evidence/
│       ├── screenshots/
│       └── recordings/
│
├── images/                             # README images
├── tools/
│   └── run-tests.ps1                   # runs both test suites in batch mode
│
├── Packages/
├── ProjectSettings/
└── README.md
```

---

## Testing Methods

| Method | Purpose | Output |
|----------|----------|----------|
| Manual Playtesting | Scripted step execution by 4 testers on build v0.2 | Test cases with recorded results, Jira bug reports |
| Edit Mode Tests | Validate configuration without running the game | Pass or fail per case |
| Play Mode Tests | Verify gameplay logic and integration with the game loop running | Pass or fail per case |
| Manual Reproduction | Confirm an automated failure in the real game before logging a defect | Frequency tallies and bug report evidence |
| Defect Documentation | Record each defect with steps, severity, priority, fix, and verification | Bug reports, traceability matrix, execution report |
| Continuous Integration | Run both suites on a clean machine for every push and pull request | Pass or fail check and downloadable test results |

---

## Technologies Used

### Game and Testing

- Unity 2020.3.0f1
- C#
- Unity Test Framework 1.1.22 (NUnit)
- Input System 1.0.2

### Tracking and Version Control

- Git and GitHub Desktop
- GitHub Actions with GameCI's unity-test-runner (continuous integration)
- Jira (original defect tracking)

### Documentation and Tooling

- Markdown
- PowerShell (test runner script)

---

## Getting Started

### Requirements

Unity 2020.3.0f1. The third-party art and audio are not included because of license restrictions, so the scenes show missing references. This is expected and does not affect the tests.

### Run

1. Clone the repo
   ```bash
   git clone https://github.com/derrick-scott/cave-slasher-qa-automation.git
   ```
2. Open the project in Unity Hub with Unity 2020.3.0f1
3. Open **Window → General → Test Runner**
4. Run the **EditMode** tab, then the **PlayMode** tab

To run both suites from the command line on Windows, close the editor and run `tools\run-tests.ps1` from the repository root. The workflow in `.github/workflows/unity-tests.yml` runs the same suites on GitHub Actions.

---

## Test Results

Latest run (2026-12-10, commit `7efa47a`): all tests passed, 55 of 55 (Edit Mode 16, Play Mode 39, 0 failed, 0 skipped). See the [execution report](docs/test-execution-report.md).

The same suite runs automatically on GitHub Actions for every push and pull request. See the [Actions tab](https://github.com/derrick-scott/cave-slasher-qa-automation/actions).

---

## Project Deliverables

- [Test plan](docs/test-plan.md)
- [Manual test cases](docs/test-cases.md)
- [Automation test strategy](docs/automation-test-strategy.md)
- [Bug reports](docs/bug-reports.md)
- [Requirements traceability matrix](docs/traceability-matrix.md)
- [Test execution report](docs/test-execution-report.md)
- Automated Edit Mode and Play Mode test suites
- Test runner script
- GitHub Actions workflow for continuous integration

---

## Credits and Assets

Game art and audio come from third-party asset packs used under their licenses. They are not included in this repository. The packs listed are the ones the game uses.

| Pack | Creator | Source | License |
|---|---|---|---|
| Bringer of Death (free) | Clembod | [Unity Asset Store](https://assetstore.unity.com/packages/2d/characters/bringer-of-death-free-195719) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Extension Asset) |
| Crystal World Platformer | Szadi Art. | [Unity Asset Store](https://assetstore.unity.com/packages/2d/environments/crystal-world-platformer-150016) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Extension Asset) |
| Martial Hero | Luiz Melo | [Unity Asset Store](https://assetstore.unity.com/packages/2d/characters/martial-hero-170422) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Extension Asset) |
| Gothicvania Swamp (paid) | Ansimuz | [Unity Asset Store](https://assetstore.unity.com/packages/2d/characters/gothicvania-swamp-152865) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Single Entity) |
| Rocky World Platformer | Szadi Art. | [Unity Asset Store](https://assetstore.unity.com/packages/2d/environments/rocky-world-platformer-150009) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Extension Asset) |
| 2D Simple UI Pack | OArielG | [Unity Asset Store](https://assetstore.unity.com/packages/2d/gui/icons/2d-simple-ui-pack-218050) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Extension Asset) |
| RPG Essentials Sound Effects (free) | leohpaz | [Unity Asset Store](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708) | [Unity Asset Store EULA](https://unity.com/legal/as-terms) (Extension Asset) |

---

## License

The original code, tests, and documentation in this repository are released under the [MIT License](LICENSE). Scripts derived from Unity's Standard Assets (2D) and all third-party art and audio keep their own licenses and are not covered by it.

---

## Origin

Originally developed as a manual QA playtesting case study for Cave Slasher: 4 testers, scripted test steps, and Jira bug reports.

The portfolio version extends that work with an automated test suite, a documented defect workflow, a traceability matrix, and fixes verified by regression tests.

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)

---

## Certificates

University of Minnesota: Software Testing and Automation

https://coursera.org/share/65f25ae361e70ff02725d14b9084a802

The Hong Kong University of Science and Technology: Software Engineering

https://coursera.org/share/39a887af1a44e0a0efd5c6ff0f0f5038
