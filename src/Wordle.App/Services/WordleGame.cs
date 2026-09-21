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

        return new GameSession(answer, maxAttempts);
    }
}