# Quest for the Lost Artifact — RPG Plan

## Vision

A stylized 3D action RPG where the player chooses a hero, explores a mystical island, completes quests, earns equipment and progression rewards, and defeats the Artifact Guardian to claim the legendary artifact.

## Player Fantasy

Become a capable island adventurer, not just a primitive moving through a prototype.

## Core Gameplay Loop

1. Choose Warrior, Mage, or Rogue.
2. Explore jungle, ruins, ranger camp, and mountain regions.
3. Fight guardians and bosses with basic attacks, specials, and dodging.
4. Open treasure chests and collect XP, gold, potions, and artifact clues.
5. Accept and complete main, side, and treasure quests.
6. Spend progression rewards and prepare for the boss.
7. Solve the rune puzzle and claim the artifact.

## Vertical Slice Scope

- One expanded island with four named regions.
- Three playable heroes with distinct stats and special abilities.
- Two guardian variants and one boss.
- Basic attacks, special abilities, stamina, dodging, and cooldowns.
- XP, levels, gold, potions, and artifact clues.
- Main, side, and treasure quest tracks.
- Three treasure chests and one rune puzzle.
- JSON save/load and a pause menu.
- Real CC0 3D models and textures with a reproducible conversion pipeline.
- HUD, quest tracker, character selection, pause menu, and end screens.
- Procedural sound effects for combat, pickups, and leveling up.

## Systems

### Character and Combat

- WASD or arrow-key movement.
- Space basic attack.
- Q hero special ability.
- Shift dodge with stamina cost and brief invulnerability.
- Enemy patrol, chase, attack, death, and boss behavior.
- Clear health, stamina, cooldown, and damage feedback.

### Progression and Inventory

- XP and leveling with increased maximum health.
- Gold rewards from enemies, chests, and quests.
- Potions that restore health and stamina.
- Artifact clues that track main-quest progress.
- Simple equipment bonuses for weapon and armor slots.

### Quests

- Main quest: awaken the rune and defeat the Artifact Guardian.
- Side quest: defeat both guardians and return to the ranger.
- Treasure quest: open all three chests.
- Quest tracker shows accepted and completed objectives.

### Save and Load

- Save hero, position, stats, inventory, enemies, chests, runes, and quests.
- F5 saves and F9 loads.
- Autosave on important progression events.

## Presentation and Quality Bar

- Real 3D models and textures rather than visible primitive placeholders.
- Consistent stylized art direction and readable materials.
- Clear UI hierarchy and responsive controls.
- Sound effects for attacks, pickups, quest completion, and leveling up.
- No compilation errors, missing textures, or broken scene references.
- A complete playable loop from character selection to artifact completion.

## Milestones

1. Clean project structure, reproducible asset pipeline, and playable core loop.
2. Advanced combat, AI, progression, inventory, quests, and save/load.
3. Presentation polish, audio, UI feedback, and accessibility.
4. Full validation and play-testing in Unity.

## Out of Scope for the Vertical Slice

- Multiplayer and online services.
- A full open world.
- Console builds and platform-specific packaging.
- Photorealistic assets.
