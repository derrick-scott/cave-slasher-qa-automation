# Test Cases: Cave Slasher (Manual)

**[README](../README.md) · [Test Plan](test-plan.md) · [Test Cases](test-cases.md) · [Automation Strategy](automation-test-strategy.md) · [Bug Reports](bug-reports.md) · [Traceability](traceability-matrix.md) · [Execution Report](test-execution-report.md)**

These cases were migrated from the original v0.2 playtest workbook and then improved: typos fixed, ambiguous wording clarified, duplicate IDs replaced (the workbook reused `TC_Attack_001` to `004` for the boss cases), and regression cases added for fixed defects.

---

## How to read this document

- **Test type:** F = functional, UI = interface and feedback, R = regression, N = negative or edge.
- **Priority** was assigned during this documentation pass (High, Medium, Low).
- **v0.2 result** is the real recorded outcome from the original run on Windows build v0.2 by 4 testers (Testers 1 to 4, dated 2025-07-28 to 2025-08-02). It is historical data and is not a result for the current build.
- **Current status** is left blank until the case is executed against the current build. Cases marked with a result there were verified as described in `bug-reports.md`.
- Tester names are omitted. Tester 1 is the developer.
- Original input wording "gamepad X" was replaced with the actual bindings: South button for jump, West button for attack.

Original run summary: 49 steps x 4 testers = 196 step executions, 186 pass, 10 fail (UI step 2 failed for all 4 testers, movement step 8 for all 4, attack step 8 for testers 1 and 2).

---

## Suite: Menus and UI (TC-UI)

Preconditions: Windows build, menu scene loaded, no overlays blocking the screen. Test data: none.

| ID | Title and steps | Expected result | Priority | Type | v0.2 result | Current status |
|---|---|---|---|---|---|---|
| TC-UI-001 | Main menu loads: launch the game and wait for the main menu | Main menu loads with 2 options visible | High | F | Pass x4 | |
| TC-UI-002 | Menu highlighting: use arrow keys to highlight each option | Each option highlights with visual feedback | Medium | UI | **Fail x4**: buttons could not be highlighted (BUG-006) | Pass (retested on the current build; fixed before this project) |
| TC-UI-003 | Start game: select and enter the play option | The first level starts | High | F | Pass x4 | |
| TC-UI-004 | Quit from menu: select and enter quit | The application closes | Medium | F | Pass x4 | |
| TC-UI-005 | Pause menu: open the pause menu with Escape or P, then close it | The pause menu opens and closes | High | F | Pass x4 | |
| TC-UI-006 | Volume controls: change master, SFX, and music volume | Each volume changes accordingly | Medium | F | Pass x4, all with the note "slider value not consistent across levels" (OBS-001) | |
| TC-UI-007 | Restart from death screen: use the continue button | The level restarts | High | F | Pass x4 | |
| TC-UI-008 | Exit from death screen: use the exit button | The application closes | Medium | F | Pass x4 | |
| TC-UI-009 | Advance from win screen: use the continue button | The next level loads with the player at full health | High | F | Pass x4 | |
| TC-UI-010 | Health display: take damage | A player heart sprite switches to empty on each hit | High | UI | Pass x4 | |
| TC-UI-011 | Level timer: start a level | The level timer advances once the player starts the level | Low | F | Pass x4 | |
| TC-UI-012 | Win screen trigger: reach the end of each level | The win screen appears on touching the level finish | High | F | Pass x4 | |
| TC-UI-013 | Pause on win screen (regression, BUG-012): reach the win screen, then press Escape twice | The game stays frozen behind the win screen | Medium | R | Not in original run | Pass: Escape on the win screen neither opens the pause menu nor resumes time |
| TC-UI-014 | Game over screen (regression, BUG-007): die several times, including mid-air | The game over screen always appears | High | R | Not in original run | Pass: the game over screen appeared (the death animation glitch still occurs sometimes, see TC-PLAYER-011) |

---

## Suite: Player movement (TC-PLAYER)

Preconditions: player loaded and enabled, physics functioning normally. Dependencies: working input system, physics, and animation handling. Test data: keyboard (A, D, Space) or gamepad.

| ID | Title and steps | Expected result | Priority | Type | v0.2 result | Current status |
|---|---|---|---|---|---|---|
| TC-PLAYER-001 | Move right: press D or push the gamepad stick right | Player moves right, walk animation plays, character faces right | High | F | Pass x4 | |
| TC-PLAYER-002 | Move left: press A or push the gamepad stick left | Player moves left, walk animation plays, character faces left | High | F | Pass x4 | |
| TC-PLAYER-003 | Stop: release movement input | Player stops, walk animation stops, idle resumes | Medium | F | Pass x4 | |
| TC-PLAYER-004 | Jump while grounded: press Space or the gamepad South button | Player jumps upward, jump animation plays during upward movement | High | F | Pass x4 | |
| TC-PLAYER-005 | Fall after jump: let the player fall | Fall animation plays while descending | Medium | F | Pass x4 | |
| TC-PLAYER-006 | Landing: land on the ground after falling | Transition to idle or walk depending on input, grounded confirmed | Medium | F | Pass x4 | |
| TC-PLAYER-007 | Move and jump together: press movement and jump at once | Player jumps forward, jump and walk animations blend or transition | Medium | F | Pass x4 | |
| TC-PLAYER-008 | Wall contact: move the player against a wall or collider | Player is blocked, animation continues if input is held, no clipping, player can slide down | High | N | **Fail x4**: player movement interrupted (BUG-001) | Pass (retested on the current build; fixed before this project) |
| TC-PLAYER-009 | Animation transitions: observe transitions between animations | Animations blend smoothly with no snapping, freezing, or missing states | Low | UI | Pass x4 | |
| TC-PLAYER-010 | Gamepad bindings (regression, BUG-011): on a non-PlayStation controller, use jump, attack, and pause | All three actions respond | Medium | R | Not in original run | Pass (verified on a non-PlayStation controller, per BUG-011 notes) |
| TC-PLAYER-011 | Death animation (BUG-007): die several times, including mid-air and in level 3 | The death animation plays instead of the falling animation | Medium | UI | Not in original run | **Fail**: the falling animation still plays instead of the death animation sometimes, especially in level 3 (BUG-007 open for the animation) |

---

## Suite: Player combat (TC-COMBAT)

Preconditions: player loaded and enabled, physics functioning normally. Test data: attack with Z or the gamepad West button.

| ID | Title and steps | Expected result | Priority | Type | v0.2 result | Current status |
|---|---|---|---|---|---|---|
| TC-COMBAT-001 | Attack starts: press Z or the gamepad West button | Attack animation starts | High | F | Pass x4 | |
| TC-COMBAT-002 | Attack sound: confirm the attack sound effect plays | Swing sound plays once | Low | F | Pass x4 | |
| TC-COMBAT-003 | Attack animation: observe the animation | Attack matches the facing direction and plays fully | Medium | F | Pass x4 | |
| TC-COMBAT-004 | Movement while attacking: move during an attack | Player movement speed is reduced | Medium | F | Pass x4 | |
| TC-COMBAT-005 | Movement after attacking: move immediately after attacking | Player regains full movement after the attack ends | High | F | Pass x4 | |
| TC-COMBAT-006 | Attack during knockback: press attack while knocked back | Attack does not trigger; player stays in knockback | High | N | Pass x4 | |
| TC-COMBAT-007 | Attack after knockback: attack right after knockback ends | Attack plays normally | High | R | Pass x4 | |
| TC-COMBAT-008 | Repeated presses: press attack repeatedly mid-animation | Only one attack plays per animation cycle with no interruption | High | N | **Fail for testers 1 and 2** (animation interrupted), pass for testers 3 and 4 (BUG-003) | Pass (retested; fixed before this project); automated guard test passing |
| TC-COMBAT-009 | Hit feedback: repeat attacks until an enemy is hit | Screen shakes and the enemy hit sound plays | Medium | F | Pass x4 | |
| TC-COMBAT-010 | Attack after hit mid-swing (regression, BUG-002): let an enemy hit the player during a swing, recover, then attack and walk | Attack works and walking speed is normal | High | R | Not in original run | Pass: 10 of 10 attempts after the fix (BUG-002 notes) |

---

## Suite: Enemies (TC-ENEMY)

Preconditions: player active, enemies alive and idle. Dependencies: player movement and attack working, enemy prefabs placed. Test control: both ground and flying enemy types, in the editor or a build.

| ID | Title and steps | Expected result | Priority | Type | v0.2 result | Current status |
|---|---|---|---|---|---|---|
| TC-ENEMY-001 | Idle: both enemy types remain idle until the player is detected | Enemies stay stationary | Medium | F | Pass x4 | |
| TC-ENEMY-002 | Detection: move the player into detection range | Enemies begin moving toward the player | High | F | Pass x4 | |
| TC-ENEMY-003 | Flying enemy: observe flying enemy movement | Flying enemies move without gravity and do not fall | Medium | F | Pass x4 | |
| TC-ENEMY-004 | Contact damage: collide the player with an enemy without attacking | Player takes damage, knockback applies if applicable | High | F | Pass x4 | |
| TC-ENEMY-005 | Valid hit: attack an enemy | Enemy flashes red briefly, knockback applies, hit sound plays | High | F | Pass x4 | |
| TC-ENEMY-006 | Recovery: observe the enemy after a hit | Enemy recovers and resumes moving toward the player | Medium | F | Pass x4 | |
| TC-ENEMY-007 | Death animation: reduce enemy health to zero | Enemy plays the death animation fully | High | F | Pass x4 | |
| TC-ENEMY-008 | Despawn: observe the end of the death state | Enemy disappears after the death animation ends | Medium | F | Pass x4 | |
| TC-ENEMY-009 | Hits during death: attack an enemy repeatedly during its death animation | No additional hit or damage states trigger | Medium | N | Pass x4 | |
| TC-ENEMY-010 | Hits to kill (regression, BUG-008): hit each enemy type until it dies | Each enemy dies in exactly 3 hits | Medium | R | Not in original run | Pass: Slime, Ghost, Spider each took 3 hits in level 1 (BUG-008 notes) |

---

## Suite: Boss (TC-BOSS)

Preconditions: player loaded, boss at full health. Dependencies: working input, physics, and animation handling. Note: the original workbook used IDs `TC_Attack_001` to `004` for these steps; they are renumbered here.

| ID | Title and steps | Expected result | Priority | Type | v0.2 result | Current status |
|---|---|---|---|---|---|---|
| TC-BOSS-001 | Idle: spawn the boss and keep the player out of detection range | Boss stays idle | Medium | F | Pass x4 | |
| TC-BOSS-002 | Detection: move the player into detection range | Boss walks toward the player | High | F | Pass x4 | |
| TC-BOSS-003 | Approach: let the boss approach the player | Boss stops at a fixed distance | Medium | F | Pass x4 | |
| TC-BOSS-004 | Attack start: wait for the boss to initiate an attack | Boss screams, then starts the attack animation | High | F | Pass x4 | |
| TC-BOSS-005 | Attack audio: check audio during the attack animation | Swing and impact sounds play | Low | F | Pass x4 | |
| TC-BOSS-006 | Interrupt attack: hit the boss during the attack freeze frame | Boss is interrupted and the attack cancels | High | N | Pass x4 (flagged for retest: see BUG-004, the double scream when hit during windup) | Not re-run as a separate case; the related BUG-004 retest (boss hit during windup) passed |
| TC-BOSS-007 | Hit reaction: hit the boss when it is not attacking | Boss flashes red, knockback plays, scream sound plays | Medium | F | Pass x4 | |
| TC-BOSS-008 | Knockback: check knockback during the hit animation | Boss moves back slightly during the hit animation | Medium | F | Pass x4 | |
| TC-BOSS-009 | Repeated hits: hit the boss repeatedly | Boss reacts to each hit as expected | Medium | N | Pass x4 | |
| TC-BOSS-010 | Defeat: deplete the boss health | Boss plays the death animation and disappears | High | F | Pass x4 | |
| TC-BOSS-011 | Hitbox side and knockback (regression, BUG-009 and BUG-010): let the boss attack with the player on its left, then on its right | The attack hits from both sides and knocks the player away from the boss | Medium | R | Not in original run | Pass: checked from both sides after the fix (BUG-010 notes) |
| TC-BOSS-012 | Death animation (regression, BUG-005): defeat the boss and watch the death animation | The animation plays smoothly once and the boss then despawns | Medium | R | Not in original run | Pass (retested on the current build; fixed before this project) |

---

## Candidate cases not yet written

- Volume slider position persists across levels (OBS-001): pending investigation

---

## Author

**Derrick Scott**

[Portfolio](https://derrick-scott.github.io/)
| [LinkedIn](https://www.linkedin.com/in/derrick-scott-980109236/)
| [GitHub](https://github.com/derrick-scott)
