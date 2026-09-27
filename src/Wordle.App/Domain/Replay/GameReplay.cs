namespace Wordle.App.Domain;

public class GameReplay
{
    public int Seed { get; }
    public string Answer { get;  }
    public DifficultyLevel Level { get; }
    public WordCategory Category { get; }
    public IReadOnlyList<string> Attempts { get; }

    public GameReplay(int seed, string answer, DifficultyLevel level, WordCategory category, IReadOnlyList<string> attempts)
    {
        Seed = seed;
        Answer = answer;
        Level = level;
        Category = category;
        Attempts = attempts;
    }
}