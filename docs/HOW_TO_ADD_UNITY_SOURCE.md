# Uploading the original Unity project

This package is **documentation only**: it does not contain the Unity source code, installed packages, or an Android APK. To turn the GitHub repository into a source-code portfolio, copy the real project from the PC where you developed it.

## Typical Unity project structure

The project root normally contains:

```text
Assets/
Packages/
ProjectSettings/
```

Upload **all three** plus relevant root configuration files (e.g. `.gitignore`). The `Assets/` folder must retain the matching `.meta` files. Do **not** upload `Library/`, `Temp/`, `Logs/`, `Obj/`, or generated `Builds/` folders.

## Steps — recommended (GitHub Desktop)

1. Clone the existing **vr-exposure-therapy** repository locally with GitHub Desktop.
2. Copy your original Unity project's `Assets/`, `Packages/`, `ProjectSettings/` and necessary root files into the cloned folder.
3. Keep the `.gitignore` from this package so large/generated Unity folders are excluded.
4. Check for API keys, passwords, private data, and third-party assets you aren't allowed to redistribute before committing.
5. Review the changed file list in GitHub Desktop. Commit it with an accurate message such as `Add Unity VR application source` and push to GitHub.
6. Clone afresh or open the clone in Unity Hub to confirm its structure, packages and scenes import correctly.

**Large assets:** GitHub limits individual files, so for source assets above GitHub limits consider Git LFS and verify size quotas and license restrictions before pushing. For a demo APK or gameplay video, use an appropriate release/download or video hosting rather than filling the source repository with generated builds.

## Showcasing the project

A short Quest gameplay capture of the Lobby and each scenario, plus screenshots, makes the repo much easier for recruiters to evaluate. Do not imply that functional headset testing demonstrated clinical effectiveness.
