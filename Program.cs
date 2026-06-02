using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure;
using TheAdventure.Models;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        unsafe
        {
            var window = sdl.CreateWindow(
                "Snake",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                GameLogic.GridWidth * GameRenderer.CellSize,
                GameLogic.GridHeight * GameRenderer.CellSize,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window == null)
            {
                throw new Exception("Failed to create window.");
            }

            using var gameRenderer = new GameRenderer(sdl, window);
            var gameLogic = new GameLogic(gameRenderer);

            var timer = new Stopwatch();
            bool quit = false;

            while (!quit)
            {
                while (sdl.PollEvent(ref ev) != 0)
                {
                    if (ev.Type == (uint)EventType.Quit)
                    {
                        quit = true;
                        break;
                    }

                    switch (ev.Type)
                    {
                        case (uint)EventType.Keydown:
                        {
                            switch ((KeyCode)ev.Key.Keysym.Scancode)
                            {
                                case KeyCode.Up:
                                case KeyCode.W:
                                    gameLogic.SetDirection(Direction.Up);
                                    break;
                                case KeyCode.Down:
                                case KeyCode.S:
                                    gameLogic.SetDirection(Direction.Down);
                                    break;
                                case KeyCode.Left:
                                case KeyCode.A:
                                    gameLogic.SetDirection(Direction.Left);
                                    break;
                                case KeyCode.Right:
                                case KeyCode.D:
                                    gameLogic.SetDirection(Direction.Right);
                                    break;
                                case KeyCode.R:
                                    gameLogic.Restart();
                                    break;
                                case KeyCode.Escape:
                                    quit = true;
                                    break;
                            }
                            break;
                        }
                    }
                }

                var elapsed = timer.Elapsed;
                timer.Restart();

                gameLogic.Update(elapsed.TotalMilliseconds);
                gameLogic.RenderFrame();

                var title = gameLogic.State switch
                {
                    GameState.GameOver => $"Snake | GAME OVER! Scor: {gameLogic.CurrentScore} | Best: {gameLogic.BestScore ?? 0} | R = restart",
                    GameState.Won => $"Snake | AI CASTIGAT! Scor: {gameLogic.CurrentScore} | R = restart",
                    _ => $"Snake | Scor: {gameLogic.CurrentScore} | Best: {gameLogic.BestScore ?? 0}"
                };
                sdl.SetWindowTitle(window, title);

                System.Threading.Thread.Sleep(13);
            }

            sdl.DestroyWindow(window);
        }

        sdl.Quit();
    }
}