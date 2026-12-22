<div align="center">

# VR Exposure Therapy

**A Unity-based virtual reality prototype for gradual exposure to fear-related stimuli**

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f3-222222?logo=unity&logoColor=white)](https://unity.com/)
![XR Interaction Toolkit](https://img.shields.io/badge/XR_Interaction_Toolkit-2.6.5-6558d3)
![Meta Quest 3](https://img.shields.io/badge/Tested_on-Meta_Quest_3-385bba)
![Research Prototype](https://img.shields.io/badge/Status-Research_Prototype-5a9a7a)

<img src="screenshots/project-cover.jpg" alt="Montage of the height, ocean, and reptile exposure VR environments" width="100%" />

*Undergraduate thesis project — Department of Informatics & Telecommunications, University of Ioannina (2026)*

</div>

## Overview

**VR Exposure Therapy** explores how immersive virtual environments can be designed to support **graded exposure** to different fear-related situations. Instead of presenting a single static experience, the prototype organizes each scenario into **three stages**, progressively changing visual and environmental characteristics.

The application was developed in **Unity** for **Meta Quest 3**. It combines controller-based interactions, teleportation and continuous movement, scene transitions, environmental design, and custom C# scripts.

> **Important:** This is an academic, technical research prototype — **not a clinically validated treatment or a medical device**. No clinical efficacy is claimed. Testing reported for the project was primarily functional testing on the target headset, not a clinical trial.

## At a glance

| | |
|---|---|
| **Platform** | Meta Quest 3 (Android APK) |
| **Engine / language** | Unity 2022.3.62f3 / C# |
| **XR framework** | XR Interaction Toolkit 2.6.5 |
| **Experiences** | Acrophobia, thalassophobia, reptile-related fear |
| **Structure** | 3 stages per experience, 9 logical exposure stages total |
| **Interaction** | Teleportation, continuous movement, snap turn, XR rays, interactable objects |
| **Project type** | Undergraduate thesis / functional research prototype |

## The three exposure scenarios

### 1. Acrophobia — fear of heights

A series of increasingly exposed urban rooftop environments. Progression adjusts **elevation, perceived openness, safety barriers, and available walking space**. The final stage adds a narrow wooden structure over a significant drop.

| Stage 1 — Lower rooftop | Stage 2 — Higher rooftop | Stage 3 — Narrow elevated structure |
|:---:|:---:|:---:|
| ![Lower protected rooftop](screenshots/acrophobia-stage-1.jpg) | ![More exposed rooftop](screenshots/acrophobia-stage-2.jpg) | ![High exposed structure](screenshots/acrophobia-stage-3.jpg) |

### 2. Thalassophobia — fear of deep/open water

An experience that increases distance from land and the sense of exposure to an unfamiliar marine environment. It moves from a small island setting to a boat, followed by a darker, more isolated underwater experience.

| Stage 1 — Island | Stage 2 — Boat / open sea | Stage 3 — Underwater environment |
|:---:|:---:|:---:|
| ![Island environment](screenshots/thalassophobia-stage-1.jpg) | ![Boat in open water](screenshots/thalassophobia-stage-2.jpg) | ![Dark underwater environment](screenshots/thalassophobia-stage-3.jpg) |

### 3. Reptile-related fear

A transition from viewing reptiles in **enclosed terrariums** to sharing a more open vegetation environment with reptile stimuli. The final stage is activated by interacting with a lever; it starts a cobra sequence **without loading a new Unity scene**.

| Stage 1 — Terrariums | Stage 2 — Vegetation | Stage 3 — Lever-triggered sequence |
|:---:|:---:|:---:|
| ![Terrarium displays](screenshots/reptile-exposure-stage-1.jpg) | ![Vegetated environment](screenshots/reptile-exposure-stage-2.jpg) | ![Final stage environment](screenshots/reptile-exposure-stage-3.jpg) |

## Key technical features

- **Central Lobby:** Select a scenario and return from an active environment without restarting the application.
- **Reusable XR rig:** Consistent controller interactions and locomotion across different scenes.
- **Two movement options:** Teleportation for comfortable navigation and continuous movement, plus snap turning.
- **Interaction-driven progression:** Doors, buttons and levers determine when the next stage begins.
- **Scene and state transitions:** Some stages load separate Unity scenes; other stages, notably the final reptile stage, change the state of the existing scene.
- **World collision and traversal:** Colliders and teleportation areas control movement through scene geometry.
- **Environmental atmosphere:** Lighting, scale and sound vary by scenario to communicate the intended exposure conditions.
- **Standalone deployment:** An Android APK build was created and tested on Meta Quest 3.

## Architecture

```text
Meta Quest 3 + tracked controllers
            │
            ▼
      XR Origin / Rig
            │
      ┌─────┴───────────────┐
      ▼                     ▼
Locomotion               XR Interaction
- Teleport                - Ray interactors
- Continuous move         - Buttons / levers
- Snap turn               - Doors
      └──────────┬──────────┘
                 ▼
          Scene management
                 │
                 ▼
               Lobby
           ┌─────┼─────┐
           ▼     ▼     ▼
         Heights Sea  Reptiles
           │     │     │
        3 stages each (some scene transitions,
        some state changes within a scene)
```

Scene selection and navigation logic use C# scripts, including a `SceneLoader` script. The structure allows scenario environments to be modified independently while reusing common XR functionality.

## Development and testing

The prototype was developed with **Unity 2022.3.62f3** and **XR Interaction Toolkit 2.6.5**, and functionally tested using a **Meta Quest 3** headset. The final build was deployed as an Android APK.

Key implementation challenges included consistent locomotion across scenes, correctly configured colliders and teleportation areas, interactive stage transitions, perceived scale, and maintaining an appropriate VR experience across different environments.

**Testing scope:** functional operation and interactions were tested on the headset. This work did **not** establish clinical effectiveness or evaluate outcomes in a controlled participant study.

## Source code and technical documentation

This repository includes **23 selected Unity C# scripts** and their matching `.cs.meta` files from the original project, provided as a **source-code portfolio showcase**.

- [Browse C# scripts](Assets/Scripts/core/)
- [Technical code walkthrough](docs/SOURCE_CODE_OVERVIEW.md)
- [Static code review and known issues](docs/CODE_REVIEW_NOTES.md)

The scripts cover XR locomotion, scene loading, stage progression, environment-specific interactions, timers, audio cues, and the final-stage cobra sequence. Some original filenames differ from their `MonoBehaviour` class names; these are documented in the review notes and have **not** been renamed without Unity Editor testing.

### Running / building

> **Not a standalone buildable Unity project.** The public repository provides selected source files, screenshots, and documentation. The full Unity scenes, models, audio, licensed third-party assets, package configuration, and playable APK are **not included**. Cloning the repository alone will not reproduce or build the original VR experience.

The original thesis prototype used Unity **2022.3.62f3**, XR Interaction Toolkit **2.6.5**, and **Meta Quest 3**. The project was functionally tested on the headset, but the publicly shared code has **not** been compiled or run independently from the original project. For a future reproducible release, the Unity scenes, project settings, package manifest, approved assets, and build instructions would need to be added after a licensing and compatibility review.

## Limitations and future directions

The prototype demonstrates technical feasibility rather than medical effectiveness. At this stage it has **no automatic adaptation based on physiological measurements**, **no systematic user-data recording**, and **no clinical evaluation with participants**. Possible future enhancements include:

- Evaluation with participants under appropriate ethical and clinical oversight.
- Physiological-signal monitoring and exposure adaptation.
- Hand tracking and more accessible interaction options.
- Clinician controls and structured exposure sessions.
- Additional environments and performance optimization.

## Credits and context

Created by **Alexandros Anastasiou** as an undergraduate thesis project at the **University of Ioannina — Department of Informatics & Telecommunications**, 2026.

Screenshots are taken from the project's thesis documentation. Certain models, textures or audio may be third-party assets and remain subject to their original licenses. **This repository does not grant reuse rights to third-party assets.**

---

<sub>Built to explore immersive interaction, XR development, and graded exposure design. Not intended for unsupervised clinical use.</sub>
