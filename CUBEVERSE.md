# CubeVerse — Android (Galaxy A32) build of Roblox-Unity

This fork is the CubeVerse rebrand of the upstream GPL-3.0 project
[KazuOfficial/Roblox-Unity](https://github.com/KazuOfficial/Roblox-Unity)
at base commit `65e919635aff43cf46478f64f16679c3deb458ed` (2022-09-08).
License (GPL-3.0) and upstream credits are preserved. This is a second,
distinct CubeVerse build (Unity base, `com.cubeverse.robloxunity`); it is
separate from the earlier BlockCity-based CubeVerse
(`com.cubeverse.blockcity`) and from PlayTopia/NotBlox/Rustudio deliveries.

## What changed in this fork

- Visible rebrand: company/product `CubeVerse`, version `1.0.0`,
  Android applicationId `com.cubeverse.robloxunity`.
- New icon `Assets/CubeVerse/icon.png`: drawn locally with Pillow
  primitives (isometric cube faces, teal/orange, opaque 1024x1024, no text,
  no Mario elements). It replaced the upstream icon slot via the editor
  script `Assets/Editor/CubeVerseBuild.cs`.
- Android config for the Galaxy A32: minSdk 22, ARM64 only
  (`AndroidTargetArchitectures: 2`), IL2CPP, auto-rotation. Applied both in
  `ProjectSettings.asset` and reproducibly by `CubeVerseBuild.Configure()`.
- Touch controls (`Assets/Scripts/CubeVerseTouchControls.cs`, runtime-created
  UI, mobile/handheld only): large joystick bottom-left, large jump button
  bottom-right (hold to re-jump on landing), one-finger drag on the rest of
  the screen orbits the camera around the player, two-finger pinch zooms.
  Desktop WASD/Space/mouse are unchanged: `RobloxianController` only falls
  back to touch axes when keyboard axes are idle, and jump accepts either
  Space (`Input.GetButtonDown("Jump")`) or the held touch button.
- Build scenes are exactly the five upstream enabled scenes
  (SampleScene, Menu, Play, Crossroads, Yorick's Resting Place).

## Mario-style assets: removal and honest rights status

GUID cross-reference over all seven upstream scenes showed every
Mario-character material (Goomba, Koopa, Cave Goomba, Weegee, Yoshi
variants, FatGuy, Fireguy, Geno), the MarioObby level mesh/materials and
their textures were referenced **only** by `Assets/Scenes/Mario Obby.unity`,
which upstream never included in `EditorBuildSettings`. The shipped build
scenes therefore never contained those assets. To keep this fork clean,
those Mario-only files (scene, `Assets/Levels/marioobby/`, the 14
Mario-only materials incl. Green Pipe/Pipe Blue/Castle Peach which had zero
scene hits, the Mario character images in `Assets/Images/`, and the five
unreferenced `84-849454_mario-goomba-*` materials) were removed from the
fork. Their SHA-256 inventory was recorded before removal (164 entries;
see the delivery proof). The upstream GPL-3.0 cannot license Nintendo IP,
and file names such as `84-849454_mario-goomba-paper-mario-goomba` look like
downloads from an image site: no clean licence is claimed for them.

Residual risk stays honest: the remaining upstream levels are fan remakes
of Roblox places (Happy Home, Crossroads, Yorick's Resting Place) with
upstream meshes/textures whose individual rights were not re-verified here.
Treat this as a fan-remake codebase under GPL-3.0 for code, not as
rights-cleared commercial art. Empty objects merely *named* `MarioObby` in
build scenes contain no mesh/material/script references and were left as-is.

## Building

Requires a Unity **2020.3.1f1** editor (exact version in
`ProjectSettings/ProjectVersion.txt`) with Android Build Support (IL2CPP)
and an activated Unity Personal/Plus licence on the building machine or CI
secret `UNITY_LICENSE` for `game-ci/unity-builder`. Headless entry point:
`-executeMethod CubeVerseBuild.BuildAndroid`, output `Builds/CubeVerse-android.apk`.

No Unity editor was present on the machines available for this attempt
(checked: no `unity`/`Unity`/`unityhub` binary; ~1.9 Gi RAM), and the fork
has no `UNITY_LICENSE` secret, so the CI run is expected to stop at licence
activation unless a licence secret is added by the account owner. Licence
activation needs the owner's own Unity account on Unity's own site/app —
never paste a Unity password or serial in chat.

Next manual step for a real APK: on an adult's PC, install Unity 2020.3.1f1
with Android (IL2CPP, ARM64) support, activate a Personal licence, open
this fork, run `CubeVerse > Configure Android for A32`, then build. Or add
the owner's `UNITY_LICENSE` secret to this repo's Actions secrets and
re-run `.github/workflows/build-android.yml`.
