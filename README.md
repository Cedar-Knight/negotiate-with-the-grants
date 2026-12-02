# Negotiate with the Grants

Open this repository folder directly in Unity Hub with Unity **2022.3.62f2c1**.

- `Assets/`: scripts, scenes, models, audio, and Unity metadata.
- `Packages/`: package manifest and dependency lock.
- `ProjectSettings/`: Unity project configuration.
- `.vsconfig`: Visual Studio component configuration.

Keep asset `.meta` files and third-party licenses with their assets. Generated caches, IDE files, logs, and builds are excluded by `.gitignore`.

## Current state — 2026-12-02

Delivery scope: flatten the former `Sam/` wrapper, consolidate ignore rules, and preserve all game content. Static acceptance compares the three Unity directory tree IDs and `.vsconfig` blob against the previous commit. Unity Editor, play mode, and builds have not been tested.

## Project plan

Markmap-compatible source; source review only, visual preview and learner review unperformed. Scope is directory organization; no gameplay implementation or schedule is approved here.

- Directory organization — Verified, 2026-12-02
  - Baseline: clean main branch; nested Unity project; two ignore files
  - Ownership: AI delivery; human time unrecorded; independent mastery unassessed
  - Prepare: inspect structure and path references
  - Change: flatten wrapper and merge ignore rules
  - Check: all three resource/configuration tree IDs and VS configuration blob unchanged; configured Game scene exists; ignore rules reviewed
  - Stop: collisions, unexpected content changes, or remote changes
  - Handoff: commit and publish to the existing repository
- Next check — Ready when requested
  - Open the root directory in the specified Unity Editor and verify the intended scene
  - Define separate scope for scene recovery or new gameplay if needed
  - Learning and transfer checks remain unattempted

## Session record

Changed: flattened the Unity project and consolidated ignore rules.
Evidence: subtree/blob equality and rename review recorded in the cleanup commit; runtime untested.
What I can now do: use the root folder as the Unity project; learner capability not assessed.
Still dependent on AI: organization and static checks were AI-delivered.
Next task: optionally verify scene import and play mode in Unity.

Shared workflow onboarding completed on 2026-12-02: full Guide and both figures read; canonical SHA-256 verified. Guide: `e7eb4fb98d3b02cbff983b408d7af1157053791e2942d0a0a042bb2a95cf6e10`. Roadmap: `cb882bc9ba5daf449f5a0671a3aae215b46bcc9ab34274ab1b23cda69bfe84c9`. G0 read for context; no stage completion inferred.
