# AI Stride Training Arena

Stride (formerly Xenko) C# starter code for an AI-training arena. This repository is intentionally source-first: create a Stride project in Game Studio, then add the scripts in `src/StrideTrainingArena.Game`.

## What It Does

- Provides a `SyncScript` that simulates agents, goals, obstacles, and reward shaping.
- Writes JSONL observations through a reusable telemetry writer.
- Includes a small pure C# model so the reward logic can be unit-tested outside the editor.

## Setup In Stride

1. Install Stride.
2. Create a new 3D game project named `StrideTrainingArena`.
3. Copy the files under `src/StrideTrainingArena.Game` into the game project.
4. Attach `AiTrainingArenaScript` to an entity in the root scene.
5. Run the scene and collect `stride_ai_observations.jsonl` from the app data folder.

## AI Training Use

The script is designed for scalable synthetic data collection: spawn agents, move them toward goals, compute collision-aware reward, and log state transitions that can feed offline RL or behavior cloning.

