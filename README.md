2D Scavenger Roguelike

A turn-based 2D roguelike on a grid, made in Unity with C#. Work in progress.


<img width="479" height="477" alt="image" src="https://github.com/user-attachments/assets/6ea3c32d-2932-4ec9-a859-03814d058d11" />

Gameplay

The player moves around a grid one step per turn. After the player moves, every enemy takes its turn.

- Food restores the player's food supply.
- Weeds block the way. Hit them several times to break them; their sprite changes when they are damaged.
- Enemies (zombies) move in a random direction each turn.

Enemies, food and weeds are placed randomly on free cells when the level starts.

Controls

Key	Action
W A S D	Move / interact with the object in that direction

Features

- Turn system that runs the player's and enemies' turns in a coroutine loop
- Logical grid (game state) kept separate from the visual grid (sprites)
- Interactable objects through a common IInteractable interface
- Random placement of enemies and objects on free cells
- Pixel-perfect camera fitted to the grid
- Idle and attack animations for the player and zombies
- New Input System
- Project structure

Each game system has its own manager (grid, characters, world objects, turns, input, enemy AI, camera). Managers talk to each other through interfaces, and GameManager initializes them in one place and starts the game.

Assets/_Scripts
├── Managers        # GameManager, GridManager, TurnManager, InputManager, BotAiManager, ...
├── Grid            # LogicalGrid, VisualGrid, ObjectMover, grid interfaces
├── Characters      # Player, Enemy
├── WorldObjects    # Food, Weed, Exit, IInteractable
└── Containers      # spawning of enemies and world objects
Roadmap
[ ] Player attack and enemy attacks
[ ] Food counter UI and game over
[ ] Moving to the next level through the exit
[ ] Smarter enemy movement (towards the player)
How to run
Open the project in Unity 6000.5.9f1.
Open Assets/Scenes/SampleScene.unity.
Press Play.
Credits

Sprites: Scavengers sprite sheet from Unity's 2D Roguelike tutorial.
