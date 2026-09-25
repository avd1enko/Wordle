using Wordle.App.Domain;

namespace Wordle.App.Services;

public static class WordleGame
{
    public static GameSession StartGame(IReadOnlyList<string> dictionary, int maxAttempts, int seed)
    {
        if (dictionary.Count < 50)
        {
            throw new ArgumentException("Dictionary does not meet the minimum size of 50 words", nameof(dictionary));
        }

        if (dictionary.Any(word => word.Length != 5))
        {
            throw new ArgumentException("All words in dictionary must be exactly 5 symbols", nameof(dictionary));
        }

        var random = new Random(seed);
        var index = random.Next(dictionary.Count);
        var answer = dictionary[index];

        return new GameSession(answer, maxAttempts, dictionary);
    }

    public static GuessResult ApplyGuess(GameSession session, string guess)
    {
        if (session.Status != GameStatus.InProgress)
        {
            throw new InvalidOperationException("Game must be in progress");
        }
        
        guess = guess.ToLower();
        var answer = session.Answer.ToLower();
        
        if (!guess.All(char.IsLetter) || guess.Length != 5){
            throw new ArgumentException("Guess must contain exactly 5 letters");
        }

        if (!session.Dictionary.Contains(guess, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Guess must be in dictionary");
        }

        session.ReceiveAttempt(guess);

        if (String.Equals(guess, answer))
        {
            session.SetWinStatus();
        }
        
        else if (session.AttemptsUsed >= session.MaxAttempts)
        {
            session.SetLoseStatus();
        }


        var result = CheckGuess.Check(guess, answer);
        return result;
    }
}