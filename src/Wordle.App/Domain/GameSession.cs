namespace Wordle.App.Domain;

public class GameSession
{
    public GameSession(string answer, int maxAttempts, IReadOnlyList<string> dictionary)
    {
        if (maxAttempts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        }

        Answer = answer;
        MaxAttempts = maxAttempts;
        Status = GameStatus.InProgress;
        Dictionary = dictionary;
    }
    public string Answer { get; }
    public int MaxAttempts { get; }
    public int AttemptsUsed { get; private set; }
    public string? RevealedAnswer { get; private set; }
    public IReadOnlyList<string> Dictionary { get; }
    private readonly List<string> _attemptsHistory = [];
    public IReadOnlyList<string> AttemptsHistory => _attemptsHistory;
    

    public void ReceiveAttempt(string word)
    {
        if (Status == GameStatus.InProgress)
        {
            AttemptsUsed++;
            _attemptsHistory.Add(word);
        }
        else
        {
            throw new InvalidOperationException("Game has already been finished");
        }
    }
    public GameStatus Status { get; private set; }

    public void SetWinStatus()
    {
        if (Status == GameStatus.InProgress)
        {
            Status = GameStatus.Win;
        }
        else
        {
            throw new InvalidOperationException("Game has already been finished");
        }
    }

    public void SetLoseStatus()
    {
        if (Status == GameStatus.InProgress)
        {
            Status = GameStatus.Lose;
            RevealedAnswer = Answer;
        }
        else
        {
            throw new InvalidOperationException("Game has already been finished");
        }
    }
}