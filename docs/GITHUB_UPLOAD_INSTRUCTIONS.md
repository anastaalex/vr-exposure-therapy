# Upload Instructions — GitHub Portfolio

This package has been prepared for the existing `vr-exposure-therapy` repository. It **does not overwrite your README.md** and **does not contain third-party 3D models, audio assets, or scenes**.

## How to upload

1. Extract the ZIP **on your computer**. Do not upload the ZIP as-is.
2. In your GitHub repository, choose **Add file → Upload files**.
3. Drag the extracted **`Assets/` and `docs/` folders** (not their parent ZIP folder) into the browser upload area, preserving their directory structure. GitHub displays the relative file paths before committing; verify that paths look like `Assets/Scripts/core/TempleCobraSequence.cs` and `docs/SOURCE_CODE_OVERVIEW.md`.
4. Upload the `.meta` files along with their C# scripts. If hidden-file settings matter on your OS, ensure they were not skipped.
5. Set the commit message to `Add Unity C# source and technical documentation`.
6. After committing, browse to `Assets/Scripts/core/` and confirm all 23 source files and their `.meta` partners are present, and that the Greek comments display correctly.
7. Add a section/link in your existing root `README.md`: `[Technical code walkthrough](docs/SOURCE_CODE_OVERVIEW.md)`.
8. Keep the GitHub project description accurate: the repository is a **research prototype's selected source code and documentation**, not a standalone playable build.

## Important

- Do **not** upload the Unity `Library/`, `Temp/`, `Obj/`, or generated build folders.
- Do **not** upload unlicensed Asset Store models, textures, animation or audio files.
- Do **not** rename the seven mismatched scripts until they are tested in the original Unity Editor project.
- Do **not** overwrite the already-uploaded `README.md`, `screenshots/`, or existing `docs` pages.
- The original archive included 23 code files and 23 file `.meta` files. The `core.meta` directory metadata was not included.
