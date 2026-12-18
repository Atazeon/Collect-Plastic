# Collect Plastic

A Unity arcade game in C# about cleaning up plastic, built for the GameDev.tv Community Jam. Collect plastic with the basket to score points, and keep your health up while enemies and the timer work against you.

## Gameplay

- Move with the arrow keys
- Collect plastic items with the basket to score points, timer pickups add time, and bombs take away health
- Health bar and timer track how the run is going
- Enemies spawn and follow paths across the screen
- Start, About, Game, and Game Over screens

## Built with

- Unity
- C#
- TextMesh Pro for UI text

## How the code is organized

Gameplay scripts live in `Assets/Scripts`:

- `Basket.cs` and `Paddle.cs` control the player
- `ItemSpawn.cs` spawns collectible plastic
- `EnemySpawner.cs`, `EnemyPathing.cs`, and `WaveConfig.cs` handle enemy waves and movement
- `Points.cs`, `HealthBar.cs`, and `Timer.cs` track score, health, and time
- `Boundaries.cs` keeps play inside the screen
- `GameOver.cs` and `SceneLoader.cs` handle game over and scene changes

Scenes are in `Assets/Scenes` (Start, About, Game, Game Over).

## Running it

On Windows, run `Collect Plastic.exe` in the repo root. To open the project instead, clone the repo, open it in Unity, and start from `Assets/Scenes/Start.unity`.

Play it on itch.io: https://ataxion.itch.io/collect-plastic

More of my games: https://ataxion.itch.io
