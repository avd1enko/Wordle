using Wordle.App.Data;
using Wordle.App.Services;

namespace Wordle.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: одинаковый seed обязан давать одинаковое загаданное слово.</summary>
public class SeedTest
{
    [Fact(
        DisplayName = "Одинаковый seed даёт одинаковое загаданное слово")]
    public void SameSeedProducesSameAnswer()
    {
        int seed = 8;
        var dictionary = WordleDictionary.Words;

        var firstSession = WordleGame.StartGame(dictionary, 6, seed);
        var secondSession = WordleGame.StartGame(dictionary, 6, seed);

        Assert.Equal(firstSession.Answer, secondSession.Answer);
    }

    [Fact(
        DisplayName = "Разные seed'ы дают разные слова хотя бы иногда")]
    public void DifferentSeedsProduceDifferentAnswers()
    {
        var dictionary = WordleDictionary.Words;

        var firstSession = WordleGame.StartGame(dictionary, 6, 0);
        for (int i = 1; i < 100; i++)
        {
            var secondSession = WordleGame.StartGame(dictionary, 6, i);

            if (firstSession.Answer != secondSession.Answer)
            {
                return;
            }
        }
        Assert.Fail("Different seeds result in same answers");
    }

}