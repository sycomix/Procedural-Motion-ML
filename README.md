# ProcMo Unity Procedural Bipedal Animation

This repository contains a Unity package-style project scaffold for a procedural bipedal animation system (walk, dance, navigate). Target Unity version: **2022.3 LTS**.

What's included:

- Project layout: `Assets/ProcMo/Runtime`, `Editor`, `Samples`, `Tests`
- `Packages/manifest.json` with recommended packages
- Skeleton runtime and editor C# scripts to be implemented iteratively

Next steps:

1. Open the project in Unity 2022.3 LTS and verify package installation.
2. Implement core gait generator, locomotion controller, and foot IK.
3. Add sample scenes and tests.

Fresh-install verification checklist:

- [ ] Open the project in Unity 2022.3 LTS and allow the Editor to finish the initial package import and domain reload.
- [ ] In the Package Manager, confirm the following packages are listed and resolved:
  - `com.unity.test-framework` (for running EditMode/PlayMode tests)
  - `com.unity.ext.nunit` (NUnit adapter, optional but helps test compatibility)
  - `com.unity.modules.animation`, `com.unity.modules.audio`, `com.unity.modules.ai` (engine modules required by the runtime code)
- [ ] Confirm there are no package import errors in the Console (e.g., ONNX importer errors). If you see import errors for optional packages (Barracuda etc.), remove those packages from `Packages/manifest.json` until you are ready to use them.
- [ ] Open `Window → General → Test Runner` and run EditMode and PlayMode tests. All tests in `Assets/ProcMo/Tests` should run and pass.
- [ ] Open sample scenes under `Assets/ProcMo/Samples/` and verify the sample humanoid prefab can be added and behaves without compile errors.

If you'd like, I can create a Git branch and prepare the first commit with these scaffolding files now. Reply with the branch name you'd like or say "create branch main-scaffold" to proceed.
