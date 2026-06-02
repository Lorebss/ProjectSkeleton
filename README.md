# Snake Game

A classic Snake game built with C# and .NET 10, using SDL2 via Silk.NET for rendering.

## Description

The player controls a snake that moves around a 40x40 grid. The goal is to eat as many apples as possible without hitting the walls or the snake's own body. Each apple eaten makes the snake grow longer. The high score is saved between runs.

## Controls

- **WASD** or **Arrow Keys** — move the snake
- **R** — restart after game over
- **Escape** — quit the game

## Build & Run

```bash
dotnet run
```

Requires .NET 10 LTS. No additional setup needed.

## Features

- Classic Snake gameplay with smooth movement
- High score persisted to disk between runs (JSON)
- Game Over and Win screens
- Score displayed in the window title
- Colorful grid with alternating snake body colors
