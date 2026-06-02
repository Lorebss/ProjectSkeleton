using Silk.NET.SDL;
using TheAdventure.Models;
using System.Linq;

namespace TheAdventure;

public unsafe class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private Renderer* _renderer;
    private bool _disposed = false;

    public const int CellSize = 20;

    public GameRenderer(Sdl sdl, Window* window)
    {
        _sdl = sdl;
        _renderer = (Renderer*)_sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
        _sdl.RenderSetVSync(_renderer, 1);
    }

    public void Clear()
    {
        _sdl.SetRenderDrawColor(_renderer, 15, 15, 25, 255);
        _sdl.RenderClear(_renderer);
    }

    public void Present()
    {
        _sdl.RenderPresent(_renderer);
    }

    private void FillRect(int x, int y, int w, int h)
    {
        for (int row = y; row < y + h; row++)
        {
            _sdl.RenderDrawLine(_renderer, x, row, x + w - 1, row);
        }
    }

    public void DrawSnake(IReadOnlyList<SnakeSegment> segments)
    {
        foreach (var (segment, index) in segments.Select((s, i) => (s, i)))
        {
            if (index == 0)
            {
                _sdl.SetRenderDrawColor(_renderer, 255, 220, 0, 255);
            }
            else if (index % 2 == 0)
            {
                _sdl.SetRenderDrawColor(_renderer, 0, 180, 80, 255);
            }
            else
            {
                _sdl.SetRenderDrawColor(_renderer, 0, 210, 100, 255);
            }

            FillRect(
                segment.X * CellSize + 1,
                segment.Y * CellSize + 1,
                CellSize - 2,
                CellSize - 2
            );
        }
    }

    public void DrawApple(SnakeSegment position)
    {
        _sdl.SetRenderDrawColor(_renderer, 255, 50, 50, 255);
        FillRect(
            position.X * CellSize + 2,
            position.Y * CellSize + 2,
            CellSize - 4,
            CellSize - 4
        );

        _sdl.SetRenderDrawColor(_renderer, 255, 200, 200, 255);
        FillRect(
            position.X * CellSize + 4,
            position.Y * CellSize + 4,
            4,
            4
        );
    }

    public void DrawGrid(int gridWidth, int gridHeight)
    {
        _sdl.SetRenderDrawColor(_renderer, 25, 25, 40, 255);
        for (int x = 0; x <= gridWidth; x++)
        {
            _sdl.RenderDrawLine(_renderer, x * CellSize, 0, x * CellSize, gridHeight * CellSize);
        }
        for (int y = 0; y <= gridHeight; y++)
        {
            _sdl.RenderDrawLine(_renderer, 0, y * CellSize, gridWidth * CellSize, y * CellSize);
        }
    }

    public void DrawBorder(int gridWidth, int gridHeight)
    {
        _sdl.SetRenderDrawColor(_renderer, 100, 100, 255, 255);
        _sdl.RenderDrawLine(_renderer, 0, 0, gridWidth * CellSize, 0);
        _sdl.RenderDrawLine(_renderer, 0, gridHeight * CellSize - 1, gridWidth * CellSize, gridHeight * CellSize - 1);
        _sdl.RenderDrawLine(_renderer, 0, 0, 0, gridHeight * CellSize);
        _sdl.RenderDrawLine(_renderer, gridWidth * CellSize - 1, 0, gridWidth * CellSize - 1, gridHeight * CellSize);
    }

    public void DrawGameOver(int gridWidth, int gridHeight)
    {
        _sdl.SetRenderDrawColor(_renderer, 180, 0, 0, 120);
        FillRect(0, 0, gridWidth * CellSize, gridHeight * CellSize);

        int cx = gridWidth * CellSize / 2 - 80;
        int cy = gridHeight * CellSize / 2 - 30;
        _sdl.SetRenderDrawColor(_renderer, 50, 0, 0, 255);
        FillRect(cx, cy, 160, 60);

        _sdl.SetRenderDrawColor(_renderer, 255, 50, 50, 255);
        for (int i = 0; i < 3; i++)
        {
            _sdl.RenderDrawLine(_renderer, cx + i, cy + i, cx + 160 - i, cy + i);
            _sdl.RenderDrawLine(_renderer, cx + i, cy + 60 - i, cx + 160 - i, cy + 60 - i);
            _sdl.RenderDrawLine(_renderer, cx + i, cy + i, cx + i, cy + 60 - i);
            _sdl.RenderDrawLine(_renderer, cx + 160 - i, cy + i, cx + 160 - i, cy + 60 - i);
        }
    }

    public void DrawWon(int gridWidth, int gridHeight)
    {
        _sdl.SetRenderDrawColor(_renderer, 0, 180, 0, 120);
        FillRect(0, 0, gridWidth * CellSize, gridHeight * CellSize);

        int cx = gridWidth * CellSize / 2 - 80;
        int cy = gridHeight * CellSize / 2 - 30;
        _sdl.SetRenderDrawColor(_renderer, 0, 50, 0, 255);
        FillRect(cx, cy, 160, 60);

        _sdl.SetRenderDrawColor(_renderer, 50, 255, 50, 255);
        for (int i = 0; i < 3; i++)
        {
            _sdl.RenderDrawLine(_renderer, cx + i, cy + i, cx + 160 - i, cy + i);
            _sdl.RenderDrawLine(_renderer, cx + i, cy + 60 - i, cx + 160 - i, cy + 60 - i);
            _sdl.RenderDrawLine(_renderer, cx + i, cy + i, cx + i, cy + 60 - i);
            _sdl.RenderDrawLine(_renderer, cx + 160 - i, cy + i, cx + 160 - i, cy + 60 - i);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _sdl.DestroyRenderer(_renderer);
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}