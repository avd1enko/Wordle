namespace Wordle.App.Domain;

public class GameSession
{
    public GameSession(string answer, int maxAttempts, IReadOnlyList<string> dictionary)
    {
        if (maxAttempts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        }

        if (answer == null || answer.Length != 5)
        {
            throw new ArgumentException("Answer must contain exactly 5 letters", nameof(answer));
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
    public GameStatus Status { get; private set; }


    public void ReceiveAttempt(string word)
    {
        if (Status == GameStatus.InProgress)
        {
            AttemptsUsed++;
            _attemptsHistory.Add(word);
            if (word == Answer)
            {
                Status = GameStatus.Win;
            }
            else if (word != Answer && AttemptsUsed >= MaxAttempts)
            {
                Status = GameStatus.Lose;
                RevealedAnswer = Answer;
            }
        }
        else
        {
            throw new InvalidOperationException("Game has already been finished");
        }
    }
}
