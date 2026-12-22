# Code Review Notes — Source-Only Audit

This is a **static review of the submitted `core.zip`**, not a Unity Editor compilation or Quest headset test. It is an engineering checklist, not a confirmation that every feature works in a clean clone.

## Checks performed

- **23 `.cs` files and 23 corresponding `.cs.meta` files:** present.
- **Script GUIDs:** all 23 `.cs.meta` files contain unique GUIDs in the supplied archive.
- **Obvious secrets:** no clear API keys, tokens, passwords or URL endpoints were found by simple text-pattern inspection; this is not a comprehensive security review.
- **Third-party provenance:** impossible to verify from source alone. Confirm authorship and licenses before setting a public license on this code.
- **Character encoding:** four files contained Windows-1253/Greek comments. Only those four files have been converted to UTF-8 in the publication copy so GitHub displays the comments correctly. Executable C# logic was not otherwise modified.

## Seven C# filename / MonoBehaviour class mismatches

| Current file | `public class` declared |
| --- | --- |
| `AcrophobiaFallReset.cs` | `AcrophobiaFallResetTrigger` |
| `CharacterControllerNew.cs` | `ReptileStageController` |
| `CountDown.cs` | `Stage3Timer` |
| `ExitToLobbyButton.cs` | `ReptileExitToLobby` |
| `RAY INTERACTOR.cs` | `VRSwimmingController` |
| `ReptilephobiaSceneLoader.cs` | `ReptileSceneLoader` |
| `Scene Loader.cs` | `SceneLoader` |

Unity MonoBehaviour script files normally need matching class/file names for reliable Inspector attachment and serialization. **Do not rename files in the original working project merely to improve GitHub aesthetics.** First investigate Unity component references and scenes; make changes only in a backup and test them in the Unity Editor/headset while preserving `.meta` identities.

## Additional observations (not proven bugs)

1. `Stage3UnderwaterMovement.cs` enables its `moveAction` in `OnEnable()` but has no corresponding `OnDisable()` action cleanup. Check action ownership, especially if multiple components share the input action.
2. `RAY INTERACTOR.cs` declares `waterDrag` without currently using it in movement. Consider removing it or implementing drag if needed.
3. `StageTeleportController.cs` declares `standingHeight` without reading it in the uploaded script. Confirm whether it is historical configuration.
4. Multiple script implementations exist for stage movement and underwater movement. Confirm which are attached in scenes before treating any one version as canonical.
5. Scene names and serialized references need checking in the Unity Editor. For example, `SceneManager.LoadScene` requires the target scene to be available/configured at runtime.
6. Code references the Unity Input System package. Package versions and project settings were not included in the submitted ZIP.
7. Some `.cs` filename mismatches and Greek comment encodings reflect the original materials rather than a code review alteration.
8. The `core.zip` did not contain `Assets/Scripts/core.meta` (the `.meta` for the **folder itself**), though the earlier File Explorer screenshot showed it exists. Include that file if reconstructing a complete Unity project from source.

## Follow-up verification

- [ ] Inspect and test the original Unity project in an isolated backup.
- [ ] Confirm the scripts are authored or appropriately licensed for public redistribution.
- [ ] Check for Unity Console warnings and missing MonoBehaviour attachments.
- [ ] Check Build Settings scene availability and XR controller input binding.
- [ ] Retain original `.meta` GUIDs and include missing directory `.meta` files in a future full-source release.
- [ ] Test safe resetting, transitions, audio, object interactions, and VR comfort in the headset.
- [ ] Check whether any visual/media/model assets may legally be published.
- [ ] If a full runnable project is later shared, list dependency versions and Unity Editor version explicitly.

## Scope

These scripts do not include evidence of physiological data capture, heart-rate sensors, a database, clinical efficacy analysis, or AI-driven adaptation. Avoid claiming those features are implemented on the basis of this archive alone.
