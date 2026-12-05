# By the Dust

## Project Overview

TBD

## Tech Stack

- **Game engine:** Unity 6 (Editor version `6000.0.85f2`)
- **Programming language:** C#
- **Editor:** Visual Studio Code (optional; Unity Editor is required to open and run the game)
- **Version control:** Git and GitHub

## Dependencies

Unity installs the project packages from `Packages/manifest.json` when the project is opened. You do not need Node.js, npm, or a separate package-install command.

| Unity package | Version |
| --- | --- |
| Input System | `1.20.0` |
| Timeline | `1.8.13` |
| Unity UI (UGUI) | `2.0.0` |
| Visual Scripting | `1.9.12` |
| Multiplayer Center | `1.0.0` |
| Unity Collaborate (Collab Proxy) | `2.13.6` |
| Development feature | `1.0.2` |

The project also uses Unity's built-in modules, which are included with the Unity Editor.

## Getting Started

### Option 1: Work locally with VS Code and Unity

1. Install [Unity Hub](https://unity.com/download) and [Visual Studio Code](https://code.visualstudio.com/).
2. In Unity Hub, install **Unity 6 `6000.0.85f2`**. Add any build-support modules you need, such as Windows, macOS, or Linux Build Support.
3. Clone this repository:

   ```bash
   git clone https://github.com/AgnesFau/by-the-dust.git
   ```

4. In Unity Hub, choose **Add > Add project from disk** and select the cloned `by-the-dust` folder. Open it with the matching Unity Editor version.
5. Wait for Unity to import the project and resolve its packages. The first import can take a few minutes.
6. To edit C# scripts, open the project folder in VS Code. For code completion, install Microsoft's **C# Dev Kit** extension and set VS Code as Unity's external script editor in **Edit > Preferences > External Tools** (on macOS, **Unity > Settings > External Tools**).
7. In Unity, open `Assets/Scenes/PrologueScene.unity` or `Assets/Scenes/MainMenuScene.unity`. Press the **Play** button to run the open scene.

### Option 2: Work in a GitHub Codespace

Note: Codespaces does not provide the Unity desktop editor or run the game.

1. Open this repository on GitHub and select **Code > Codespaces > Create codespace on main**.
2. Wait for the Codespace to finish setting up. Open the **Explorer** to browse the files, or open a `.cs` file under `Assets/Scripts` to edit it.
3. Use the **Source Control** panel to review, commit, and push your changes.
4. To open scenes, use Play mode, or build the game, install Unity Hub and Unity `6000.0.85f2` on a computer with a desktop environment. Clone or pull your Codespace changes there, then open the project folder in Unity Hub as described above.