# Vertical Slice Acceptance Criteria

## Scope

- Unity 2022.3 LTS project.
- Stylized 3D visuals made from colorful primitives.
- One small island region with a path, trees, rocks, mountains, and ruin pillars.
- Three selectable heroes with distinct stats.
- Two guardians with chase and attack behavior.
- One riddle puzzle and one side quest.
- Immediate-mode UI for character selection, HUD, riddle choices, and restart.

## Gameplay flow

1. The player selects Warrior, Mage, or Rogue.
2. The player moves around the island and attacks guardians with Space.
3. The player presses E near the blue ranger to accept the side quest.
4. The player defeats both guardians and returns to the ranger to complete the quest.
5. The player presses E near the purple ancient rune and selects **Footsteps** as the answer.
6. Completing both objectives reveals the artifact location and shows the completion panel.

## Acceptance checks

- Each hero selection creates the correct health, movement speed, damage, range, and cooldown values.
- Player movement stays within the island bounds.
- Guardians chase a nearby player, deal damage, and deactivate when defeated.
- The ranger quest cannot complete while a guardian remains active.
- Incorrect riddle answers leave the puzzle unsolved.
- The correct riddle answer solves the puzzle.
- The completion panel appears only after both the puzzle and side quest are complete.
- R reloads the main scene and resets the vertical slice.

## Out of scope for this slice

- External character models, animations, audio, and music.
- Save systems and persistent progression.
- Console builds and platform-specific packaging.
- The full island, artifact sanctum, and remaining quest content.
