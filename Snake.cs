using TheAdventure.Models;

namespace TheAdventure;

public class Snake
{
    private readonly List<SnakeSegment> _segments;
    private Direction _direction;
    private Direction _nextDirection;

    public IReadOnlyList<SnakeSegment> Segments => _segments;
    public Direction Direction => _direction;
    public bool IsDead { get; private set; }
    public int Length => _segments.Count;

    public SnakeSegment Head => _segments[0];

    public Snake(int startX, int startY)
    {
        _segments = new List<SnakeSegment>
        {
            new SnakeSegment(startX, startY),
            new SnakeSegment(startX - 1, startY),
            new SnakeSegment(startX - 2, startY)
        };
        _direction = Direction.Right;
        _nextDirection = Direction.Right;
    }

    public void SetDirection(Direction newDirection)
    {
        var isOpposite = (_direction == Direction.Up && newDirection == Direction.Down) ||
                         (_direction == Direction.Down && newDirection == Direction.Up) ||
                         (_direction == Direction.Left && newDirection == Direction.Right) ||
                         (_direction == Direction.Right && newDirection == Direction.Left);

        if (!isOpposite)
        {
            _nextDirection = newDirection;
        }
    }

    public bool Move(bool grow)
    {
        _direction = _nextDirection;

        var head = Head;
        var newHead = _direction switch
        {
            Direction.Up    => new SnakeSegment(head.X, head.Y - 1),
            Direction.Down  => new SnakeSegment(head.X, head.Y + 1),
            Direction.Left  => new SnakeSegment(head.X - 1, head.Y),
            Direction.Right => new SnakeSegment(head.X + 1, head.Y),
            _               => throw new InvalidOperationException("Unknown direction")
        };

        if (_segments.Any(s => s.X == newHead.X && s.Y == newHead.Y))
        {
            IsDead = true;
            return false;
        }

        _segments.Insert(0, newHead);

        if (!grow)
        {
            _segments.RemoveAt(_segments.Count - 1);
        }

        return true;
    }

    public bool CheckWallCollision(int gridWidth, int gridHeight)
    {
        var head = Head;
        if (head.X < 0 || head.X >= gridWidth || head.Y < 0 || head.Y >= gridHeight)
        {
            IsDead = true;
            return true;
        }
        return false;
    }
}
