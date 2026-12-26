# Quest for the Lost Artifact

An advanced Unity stylized-3D action-adventure prototype set on a mystical island.

## Run the prototype

1. Open this folder with **Unity 2022.3 LTS** or a compatible newer Unity version.
2. Open `Assets/Scenes/Main.unity`.
3. Enter Play Mode.

The island uses CC0 Kenney models and textures included in `Assets/Resources`. A runtime loader builds the meshes and materials when Play Mode starts. Unity will generate individual import settings and `.meta` files for these assets on first open.

## Controls

- **WASD / arrow keys:** Move
- **Space:** Basic attack
- **Q:** Hero special ability
- **Shift:** Dodge with brief invulnerability
- **E:** Interact with runes, rangers, and treasure chests
- **1:** Use a potion
- **Esc:** Pause menu
- **F5:** Save game
- **F9:** Load game
- **R:** Restart the scene

## Advanced prototype features

- Three heroes with distinct stats, attacks, and special abilities
- Stamina, dodge invulnerability, attack cooldowns, and special cooldowns
- Guardian patrol/chase AI and a stronger Artifact Guardian boss
- XP, levels, increased maximum health, gold, potions, equipment tiers, and artifact clues
- Boss enrage behavior at half health
- Procedural sound effects for combat, pickups, quests, and leveling up
- Main, side, and treasure quest tracks
- Three collectible treasure chests
- Ancient rune riddle and artifact completion objective
- Expanded island with jungle, ruins, ranger camp, and mountain boss arena
- Pause menu with save, load, and restart
- JSON save/load for hero stats, position, enemies, chests, runes, and quests

## Save data

Saves are stored as `quest_advanced_save.json` in Unity's `Application.persistentDataPath`. Use **F5** to save and **F9** to load. Saves include hero stats, inventory, equipment, position, enemies, chests, runes, and quests. Loading a save created with a different hero requires restarting the scene first.

## Project structure

- `Assets/Scripts/GameBootstrap.cs`: world generation, interactions, quest flow, UI, and save/load coordination
- `Assets/Scripts/PlayerCharacter.cs`: movement, combat, stamina, dodge, specials, progression, and restoration
- `Assets/Scripts/EnemyCharacter.cs`: guardian and boss AI, rewards, and restoration
- `Assets/Scripts/QuestSystem.cs`: main, side, and treasure quest states
- `Assets/Scripts/RunePuzzle.cs`: riddle validation and solved state
- `Assets/Scripts/HeroDefinition.cs`: hero stats and ability definitions
- `Assets/Scripts/GameSaveData.cs`: save data model and JSON persistence
- `Assets/Scripts/ModelAssetLoader.cs`: runtime mesh and texture loading for CC0 models
- `Assets/Scripts/SoundManager.cs`: procedural sound effects
- `Assets/Resources`: CC0 Kenney models and textures
- `LICENSES.md`: asset license and source information
- `Assets/Scenes/Main.unity`: bootstrap scene
- `Docs/VerticalSlice.md`: advanced prototype acceptance criteria

## Validation

C# scripts are checked with a local syntax parser and static project validation. Unity play-testing is still required to verify runtime behavior.
