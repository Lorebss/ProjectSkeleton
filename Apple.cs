using TheAdventure.Models;

namespace TheAdventure;

public class Apple
{
    public SnakeSegment Position { get; private set; }
    private readonly Random _random = new();

    public Apple(int gridWidth, int gridHeight)
    {
        Position = new SnakeSegment(gridWidth / 2, gridHeight / 2);
    }

    public void Respawn(int gridWidth, int gridHeight, IReadOnlyList<SnakeSegment> snakeSegments)
    {
        SnakeSegment newPosition;
        do
        {
            newPosition = new SnakeSegment(
                _random.Next(0, gridWidth),
                _random.Next(0, gridHeight)
            );
        } while (snakeSegments.Any(s => s.X == newPosition.X && s.Y == newPosition.Y));

        Position = newPosition;
    }
}