<div align="center">

# 🎈 Balloon Adventure

**An interactive 2D OpenGL scene of hot air balloons, built from scratch with C# and OpenTK.**

![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![OpenGL](https://img.shields.io/badge/OpenGL-3.3_Core-5586A4?logo=opengl&logoColor=white)
![OpenTK](https://img.shields.io/badge/OpenTK-4.8.2-blue)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey)

Computer Graphics course project · Minia University, Faculty of Computers and Information · 2026-2027

</div>

---

## 📖 Table of Contents

- [Overview](#-overview)
- [Screenshots](#-screenshots)
- [Features](#-features)
- [Controls](#-controls)
- [Getting Started](#-getting-started)
- [How It Works](#-how-it-works)
- [Computer Graphics Concepts](#-computer-graphics-concepts)
- [Project Structure](#-project-structure)
- [Troubleshooting](#-troubleshooting)
- [Team](#-team)
- [References](#-references)

---

## 🌤 Overview

Balloon Adventure simulates a colourful sky where hot air balloons float over green hills, trees, flowers, clouds and birds. Everything on screen is built from vertices, primitives and shaders: **no game engine, no sprites, no image files.**

The user flies one balloon, changes the wind, switches between day and night, mirrors the whole scene, and launches fireworks made of animated particles.

## 🖼 Screenshots

> Replace these with real screenshots. Create a `screenshots/` folder in the repository, upload the images, and keep the file names below.

| Day | Night (`N`) |
|:---:|:---:|
| ![Day scene](screenshots/day.png) | ![Night scene](screenshots/night.png) |

| Fireworks (`Space`) | Mirror (`M`) |
|:---:|:---:|
| ![Fireworks](screenshots/fireworks.png) | ![Mirror](screenshots/mirror.png) |

## ✨ Features

| | Feature | Details |
|---|---|---|
| 🎈 | **Controllable balloon** | Move, resize and fly the large red balloon |
| 🌬 | **Wind system** | Direction and strength move balloons, clouds and birds |
| 🎨 | **Colour change** | Six-colour palette applied to all balloons at once |
| 🪞 | **Reflection** | The whole scene is mirrored around the vertical axis |
| 🌳 | **Swaying trees** | Shearing driven by time and wind strength |
| 🌙 | **Day / night mode** | Creative feature: darker lighting, stars and a moon |
| 🎆 | **Fireworks** | Bonus: particle system with gravity and fade-out |
| ⏱ | **Delta Time** | Same speed on slow and fast computers |

**Scene objects:** 4 balloons, 3 clouds, 3 birds, hills, trees and flowers. Balloons (15-50 units/s), clouds (8-20) and birds (60-85) all move at different speeds.

## 🎮 Controls

| Key | Action |
|---|---|
| `↑` `↓` `←` `→` | Move the main (red) balloon |
| `Z` / `X` | Enlarge / shrink the main balloon |
| `A` / `D` | Wind to the left / right |
| `W` / `S` | Wind faster / slower |
| `C` | Change balloon colours |
| `N` | Toggle day / night |
| `M` | Mirror the scene (reflection) |
| `Space` | Fireworks above the main balloon |
| `Left click` | Fireworks at the cursor |
| `R` | Reset the scene |
| `Esc` | Exit |

> Click inside the window first so it receives keyboard input.

## 🚀 Getting Started

### Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A graphics card and driver that support **OpenGL 3.3**
- Visual Studio 2022 (optional)
- Internet connection on the first build (to download the OpenTK package)

### Run from the command line

```bash
git clone https://github.com/saraarnest333/BalloonAdventure.git
cd BalloonAdventure
dotnet run
```

### Run from Visual Studio 2022

1. Clone or extract the project to a **permanent folder** (not directly from inside a `.zip`).
2. Open `BalloonAdventure.csproj`.
3. Press **F5**.

## ⚙️ How It Works

The program follows the standard real-time loop of an OpenTK `GameWindow`.

```mermaid
flowchart LR
    I[Keyboard / Mouse] --> G[Game<br/>OnUpdateFrame]
    G -->|dt, wind| O[Balloon · Cloud · Bird<br/>Landscape · Fireworks]
    O -->|Update| O
    G --> R[Game<br/>OnRenderFrame]
    O -->|Draw| RN[Renderer<br/>VAO / VBO + shaders]
    R --> RN
    RN --> GPU[(GPU · OpenGL 3.3)]
    GPU --> W[Window]
```

1. **`OnUpdateFrame`**: reads input, computes `dt` (Delta Time), and updates every object.
2. **`OnRenderFrame`**: clears the screen and draws the sky, clouds, landscape, birds, balloons and fireworks, in that order.
3. **`Renderer`**: the only class that talks to OpenGL. Every object calls `Draw(primitive, points, colors, modelMatrix)`.

### Classes

| Class | Responsibility |
|---|---|
| `Program` | Entry point. Creates the window (OpenGL 3.3 core) |
| `Game` | Input, update loop, render loop, owns all objects |
| `Renderer` | Shaders, vertex buffer, `Line`, `Circle`, `Ellipse` helper functions |
| `Balloon` | Position, scale, speed, colour. Draws itself with scale → rotation → translation |
| `Cloud`, `Bird` | Moving objects with their own speed |
| `Landscape` | Hills, trees (shearing) and flowers |
| `Fireworks` | Particle system: spawn, gravity, fade, remove |

## 🧮 Computer Graphics Concepts

| Concept | Where it is used |
|---|---|
| **Primitives** (Points, Lines, Line Loop, Line Strip, Triangles, Triangle Fan) | Stars and sparks, ropes, balloon outline, bird wings, baskets and trunks, ellipses and sky |
| **Line / circle / ellipse functions** | `Renderer.Line`, `Circle`, `Ellipse`, `EllipseOutline` |
| **Vertex colours and shaders** | Gradients on sky, balloons, hills; `uLight` for night mode |
| **Translation** | Balloon, cloud and bird movement; arrow keys |
| **Rotation** | Balloons rock gently using `CreateRotationZ(sin(t) * 0.08)` |
| **Scaling** | Balloon sizes; `Z` / `X` keys |
| **Reflection** | Press `M`: `Scale(-1, 1, 1)` then `Translate(width, 0, 0)` on the projection |
| **Shearing** | Swaying trees: `x' = x + shear · y` through matrix element `M21` |
| **Delta Time** | All movement is multiplied by `dt` |
| **Orthographic projection** | 800 × 600 world, origin at the bottom-left |
| **Particle system** | Fireworks: 150 particles per burst, gravity of 60 units/s², 1.6 s lifetime |

## 📁 Project Structure

```
BalloonAdventure/
├── BalloonAdventure.csproj   # .NET 8 project, OpenTK 4.8.2 reference
├── Program.cs                # All source code (classes listed above)
├── README.md                 # This file
├── .gitignore                # Excludes bin/ and obj/
└── screenshots/              # Images used in this README
```

## 🛠 Troubleshooting

| Problem | Solution |
|---|---|
| *Could not find file ... .csproj* | The project was opened from inside a `.zip`. **Extract it first**, then open the extracted folder |
| *The process cannot access the file ... BalloonAdventure.exe* | The game is still running. Close its window or press **Shift + F5**, then run again |
| *Unable to load the service index for source nuget.org* | No internet connection. Connect and rebuild so OpenTK can be restored |
| Black window or a shader error at start-up | Update the graphics driver. OpenGL 3.3 is required |
| Keys do nothing | Click inside the game window once to give it focus |
| Warnings *Non-nullable field ...* | They are only warnings. Declare the fields as `= null!;` to hide them |

## 👥 Team

| Name | GitHub | Contribution |
|---|---|---|
| Sara Arnest Ebrahim | [@saraarnest333](https://github.com/saraarnest333) | _what she implemented_ |
| Marolika Medhat | _@username_ | _what she implemented_ |
| Joyce Boles | _@username_ | _what she implemented_ |
| Elaria Essac | _@username_ | _what she implemented_ |

**Supervisor:** Dr Rehab Emad El-Din · **Teaching Assistant:** Dr Marco Edwer

## 📚 References

1. OpenTK Team, "Learn OpenTK," https://opentk.net/learn/
2. OpenTK Team, "LearnOpenTK," GitHub, https://github.com/opentk/LearnOpenTK
3. OpenTK Team, "OpenTK 4.8.2," NuGet Gallery, https://www.nuget.org/packages/OpenTK/4.8.2
