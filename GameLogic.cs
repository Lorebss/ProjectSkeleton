using TheAdventure.Models;
using System.Linq;

namespace TheAdventure;

public class GameLogic
{
    private readonly GameRenderer _renderer;
    private readonly ScoreManager _scoreManager;
    private Snake _snake;
    private Apple _apple;
    private GameState _state;

    public const int GridWidth = 40;
    public const int GridHeight = 40;

    private double _moveTimer = 0;
    private const double MoveInterval = 150;

    public GameState State => _state;
    public int CurrentScore => _scoreManager.CurrentScore;
    public int? BestScore => _scoreManager.BestScore?.Score;

    public GameLogic(GameRenderer renderer)
    {
        _renderer = renderer;
        _scoreManager = new ScoreManager();
        _snake = new Snake(GridWidth / 2, GridHeight / 2);
        _apple = new Apple(GridWidth, GridHeight);
        _state = GameState.Playing;
    }

    public void SetDirection(Direction direction)
    {
        if (_state == GameState.Playing)
        {
            _snake.SetDirection(direction);
        }
    }

    public void Restart()
    {
        _scoreManager.SaveHighScore();
        _scoreManager.Reset();
        _snake = new Snake(GridWidth / 2, GridHeight / 2);
        _apple = new Apple(GridWidth, GridHeight);
        _state = GameState.Playing;
        _moveTimer = 0;
    }

    public void Update(double elapsedMs)
    {
        if (_state != GameState.Playing) return;

        _moveTimer += elapsedMs;
        if (_moveTimer < MoveInterval) return;
        _moveTimer = 0;

        var nextHead = GetNextHead();
        bool grow = nextHead.X == _apple.Position.X && nextHead.Y == _apple.Position.Y;

        bool alive = _snake.Move(grow);

        if (!alive || _snake.CheckWallCollision(GridWidth, GridHeight))
        {
            _state = GameState.GameOver;
            _scoreManager.SaveHighScore();
            return;
        }

        if (grow)
        {
            _scoreManager.AddPoint();
            _apple.Respawn(GridWidth, GridHeight, _snake.Segments);

            if (_snake.Length >= GridWidth * GridHeight)
            {
                _state = GameState.Won;
                _scoreManager.SaveHighScore();
            }
        }
    }

    private SnakeSegment GetNextHead()
    {
        var head = _snake.Head;
        return _snake.Direction switch
        {
            Direction.Up    => new SnakeSegment(head.X, head.Y - 1),
            Direction.Down  => new SnakeSegment(head.X, head.Y + 1),
            Direction.Left  => new SnakeSegment(head.X - 1, head.Y),
            Direction.Right => new SnakeSegment(head.X + 1, head.Y),
            _               => throw new InvalidOperationException("Unknown direction")
        };
    }

    public void RenderFrame()
    {
        _renderer.Clear();
        _renderer.DrawGrid(GridWidth, GridHeight);
        _renderer.DrawSnake(_snake.Segments);
        _renderer.DrawApple(_apple.Position);
        _renderer.DrawBorder(GridWidth, GridHeight);

        if (_state == GameState.GameOver)
        {
            _renderer.DrawGameOver(GridWidth, GridHeight);
        }
        else if (_state == GameState.Won)
        {
            _renderer.DrawWon(GridWidth, GridHeight);
        }

        _renderer.Present();
    }
}