# CC0 Retro GameDev Starter Kit (SFX + VFX + Chiptune + PSX/PBR + Engine Scripts)

[![License: CC0-1.0](https://img.shields.io/badge/License-CC0_1.0-brightgreen.svg)](https://creativecommons.org/publicdomain/zero/1.0/)
[![Craft: 100% Pure Code / Math / DSP](https://img.shields.io/badge/Zero_AI_Art%2FAudio-100%25_Math_%26_DSP-orange.svg)](#craft--verification)
[![Engines: Godot 4 + Unity 2D/URP](https://img.shields.io/badge/Engines-Godot_4_%7C_Unity_URP-blue.svg)](#included-engine-scripts)

> **Native itch.io Bundle (Save $10.45 / 51% Off — No Redirect):** Get **all 6 full CC0 packs together for $9.99** (regularly $20.44 separately) directly on itch.io: [https://itch.io/s/251082/complete-indie-retro-game-dev-6-pack-mega-bundle-cc0](https://itch.io/s/251082/complete-indie-retro-game-dev-6-pack-mega-bundle-cc0)

A clean, game-jam-ready **CC0 1.0 Public Domain** starter kit combining **4 matched retro asset pillars** — **30 pure-DSP SFX**, **4 hard-edge binary-alpha pixel VFX sheets**, **3 zero-click seamless 8-bit music loops**, and **5 mathematically seamless 4D-toroidal PSX/PBR materials** — plus drop-in **Godot 4** and **Unity** importer & audio-pool scripts.

**Zero generative AI art or audio. Zero stock samples. Commercial use OK with no credit required.**

<p align="center">
  <img src="https://img.itch.zone/aW1nLzM0OTA2OTc1LmdpZg==/original/WIyZcK.gif" alt="Retro UI and Combat SFX Animated Oscilloscopes" width="305" />
  <img src="https://img.itch.zone/aW1nLzM0OTAzNjY5LmdpZg==/original/EO8ymP.gif" alt="Pixel Combat VFX 64x64 Binary-Alpha Sprite Sheets" width="305" />
  <br />
  <img src="https://img.itch.zone/aW1nLzM0OTEzMjUxLmdpZg==/original/RpdMFI.gif" alt="4D Toroidal Seamless PSX and PBR Textures under Dynamic Light" width="305" />
  <img src="https://img.itch.zone/aW1nLzM0OTE2NTE0LmdpZg==/original/Iif05K.gif" alt="Chiptune Loop Studio Zero-Click 8-Bit Tracks" width="305" />
</p>

<p align="center">
  <strong><a href="https://itch.io/c/8748367/free-browser-dev-productivity-tools-zero-signup" target="_blank" rel="noopener">▶ Launch All Interactive Browser Demos Free on itch.io (Zero Signup)</a></strong>
  &nbsp;&middot;&nbsp;
  <a href="https://itch.io/s/251082/complete-indie-retro-game-dev-6-pack-mega-bundle-cc0" target="_blank" rel="noopener">Complete 6-Pack Mega Bundle ($9.99 — Save 51%)</a>
</p>

---

## Complete Free Starter Inventory (Ready to Clone or Download via Releases)

| Folder | Free CC0 Assets Included | Hard Technical Specs | Live Browser Tool / Full Pack |
| :--- | :--- | :--- | :--- |
| `sfx_30_starter/` | **30 Retro UI &amp; Combat SFX** (3 per category &times; 10 categories) | `44.1kHz 16-bit WAV` + `LibVorbis OGG` (60 files), `-1.20 dBFS` max peak, `0.00000` click-free fades | [Soundboard](https://p054007089.itch.io/retro-ui-combat-sfx-pack) &middot; [300 SFX ($2.99)](https://p054007089.itch.io/retro-ui-combat-sfx-pack) |
| `vfx_4_starter/` | **4 Pixel Combat VFX Sheets** (`01_fire_explosion`, `02_shockwave_ring`, `07_sword_arc_slash`, `13_lightning_bolt`) | `64&times;64` horizontal PNG strips, strict `{0, 255}` binary alpha (0 muddy fringes), Godot `.tres` + Unity JSON + Aseprite JSON | [VFX Player](https://p054007089.itch.io/pixel-combat-vfx-particles) &middot; [30 VFX ($2.49)](https://p054007089.itch.io/pixel-combat-vfx-particles) |
| `chiptune_3_starter/` | **3 Seamless 8-Bit BGM Loops** (`01_hero_title_anthem`, `05_sunny_village_stroll`, `13_crypt_of_shadows`) | `44.1kHz WAV` + `128kbps OGG` + `5-track SMF Type-1 MIDI` (9 files), `-1.00 dBFS`, `0.00000` circular seam diff | [Chiptune Studio](https://p054007089.itch.io/chiptune-loop-studio-25-tracks) &middot; [25 Tracks ($3.99)](https://p054007089.itch.io/chiptune-loop-studio-25-tracks) |
| `textures_5_starter/` | **5 Seamless PSX &amp; PBR Materials** (Dungeon Cobble, Sci-Fi Grate, Oak Planks, Pixel Grass, Molten Lava) | **50 PNG Maps** (5 channels: Albedo, OpenGL `+Y` Normal, Roughness, Height, AO &times; both `512px PBR` and `128px PSX`) | [WebGL2 Lab](https://p054007089.itch.io/seamless-psx-pbr-textures) &middot; [400 Maps ($2.99)](https://p054007089.itch.io/seamless-psx-pbr-textures) |

## Included Engine Scripts (Zero Fake `uid://` References)

- **Godot 4.x**:
  - `sfx_pool_player.gd` — 8-voice round-robin `AudioStreamPlayer` pool with `&plusmn;6%` organic pitch jitter.
  - `import_vfx_frames.gd` — `@tool EditorScript` to batch-slice `64&times;64` sheets into `SpriteFrames` `.tres`.
  - `create_pbr_materials.gd` — Auto-wires `StandardMaterial3D` (`TEXTURE_FILTER_NEAREST` for PSX `128px`, anisotropic mipmaps for PBR `512px`).
- **Unity 2D / URP**:
  - `SFXPoolPlayer.cs` — Round-robin `AudioSource` pool using `PlayOneShot`.
  - `ImportPixelVFX.cs` — `AssetPostprocessor` locking `FilterMode.Point`, `Uncompressed`, and `64&times;64` Multiple slicing.
  - `ImportPSXPBRTextures.cs` — Configures linear data maps and auto-converts `roughness.png` into URP `_MetallicGlossMap` Smoothness Alpha (`255 - r`).

## Need the Complete Indie Retro GameDev Arsenal?

Every single starter asset above is part of our matching 6-pack CC0 engineering suite — available individually or all together in one download:

- **[Complete Indie Retro Game Dev 6-Pack Mega Bundle ($9.99 on itch.io — Save $10.45 / 51%)](https://itch.io/s/251082/complete-indie-retro-game-dev-6-pack-mega-bundle-cc0)**:
  1. **Pixel 9-Slice &amp; Retro Game HUD Studio Pro** — 50 UI sets (10 themes &times; 5 components) + offline builder (`$5.99` alone)
  2. **2D Retro &amp; Combat Shaders Pack** — 20 pure-math shaders (40 Godot 4 + Unity URP 2D files) (`$5.99` alone)
  3. **Pixel Combat VFX &amp; Particle Sprite Sheets** — 30 animations (314 frames) + offline 6-palette studio (`$3.99` alone)
  4. **Retro &amp; Tactile UI + Combat SFX Pack** — 300 WAV + 300 OGG + offline soundboard (`$2.99` alone)
  5. **Seamless Procedural PSX &amp; PBR Texture Pack** — 40 materials / 400 PNG maps + offline WebGL2 lab (`$4.99` alone)
  6. **Chiptune Loop Studio + 25 Seamless Tracks** — 25 WAV + 25 OGG + 25 MIDI + offline loop studio (`$5.99` alone)

## Craft &amp; Verification

- **100% Deterministic Code, Math &amp; DSP**: Zero generative AI artwork, zero generative AI audio, zero scraped stock libraries. Every file passed automated binary-alpha, toroidal seam, DSP peak/seam, `ffprobe`, and Headless Chrome runtime checks.
- **Engine Disclosure**: Godot 4 and Unity helper scripts are written to Godot 4.x and Unity 2D / URP Lit specifications with zero hardcoded fake `uid://` strings. AI coding and documentation assistants were used during authoring.
- **License**: **CC0 1.0 Universal (Public Domain)**.
