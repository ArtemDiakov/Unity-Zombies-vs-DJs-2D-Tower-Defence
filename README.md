# Unity Zombies vs DJs – 2D Tower Defence Game

A 2D Unity tower-defence-style game where zombies move across the play area, eat candies, and can be stopped by player-placed sound stages.

This project was developed for the CS32420 Computer Graphics and Games module at Aberystwyth University.

## Overview

Zombies vs DJs is a simple 2D game built in Unity using C#. Zombies spawn on the right side of the play area and move left. Candies distract nearby zombies, causing them to move towards and eat them. The player can place a limited number of sound stages, which play music for a short time and make nearby zombies dance until they die.

The project focuses on Unity 2D gameplay logic, state-based AI behaviour, collision handling, object spawning, sprite animation, UI updates and game reset logic.

## Features

- 2D Unity gameplay using sprites
- Zombie spawning and leftward movement
- Candy spawning and zombie attraction behaviour
- Candy eating behaviour with timed delay
- Player-placed sound stages
- Placement validation to prevent sound stages being placed outside the play area or too close to candies/stages
- Dance zone behaviour around active sound stages
- Zombies dance and die after exposure to music
- Zombies resume walking if music stops early
- UI counters for candies eaten, zombies remaining and sound stages remaining
- Game-over message
- Restart button
- Simple state-machine-driven zombie AI

## Technologies Used

- Unity 2D
- C#
- Unity 2D physics/triggers
- Unity UI
- VS Code

## Main Scripts

- `GameManager` – central game state, counters, restart and game-over handling
- `ZombieController` – zombie AI states, movement, candy interaction and dancing behaviour
- `ZombieSpawner` – zombie spawning setup
- `Candy` – candy state and consumption handling
- `CandySpawner` – candy placement at game start
- `SoundStage` – music timer, dance zone and animation logic
- `PlacementController` – mouse placement and placement validation
- `UIController` – UI display updates

## Gameplay

At the start of the game, zombies spawn on the right and candies are placed in the left half of the play area. Zombies move left unless they get close to a candy or an active sound stage.

If a zombie reaches a candy, it stops to eat it before continuing. If a zombie enters the range of a playing sound stage, it dances for a few seconds and then dies. The game ends when all zombies have either died or exited the play area.

## Assets

Third-party art assets were used from Kenney.nl, including zombie sprites, candy assets, UI elements and urban/sound-stage-style sprites. No third-party code assets or pre-made scripts were used.

## Running the Project

1. Clone the repository:

   ```bash
   git clone https://github.com/ArtemDiakov/Unity-Zombies-vs-DJs-2D-Tower-Defence.git

2. Open the project in Unity.

3. Let Unity regenerate the Library folder and project files.

4. Open the main scene from the Assets folder.

5. Press Play in the Unity Editor.

## Notes

This was a university game development project focused on Unity 2D, C#, gameplay programming, AI state behaviour, collision handling, spawning systems and UI integration.
