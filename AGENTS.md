# Project Guide for AI Agents

## Project

Angry Birds 3D is a fan-made 3D physics puzzle game for PC. Gameplay centers on launching birds with a slingshot and destroying structures.

- This branch uses Unity 7 Alpha `7000.0.0a23`; `ProjectSettings/ProjectVersion.txt` is the source of truth. Re-check it when switching branches or updating the Editor.
- The project uses URP. The installed package versions are declared in `Packages/manifest.json` and resolved in `Packages/packages-lock.json`.
- Key package versions on this branch: URP `17.7.0`, Input System `7.0.0`, Cinemachine `6.7.0`, Addressables `5.0.0`, and Unity Test Framework `1.9.0`. VContainer, UniTask, and LitMotion are Git dependencies; R3 is embedded under `Packages/com.cysharp.r3`.

## Repository Layout

- `Assets/Scripts/` — runtime code organized by feature. There are no feature `.asmdef` files under `Assets/`; folder boundaries are organizational, not separate Unity assembly boundaries.
- `Assets/Scripts/_CompositionRoot/` — project/scene VContainer lifetime scopes and cross-feature mediators.
- `Assets/Scenes/`, `Assets/Prefabs/`, `Assets/Art/`, `Assets/Audio/`, `Assets/UI/`, `Assets/Settings/`, and `Assets/TextMesh Pro/` — Unity assets grouped by purpose.
- `Assets/Editor/` — Unity Editor tools, including generators and a mediator dependency validator.
- `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/` — Unity Test Framework tests.
- `Packages/manifest.json` and `Packages/packages-lock.json` — declared and resolved Unity package dependencies.
- `ProjectSettings/` — Unity project configuration, including the Editor version and render-pipeline assignments.

## Architecture and Conventions

- Runtime features include Bird, Slingshot, Block, Pig, ObjectCollision, ObjectDestruction, LevelState, LevelScore, Audio, Scene, UI, and GameState. Follow the nearest feature's existing structure, typically separating `Logic`, `Data`, `Views`, and installers.
- VContainer is the dependency-injection framework. `ProjectLifetimeScope` owns project-wide services; scene scopes such as `LevelLifetimeScope` and `MainMenuLifetimeScope` compose scene-specific features. Their `Configure` methods install feature `IInstaller`s into the container.
- Keep registrations beside the feature that owns the service. Use the existing hierarchy-registration helpers for scene `MonoBehaviour` instances, and register scene composition through the appropriate lifetime scope.
- Keep features loosely coupled. Cross-feature communication belongs in mediators under `_CompositionRoot/`, registered through the corresponding `*MediatorsInstaller`; avoid adding direct references between otherwise independent feature implementations.
- The shared `Ovoshnig.Mediation.Mediator` base binds R3 subscriptions in `Bind` and disposes them on teardown. For other reactive subscriptions, follow the owning object's lifetime and dispose subscriptions and R3 subjects/properties explicitly.
- R3 is used for reactive events and state; UniTask for asynchronous work; LitMotion and LitMotion.Animation for code-driven motion; Addressables for asset loading. Propagate cancellation tokens through asynchronous work where supported.
- Configuration is primarily authored as ScriptableObjects and registered by installers (for example, `GameSettingsInstaller`). Prefer existing settings assets over hard-coded gameplay values.
- UI code uses a mix of UI Toolkit, uGUI, and TextMesh Pro. Follow the framework already used by the target screen or view rather than introducing a new one.
- `Assets/Scripts/InputActions/InputActions.cs` is generated from `Assets/Settings/InputActions.inputactions`; edit the input-actions asset, not the generated C# file.
- Data storage uses `System.Text.Json` under `Application.persistentDataPath`; keep save/settings changes compatible with the existing `DataStorage` abstractions.
- `com.unity.pipeline` is the Unity Editor/game-control integration package, not the render pipeline. URP is provided separately by `com.unity.render-pipelines.universal`.
- Follow existing namespace conventions (`AngryBirds3D.*` and `Ovoshnig.*`); namespace-to-folder enforcement is disabled in `.editorconfig`, so do not rename namespaces mechanically.
- Keep classes narrowly scoped and use descriptive names; avoid generic `Manager` and `Controller` class names.
- Follow the existing C# style: four-space indentation, file-scoped namespaces, private fields prefixed with `_`, and explicit disposal/cleanup of owned resources. Modern C# syntax is used; `.editorconfig` sets a 110-character line ruler.
- Preserve Unity asset references and `.meta` files. Avoid manual edits to generated files, including IDE project/solution files and generated source.
- When Unity-specific skills are available, use the relevant one for Editor, build, test, or asset work; follow its supported commands instead of guessing.

## Validation

- Run relevant tests from `Assets/Tests/EditMode/` or `Assets/Tests/PlayMode/` with Unity Test Framework (declared as `com.unity.test-framework` in the package manifest).
- Validate gameplay, scene, prefab, and asset changes in the Unity Editor; use the Editor's build workflow for player builds.
- There are no repository-defined standalone build/test scripts. Do not claim a build or tests passed unless they were actually run.
