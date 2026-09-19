using Wordle.App.Data;
using Wordle.App.Domain;

namespace Wordle.App.Services;

public static class WordleGame
{
    public static GameSession StartGame(int seed, int maxAttempts = 6)
    {
        var words = WordleDictionary.Words;
        var random = new Random(seed);
        var index = random.Next(words.Count);
        var answer = words[index];
        
        return new GameSession(answer, maxAttempts);
    }
}