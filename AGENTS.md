# Project Guide for AI Agents

## Project

Angry Birds 3D is a fan-made 3D physics puzzle game for PC, built with Unity 6 (project version `7000.0.0a22`). Gameplay centers on launching birds with a slingshot and destroying structures.

## Repository Layout

- `Assets/Scripts/` — gameplay systems, organized by feature; `_CompositionRoot/` contains cross-feature mediators and VContainer lifetime scopes.
- `Assets/Scenes/`, `Prefabs/`, `Settings/`, `UI/`, `Art/`, and `Audio/` — Unity scenes and project assets.
- `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/` — Unity Test Framework tests.
- `Packages/manifest.json` — Unity package dependencies.
- `ProjectSettings/` — Unity project configuration.

## Architecture and Conventions

- Feature code is split into focused systems and commonly uses `Logic`, `Data`, `Views`, `Mediators`, and `*Installer` folders/types. Follow the structure of the feature you are changing.
- VContainer provides dependency injection. Scene/project `LifetimeScope` classes under `_CompositionRoot/_LifetimeScope/` are composition roots: their `Configure` methods run feature installers and register cross-feature mediators in the scope's container.
- Feature `IInstaller`s register their services, entry points, and required Unity hierarchy instances with `IContainerBuilder`; composite installers delegate to smaller installers. Keep registrations with the owning feature and add scene/project wiring through the appropriate lifetime scope.
- Mediators are the explicit bridge between otherwise independent features (for example, forwarding a slingshot shot event to bird flight). They subscribe to R3 observables in `Bind`, are registered as VContainer entry points by `*MediatorsInstaller`, and dispose subscriptions through `CompositeDisposable` on teardown. Add cross-feature wiring to `_CompositionRoot/` rather than coupling feature implementations directly.
- R3 handles reactive events and state; UniTask handles asynchronous work; LitMotion and LitMotion.Animation provide code-driven motion/tween animations; Addressables handles asset loading.
- `Packages/manifest.json` includes `com.unity.pipeline`. This Unity Pipeline package lets a CLI/agent connect to the Editor or a running game to execute supported commands such as builds, tests, and play/pause. It is an Editor/game control integration, not the render pipeline. URP is provided separately by `com.unity.render-pipelines.universal`.
- When the agent environment provides Unity-specific skills, use the relevant one for Unity work. In particular, `unity-cli` helps operate Unity through its CLI, and `unity-pipeline` applies to render-pipeline tasks; consult the skill instructions for supported commands and scope rather than guessing.
- Keep classes narrowly scoped and use descriptive names; avoid generic `Manager` and `Controller` class names.
- Follow existing C# style: four-space indentation, file-scoped namespaces, private fields prefixed with `_`, and explicit disposal/cleanup of subscriptions and other owned resources. The configured line ruler is 110 characters.
- Preserve Unity asset references and their `.meta` files. Do not edit generated IDE project/solution files as source of truth.

## Validation

- Run relevant EditMode or PlayMode tests with Unity Test Runner or the supported Unity CLI integration when available.
- Validate gameplay or asset changes in the Unity Editor; use the Editor's build workflow for player builds.
- This repository does not define its own standalone build/test scripts. Use available Unity tooling and avoid claiming a build or tests passed unless they were actually run.
