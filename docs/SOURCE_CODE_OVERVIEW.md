# C# Architecture & Implementation Notes

> **Project:** VR Exposure Therapy — Unity / C# research prototype  
> **Source scope:** `Assets/Scripts/core/` — 23 source scripts with their Unity `.meta` files.  
> **Status:** Code excerpts and gameplay logic only. This repository does **not** presently contain a self-contained, runnable Unity project.

## Overview

The scripts coordinate a VR prototype with multiple exposure environments. They cover XR-rig positioning, locomotion, stage transitions, level completion, event-driven interactions, audio transitions, and environmental animation.

The code is valuable as a study of interactive VR systems; **it is not evidence that the project is clinically validated, medically approved, or collecting physiological signals.** No heart-rate acquisition, sensor integration, clinical outcome tracking, or database persistence is implemented in the 23 C# files supplied here.

## Flow

```text
Lobby
  ├─ Stage / scene selection
  ├─ Acrophobia ── staged height ambience, safe repositioning, completion
  ├─ Thalassophobia ── level selection, swimming, underwater timer
  └─ Reptile-related exposure ── creature animation, lever-triggered cobra sequence
                         ↓
                   Return to lobby
```

## Main script groups

### Shared XR and scene mechanics

| File | Primary role |
| --- | --- |
| `VRRigGravity.cs` | Applies a fixed CharacterController capsule and simulated grounding/gravity; includes a velocity reset method. |
| `StageTeleportController.cs` | Moves the XR rig to assigned transforms, temporarily disabling CharacterController and resetting vertical velocity. |
| `LobbySpawnController.cs` | Positions the player at the lobby spawn on scene entry. |
| `LobbyAudioSequence.cs` | Plays an initial spoken introduction once per app session, then fades in looped lobby music. |
| `Scene Loader.cs` | Scene loading, lobby return, and application quit. **Class declared:** `SceneLoader`. |

### Acrophobia / heights

| File | Primary role |
| --- | --- |
| `AcrophobiaAudioController.cs` | Changes city and wind volume across three stages. |
| `AcrophobiaFallReset.cs` | Detects player collision in a fall/reset trigger and returns XR rig to the main spawn. **Class declared:** `AcrophobiaFallResetTrigger`. |
| `FallWhooshController.cs` | Interpolates wind volume from the player's vertical position. |
| `AcrophobiaCompletion.cs` | Returns to a configured scene on player-trigger collision. |

### Thalassophobia / underwater

| File | Primary role |
| --- | --- |
| `ThalassophobiaStageController.cs` | Stage 1 rig repositioning; stage 2/3 and lobby scene transitions. |
| `RAY INTERACTOR.cs` | Implements `VRSwimmingController`: Input System move/ascend/descend actions, gravity toggling, buoyancy-style sinking and movement interpolation. |
| `Stage3UnderwaterMovement.cs` | Implements separate underwater locomotion, with keyboard E/Q controls for emulator testing. |
| `CountDown.cs` | Implements `Stage3Timer`: completion UI/audio, movement shutdown, and delayed return to lobby. |

### Reptile-related exposure

| File | Primary role |
| --- | --- |
| `ReptileAmbientMotion.cs` | Subtle procedural breathing and body movement. |
| `RattlesnakeAmbientMotion.cs` | Procedural head sway and intermittent tail rattle. |
| `ReptileStraightWalker.cs` | Moves a reptile forward, raycasts to track ground, and optionally aligns with a slope. |
| `ReptilephobiaManager.cs` | Moves XR rig directly to one of three stage spawns. |
| `CharacterControllerNew.cs` | Implements `ReptileStageController`, which disables CharacterController while moving between stage spawns. |
| `ReptilephobiaSceneLoader.cs` | Implements `ReptileSceneLoader` for stage and lobby transitions. |
| `ReptileStageEntrySelector.cs` | Opens stage 2 or the lobby. |
| `ExitToLobbyButton.cs` | Implements `ReptileExitToLobby` for the exit button. |
| `TempleVRLeverTrigger.cs` | Triggers a lever animator, sound, and delayed start of the cobra sequence. |
| `TempleCobraSequence.cs` | A coroutine moves a cobra along a path with eased interpolation, orientation offset, scale animation, audio cues, Unity Events, and an exit control. |

## Focused technical example — TempleCobraSequence

`StartCobraSequence()` checks that the relevant transforms exist and prevents multiple starts. It activates the model, aligns it to the path, plays an optional audio cue, fires a `UnityEvent`, and starts a coroutine. During the approach, `Mathf.SmoothStep` eases motion; the scale is reduced late in the approach using `Mathf.InverseLerp`, a squared parameter, and `Mathf.Lerp`. After a short pause, completion sounds and UI are triggered.

Related trigger: `TempleVRLeverTrigger.ActivateLever()`, which sets an Animator trigger and calls the sequence after a configurable delay.

## Integration requirements

- Unity project and scene files (not included here).
- Unity Input System package for classes using `UnityEngine.InputSystem`.
- XR rig, `CharacterController`, `AudioSource`, collider triggers, Animator, and other scene objects wired into serialized script fields.
- Correctly configured scene names and Build Settings.
- Third-party assets and their licenses, where used; **assets are intentionally excluded** from this source-only package.
- Existing `.meta` GUIDs must be preserved when reintegrating into the original Unity project.

## Reproducibility and boundaries

This copy is suitable for code review and portfolio demonstration. It cannot be assumed to compile or run independently because Unity scene setup, assets, packages and project settings are not included. Do not describe the repository as a complete playable application or as a clinical treatment system without appropriate additional evidence.

See `CODE_REVIEW_NOTES.md` for filename/class-name mismatches and other follow-up checks.
