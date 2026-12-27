# Amit's Tiny 2.5D Adventures

A stylized low-poly **2.5D arcade platformer** built as a BTech Final Year Project using **Unity** and **C#**. Guide a cube adventurer across a sunny desert island, hop over obstacles, collect floating gold coins, and reach the end of the course.

## Screenshots

| Main Menu | Interactive Tutorial |
| :---: | :---: |
| ![Main Menu](screenshots/menu.png) | ![Tutorial](screenshots/tutorial.png) |

| Gameplay | Pause System |
| :---: | :---: |
| ![Gameplay](screenshots/gameplay.png) | ![Pause Menu](screenshots/pause.png) |

## Key Features
* **2.5D Movement & Platforming:** Smooth directional steering (`A` / `D`) paired with single-press hopping (`Spacebar`) across a 3D island path.
* **Interactive Onboarding:** Dedicated tutorial overlay displaying keybindings, gameplay goals, and visual preview cards.
* **Scoring & Progression:** Collectible coin arcs with real-time HUD score tracking and obstacle-dodging challenges.
* **Complete UI Flow:** Functional Main Menu (`Play`, `Exit`) and in-game Pause Menu (`Resume`, `Menu`, `Exit`).
* **Low-Poly Visuals:** Stylized desert-island environment featuring custom lighting, water, cacti, crates, and wooden structures.

## Controls
* **`A`** — Turn Left
* **`D`** — Turn Right
* **`Spacebar`** — Press once to Hop
* **`Esc` / `P`** — Pause Game

## Tech Stack
* **Game Engine:** Unity
* **Programming Language:** C#
* **Graphics & UI:** Post-Processing Stack, TextMesh Pro, Low-Poly 3D Assets

## How to Run

### Option 1: Play Directly on Windows (No Unity Required)
Visit the [v1.0 Releases Page](https://github.com/AMIT-0614/Amits-Tiny-2.5D-Adventures/releases/tag/v1.0) and choose either download:

* **Quick Launch (Standalone `.exe`):**
  1. Download **`TINY_ADVENTURE.exe`**.
  2. Double-click **`TINY_ADVENTURE.exe`** to launch the game immediately.
* **Full Package (`.zip` Archive):**
  1. Download **`TINY_ADVENTURE.zip`**.
  2. Right-click the downloaded `.zip` file, choose **Extract All...**, and open the extracted folder.
  3. Double-click **`TINYEASY.exe`** (listed as **`TINYEASY`**) to start playing *(keep `TINYEASY_Data`, `MonoBleedingEdge`, and `UnityPlayer.dll` in the same folder)*.

> **Tip:** If Windows Defender SmartScreen shows a security prompt on first launch, click **More info** and then **Run anyway**.

### Option 2: Open Source Code in Unity
1. Click the green **`<> Code`** button at the top of this repository and select **Download ZIP** (or clone the repo).
2. Extract the project folder and open it in **Unity Hub**.
3. Open the main scene inside `Assets/Scenes/` and press **Play** in the Unity Editor.
