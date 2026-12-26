# Quest for the Lost Artifact

A Unity stylized-3D vertical slice for **Quest for the Lost Artifact**, an action-adventure game set on a mystical island.

## Run the prototype

1. Open this folder with **Unity 2022.3 LTS** or a compatible newer Unity version.
2. Allow Unity to generate any missing project settings or package lock files.
3. Open `Assets/Scenes/Main.unity`.
4. Enter Play Mode.

The island and all visual assets are generated at runtime from Unity primitives, so no external art files are required.

## Controls

- **WASD / arrow keys:** Move
- **Space:** Attack
- **E:** Interact with the ancient rune or ranger
- **R:** Restart the scene

## Vertical slice

1. Choose the Warrior, Mage, or Rogue. Each hero has different health, speed, damage, attack range, and attack cooldown.
2. Explore the small 3D island and defeat two island guardians.
3. Visit the ranger to accept and complete a side quest.
4. Visit the ancient rune and answer its riddle: **The more you take, the more you leave behind. What am I?**
5. Complete both the rune puzzle and side quest to reveal the artifact location.

## Project structure

- `Assets/Scripts/GameBootstrap.cs`: scene generation, interactions, quest flow, and UI
- `Assets/Scripts/PlayerCharacter.cs`: movement, camera follow, health, and combat
- `Assets/Scripts/EnemyCharacter.cs`: guardian chase and attack behavior
- `Assets/Scripts/RunePuzzle.cs`: riddle validation and solved state
- `Assets/Scripts/HeroDefinition.cs`: hero stats
- `Assets/Scripts/SideQuest.cs`: side-quest state transitions
- `Assets/Scenes/Main.unity`: bootstrap scene
- `Docs/VerticalSlice.md`: acceptance criteria and prototype scope

## Validation

The sandbox does not include Unity or a C# compiler. Static project checks are run before delivery; open the project in Unity to compile scripts and play-test the vertical slice.
