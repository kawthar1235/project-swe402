# Phase 3 — Final Build and Presentation Report

## Project information

**Game:** Buried Outside  
**Genre:** Psychological Horror / Escape Room  
**Course:** SWE 402 — Game Design and Development  
**Team:** Forkan, Zahraa, and Kawthar  
**Unity:** Unity 6.5 (6000.5.9f1), URP, Windows, macOS, WebGL 
**Repository:** [project-swe402](https://github.com/kawthar1235/project-swe402)

## 1. Final build summary

Buried Outside is a horror escape game in which the player explores an interior environment, follows clues, solves connected puzzles, interacts with doors and objects, and survives a monster encounter. The Phase 3 build carries forward the Phase 2 gameplay systems and adds a final UI, audio, collision, navigation, AI, VFX, and stability pass.

The intended final flow is: start menu → straighten painting → collect record → insert record into gramophone → reverse playback to hear `7392` → enter the code on the chest → collect the key → unlock the first door → view the TV clue → complete the timed door sequence → face the monster → use the flashlight → win or fail.

### Release candidate

- **Final build / Unity Play link:** [Buried Outside on Unity Play](https://play.unity.com/en/games/b7aa0e26-006a-4a10-9b81-0a60575f2247/buried-outside)- **Fallback video:** **[add final video link]**
- **Fallback video:** [Watch the gameplay demonstration](https://youtu.be/lntQz96Jwy8)
- **Trailer:** [Watch the official trailer](https://youtu.be/2eLZmbkQThA)
- **Tested version:** Unity 6.5 (6000.5.9f1), URP, Windows

### Controls

| Action | Control |
|---|---|
| Move forward/backward | W/S or Up/Down arrows |
| Turn | A/D or Left/Right arrows |
| Look and aim | Mouse |
| Interact | Left mouse button |
| Drop held object | Space |
| Toggle flashlight | E |
| Chest keypad | Click number buttons, then Enter |

### How to run

1. Clone/download the final repository.
2. Open it with Unity 6.5 (6000.5.9f1).
3. Open the final gameplay scene.
4. Confirm the scene is in Build Profiles/Build Settings.
5. Press **Play**, or open the release-candidate build.

## 2. Phase 2 work carried into Phase 3

Phase 2 already implemented the player controls, Rigidbody movement, raycast interaction system, object holding, doors, painting/record puzzle, gramophone clue, chest keypad, key, TV clue, timed door sequence, flashlight interaction, monster encounter, checkpoint return after loss, and basic win/fail triggers. These systems are part of the Phase 3 final build and are included in the final competency evidence.

The puzzle route is connected: the painting enables the record, the record enables the gramophone clue, the clue solves the chest, and the key unlocks progression. The TV provides the flashlight clue before the encounter. The code is `7392`; invalid keypad entries can be cleared and attempted again.

Phase 2 also provided the environment, URP materials, room layout, TV screen effects, local TV light, camera-relative held objects, monster animation, first-pass prompts, keypad/playback feedback, countdown/red pulse/noise feedback, gramophone audio, TV static, and basic checkpoint/game-state flow. Phase 3 completes and stabilizes these systems.

## 3. Team contributions

### Zahraa — movement, collision, navigation, interaction, and footsteps

| Work completed | Technical result | Phase 3 criterion |
|---|---|---|
| Added looping footsteps | Footsteps play while the player is actually moving forward/backward and stop when movement stops or the player is blocked. | Audio systems; gameplay feedback |
| Fixed undefined collision behavior | Collision setup became more logical and predictable. | Physics; debugging |
| Made the player Capsule Collider thinner | The player no longer catches on the door. | Physics and collision |
| Removed unreachable invisible plates | Confusing unusable collision geometry was removed. | Level usability; stability |
| Reshaped/repositioned the navigation collider/area | Walkable and blocked areas match the intended room. | AI; navigation; readability |
| Enlarged the TV Box Collider | TV interaction is reachable and reliable. | Core gameplay; interaction |
| Added NavMesh Obstacles | Unwanted traversal through restricted places is blocked. | Navigation; AI; collision reliability |
| Added/corrected the monster route | The monster uses a configured route for the encounter. | AI behavior; gameplay loop |
| Integrated monster scripts, animation, and outcomes | Monster behavior connects to flashlight defeat, win, and loss logic. | AI; technical art; game-state flow |

### Forkan — audio, monster behavior, VFX feedback, and interaction clarity

| Work completed | Technical result | Phase 3 criterion |
|---|---|---|
| Corrected monster sound around walls | Walls affect the sound and the monster no longer incorrectly passes through walls after a door opens. | Spatial audio; stability |
| Added blood effect and scream on capture | The fail state has visual and audio feedback. | VFX; SFX; fail state |
| Added Inspector-configurable win sound | The success event plays an adjustable sound. | Game-state flow; event-driven audio |
| Added menu/settings background music | Music stops when gameplay begins. | Music integration; state flow |
| Fixed the audio slider | It changes volume instead of incorrectly muting the sound. | UI/UX; audio systems |
| Added configurable monster return pause | The monster pauses for an adjustable duration at its starting point. | AI behavior; pacing |
| Improved door opening/closing sounds | Door SFX are triggered by door events. | Event-driven SFX |
| Changed the interaction panel border to red | The active interaction state is clearer. | UI/UX; readability |
| Adjusted TV-room sound by player position | TV sound provides positional/spatial awareness. | 3D audio; scene readability |

### Kawthar — final UI, menu, puzzle feedback, clue audio, and presentation

Kawthar’s Phase 2 work is carried into Phase 3 and reported here because the Phase 3 requirement evaluates the completed user-facing UI, not only the Phase 2 prototype.

| Work completed or carried forward | Technical result | Phase 3 criterion |
|---|---|---|
| Implemented/refined the start menu | The player has a clear entry point into the game. | UI/UX; game-state flow |
| Developed the final interaction UI | Prompts and the red interaction border communicate available actions. | UI/UX feedback |
| Improved puzzle feedback | Keypad input, playback controls, and object-use feedback communicate actions. | Core gameplay; usability |
| Integrated countdown presentation | Timed sequences use countdown, red pulse, and subtle noise feedback. | UI feedback; technical art |
| Prepared gramophone clue audio | Normal/reversed playback supports the clue `7392`. | Audio; puzzle readability |
| Prepared TV presentation | TV screen, static, scanlines, noise, and local light support the clue scene. | VFX; rendering; technical art |
| Prepared the interior map and room presentation | Environment assets, furniture, props, and layout support the escape-room route. | Graphics; scene readability |
| Continued settings and hint presentation | Final settings, hints, and volume controls support usability without revealing solutions. | UI/UX; accessibility |

## 4. Core gameplay, physics, and AI

The player uses Rigidbody movement, raycast interaction, and a camera hold point for the record, key, and flashlight. Held-object colliders are disabled while carried and restored when dropped. Phase 3 corrected the player Capsule Collider, door collision, invisible plates, TV Box Collider, navigation boundaries, and restricted areas.

The monster behavior includes waiting, active encounter, player caught, and defeated outcomes. The corrected monster route uses the navigation setup, and the return pause makes the chase pacing readable. The final test must confirm that the monster follows its route and cannot pass through unwanted spaces.

The game-state flow connects menu entry, puzzle progression, timed door, monster pursuit, failure, retry, and victory. Checkpoint return must occur only after failure; victory must remain active and lead to the final exit/completion state.

## 5. Visual production pass

The environment uses interior assets, furniture, horror props, interactive objects, and URP materials. The flashlight is both a lighting tool and the monster-defeat mechanic. The TV uses a screen surface, static/scanline/noise effects, and a local light. The timed sequence uses red pulse and noise feedback. Monster animation, camera-relative held objects, blood VFX, and interaction-border feedback support the final polish.

The final submission must add evidence for the remaining graphics requirements:

- **Lighting screenshot:** **[add final Game/Scene view]**
- **Materials/shader evidence:** **[add screenshot/path]**
- **Camera evidence:** **[add screenshot/path]**
- **Post-processing settings/evidence:** **[add screenshot/path]**
- **Final exit/monster defeat evidence:** **[add screenshot or explain remaining issue]**

## 6. Audio production pass

The final audio system combines the Phase 2 puzzle audio with Phase 3 event-driven and spatial feedback:

- looping footsteps while the player is genuinely moving;
- gramophone normal/reversed playback revealing `7392`;
- door opening and closing SFX;
- monster sound affected by walls and doors;
- blood and scream on capture;
- configurable win sound;
- menu/settings music that stops in gameplay;
- a working volume slider; and
- positional TV-room sound that changes with player position.

The final audio test must verify that footsteps do not play while the player is pressing movement against a wall, menu music does not continue over gameplay, the TV is not excessively loud, and the volume slider changes continuously.

## 7. UI/UX feedback pass

The Phase 2 first-pass menu, prompts, keypad feedback, playback controls, and countdown are now part of the Phase 3 final UI pass. The final UI includes:

- start/menu entry;
- consistent interaction prompts that do not reveal puzzle solutions;
- keypad input and invalid-entry feedback;
- gramophone playback controls;
- red interaction border;
- timed countdown and red urgency feedback;
- settings and working volume slider;
- win feedback with win sound;
- fail feedback with blood, scream, and checkpoint recovery; and
- TV clue and flashlight objective presentation.

## 8. Performance and optimization report
A WebGL Development Build was used for profiling. The published Unity Play link is provided as the final playable build.

### Test setup

| Required evidence | Result |
|---|---|
| Test hardware/OS | MacBook Pro 14-inch, Apple M5 chip, 24 GB RAM, macOS Golden Gate 27.2.1 |
| Build platform | WebGL / Web – Desktop |
| Resolution/quality | Full HD (1920×1080) Game View; WebGL browser testing |
| Target FPS | 60 FPS |
| Target frame time | 16.667 ms |
| Observed Game View FPS | 528.2 FPS |
| Global frame time | 1.9 ms |
| GPU frame time | 1.6 ms |
| Normal selected CPU frame time | 2.656 ms |
| Worst selected CPU frame time | 14.643 ms |
| Worst selected GPU time | 5.781 ms |
| Scripts in worst frame | 0.405 ms |
| Rendering in worst frame | 0.125 ms |
| GC allocation | 42.0 KB in the worst selected frame |
| GC collection time | 0.000 ms |
| Rendering statistics | 145 SetPass calls, 4,331 draw calls, 4.3 million triangles |
| Memory statistics | 3,338.9 MB total allocated memory; 497.1 MB graphics memory; 251.0 MB texture memory |
| Build configuration | Development Build used for profiling |
| Build size | 180.8 MB |
| Unity Play load time | Approximately 1 minute 37 seconds |
| Average/minimum FPS | Not separately measured |

### CPU and GPU profiling
The normal and worst selected frames remained below the 16.667 ms frame-time budget required for 60 FPS. The highest CPU frame time was 14.643 ms, which was close to but still below the target budget.

In the highest selected frame, Scripts used 0.405 ms and Rendering used 0.125 ms. The largest marker was File.Read at 9.548 ms, together with EditorLoop and RenderLoop activity. This indicates temporary loading/editor overhead rather than a continuous gameplay scripting or physics bottleneck.

### Memory and rendering statistics

The Unity Editor Profiler recorded approximately 4.19 GB of total used Editor memory, 17.0 MB of texture memory, approximately 0.61 GB of mesh memory, and approximately 37.5 MB of audio memory.

The selected rendering statistics showed 27 batches, approximately 38.99K SetPass calls, and approximately 46.39K triangles. These values were recorded during Editor Play Mode and should not be interpreted as exact memory usage for the published Unity Play build.

### Garbage collection

The normal selected frame allocated 1.4 KB. The highest selected frame recorded 396 allocations totaling 42.0 KB. However, the GC collection time was 0.000 ms in the selected frame.

### Bottleneck analysis and fixes

No continuous CPU or GPU bottleneck was visible in the selected gameplay frames. The highest spike was mainly associated with temporary File.Read, EditorLoop, and RenderLoop activity.

The Phase 3 stability and optimization work included:

- thinning the player Capsule Collider;
- removing unreachable invisible collision plates;
- reshaping the navigation collider;
- adding NavMesh Obstacles;
- enlarging the TV Box Collider;
- correcting the monster navigation route;
- correcting the audio slider;
- improving door, monster, TV, footsteps, win, and capture audio; and
- testing the final scene through the main puzzle and monster areas.

### Before/after comparison

A numerical Phase 2 performance baseline was not recorded, so a numerical before/after comparison cannot be claimed. The Phase 3 comparison is therefore based on the documented technical fixes and the final Profiler measurements.


## 9. Bug triage and stability log

| Severity | Issue | Resolution/action | Status |
|---|---|---|---|
| High | Player collided with door. | Thinned Capsule Collider. | Resolved; retest |
| High | Monster/navigation entered unwanted spaces. | Reshaped navigation and added NavMesh Obstacles. | Resolved; retest |
| High | Victory returned player to checkpoint. | Separate victory from failure recovery. | Open from Phase 2 |
| High | Monster pursuit was inconsistent. | Correct route and tune chase behavior. | In progress |
| Medium | Invisible plates were unreachable/confusing. | Removed them. | Resolved |
| Medium | TV interaction area was too small. | Enlarged TV Box Collider. | Resolved; retest |
| Medium | Monster audio behaved incorrectly around walls/doors. | Corrected occlusion/door behavior. | Resolved; retest |
| Medium | Audio slider muted instead of adjusting volume. | Corrected slider binding. | Resolved |
| Medium | Prompts revealed too much. | Revise final UI wording. | Phase 3 action |
| Low | TV sound was too loud. | Balance positional TV audio and serialized volume. | Verification required |
| Low | Capture feedback was incomplete. | Added blood and scream. | Resolved; retest |

## 10. Final presentation package

### Live demo plan

1. Show the start menu and controls.
2. Complete the painting, record, gramophone, keypad, and key sequence.
3. Demonstrate TV interaction, the red border, and countdown.
4. Open a door and show the corrected collision.
5. Demonstrate the monster route, chase, and return pause.
6. Demonstrate monster audio occlusion around a wall/door.
7. Show capture with blood and scream.
8. Replay the encounter and defeat the monster with the flashlight.
9. Show win sound and final win UI/exit.
10. Show settings, volume slider, and menu-to-game music transition.
11. Show Profiler evidence and summarize stability fixes.

**Fallback video:** **[add final video link]**

### Repository cleanup

The final branch must contain `docs/phase3/final_report.md`, the final scene/assets, a complete README, controls/build instructions, no merge-conflict markers, no unnecessary recovery scenes, final build/video links, a versioned tag/release, documented issues, and profiling/visual evidence.

## 11. Competency evidence map
### Final gameplay appearance<img width="1280" height="831" alt="### Final gameplay appearance" src="https://github.com/user-attachments/assets/559a68f7-fa7e-4270-99ae-c5abe628f1dd" />

### Camera setup <img width="1280" height="674" alt="### Camera setup" src="https://github.com/user-attachments/assets/b28ea7e1-fa3a-4081-bf01-63bb6d2f29f7" />

### Lighting setup <img width="1151" height="1280" alt="### Lighting setup" src="https://github.com/user-attachments/assets/f5429e40-56ee-4a3a-bab8-6e1138c9050a" />

### Post-processing configuration <img width="1258" height="1280" alt="### Post-processing configuration" src="https://github.com/user-attachments/assets/671e1420-aa2d-4581-93b8-d357de470b19" />



| Competency | Phase 3 evidence |
|---|---|
| Core gameplay systems engineering | Player controls, connected puzzles, door/TV interaction, timed encounter, checkpoint failure, flashlight defeat, and win flow. |
| Physics and collision systems | Capsule Collider, door collision, removed plates, TV Box Collider, navigation boundaries, and NavMesh Obstacles. |
| AI behavior design | Monster route, encounter states, chase, defeat/capture, and configurable return pause. |
| Real-time graphics pipeline | URP materials, lighting, flashlight, TV light, screen effects, and scene readability. |
| Technical art and polish | Blood VFX, countdown pulse/noise, monster animation, camera holding, TV effects, and interaction border. |
| Audio systems design | Footsteps, clue audio, door SFX, monster occlusion, TV positional audio, menu music, win sound, scream, and volume control. |
| UI/UX feedback | Start menu, prompts, keypad/playback feedback, red border, countdown, settings, slider, and win/fail feedback. |
| Performance/debugging | Collision/navigation fixes, bug triage, Profiler evidence, bottleneck analysis, and stability checks. |
| Production/collaboration | Member contributions, Phase 2 carry-over, issue triage, README, final release, cleanup, and postmortem. |

## 12. Team postmortem

### What worked

The team connected the puzzle route, interaction system, monster encounter, flashlight objective, and checkpoint behavior. Phase 3 linked technical systems with clear feedback: footsteps, door sounds, TV audio, monster occlusion, capture VFX, win audio, red interaction feedback, and configurable monster pacing. Collision and navigation changes also improved reliability.

### What required rework

Phase 2 exposed door collision, unreachable invisible plates, a small TV interaction area, inconsistent monster pursuit, an incorrect victory checkpoint return, an incorrect audio slider, and incomplete audio transitions. These issues showed that scene references, colliders, navigation, UI, audio, and game-state logic must be tested together after every merge.

### What we would do next

- separate victory and failure recovery;
- complete and verify the illuminated exit;
- test a standalone build from a clean checkout;
- collect repeatable Profiler metrics;
- regression-test every interaction/collision boundary;
- refine prompts and final UI consistency;
- balance TV, monster, ambience, music, and SFX; and
- publish a versioned final release with an identical fallback video.
