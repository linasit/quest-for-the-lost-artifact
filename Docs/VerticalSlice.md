# Advanced Prototype Acceptance Criteria

## Scope

- Unity 2022.3 LTS project.
- Stylized 3D visuals made from colorful primitives.
- One expanded island with jungle, ruins, ranger camp, and mountain boss arena.
- Three selectable heroes with distinct stats and special abilities.
- Two guardians and one boss with patrol, chase, and attack behavior.
- Stamina, dodging, basic attacks, special attacks, XP, levels, and gold.
- Main, side, and treasure quest tracks.
- Three treasure chests and one riddle puzzle.
- Pause menu and JSON save/load.

## Gameplay flow

1. Select Warrior, Mage, or Rogue.
2. Explore the island using WASD or arrow keys.
3. Use Space for basic attacks, Q for the hero special, Shift to dodge, and 1 to use a potion.
4. Defeat guardians to earn XP and gold.
5. Visit the blue ranger to accept and complete the side quest.
6. Open three treasure chests to complete the treasure quest.
7. Solve the ancient rune riddle with **Footsteps**.
8. Defeat the Artifact Guardian in the mountain ruins.
9. Complete the main quest after solving the rune and defeating the boss.
10. Use F5 or the pause menu to save, and F9 to load.

## Acceptance checks

- Each hero has the correct health, speed, damage, range, cooldown, and special ability.
- Dodging consumes stamina and prevents damage during invulnerability.
- Special abilities consume stamina and respect cooldowns.
- Guardians patrol when the player is far away and chase when nearby.
- The boss has more health, damage, and rewards than normal guardians.
- Enemy defeats award XP and gold.
- Potions restore health and stamina and are consumed from inventory.
- Weapon and armor tiers modify damage, maximum health, and damage reduction.
- Treasure chests award potions and artifact clues.
- The boss becomes enraged at half health.
- Combat, pickup, quest, and level-up sound effects play.
- Leveling up increases maximum health and restores health and stamina.
- The side quest cannot complete while a guardian remains active.
- The treasure quest completes after all three chests are opened.
- Incorrect riddle answers leave the puzzle unsolved.
- The main quest completes only after both the rune and boss are completed.
- Save/load restores hero stats, inventory, equipment, position, enemy states, chests, rune state, and quest states.
- R reloads the main scene and resets the prototype.

## Out of scope for this prototype

- External character models, animations, audio, and music.
- Online multiplayer and cloud saves.
- Console builds and platform-specific packaging.
- The full island and remaining end-game content.
