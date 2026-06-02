using System.Text.Json;
using TheAdventure.Models;

namespace TheAdventure;

public class ScoreManager : IDisposable
{
    private readonly string _filePath;
    private bool _disposed = false;
    public int CurrentScore { get; private set; }
    public HighScore? BestScore { get; private set; }

    public ScoreManager(string filePath = "highscore.json")
    {
        _filePath = filePath;
        LoadHighScore();
    }

    public void AddPoint()
    {
        CurrentScore++;
    }

    public void Reset()
    {
        CurrentScore = 0;
    }

    private void LoadHighScore()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                BestScore = JsonSerializer.Deserialize<HighScore>(json);
            }
        }
        catch (Exception)
        {
            BestScore = null;
        }
    }

    public void SaveHighScore()
    {
        if (BestScore == null || CurrentScore > BestScore.Score)
        {
            BestScore = new HighScore(CurrentScore, DateTime.Now);
            var json = JsonSerializer.Serialize(BestScore);
            File.WriteAllText(_filePath, json);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            SaveHighScore();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}