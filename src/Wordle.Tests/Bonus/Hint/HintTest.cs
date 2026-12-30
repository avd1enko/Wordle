using Wordle.App.Data;
using Wordle.App.Domain;
using Wordle.App.Services;
using Wordle.App.UI;

namespace Wordle.Tests.Bonus.Hint;

/// <summary>Тесты подсказок</summary>
public class HintTest
{
    [Fact(DisplayName = "Подсказку можно использовать только один раз")]
    public void HintCanOnlyBeUsedOnce()
    {
        var input = new StringReader("1\n1\n1\nhint\nhint\nчайка\n2\n");
        var output = new StringWriter();
        var stats = new UserStats();
        var replayHistory = new ReplayHistory();
        var runner = new GameRunner(input, output, stats, replayHistory);
        runner.Run(10);
        var result = output.ToString();

        Assert.Contains("Подсказка уже использована", result);
    }

    [Fact(DisplayName = "Подсказка открывает ранее не отгаданную букву")]
    public void HintRevealsOnlyHiddenLetters()
    {
        var session = new GameSession("чайка", 6, WordleDictionary.EasyAnimals);
        WordleGame.ApplyGuess(session, "червь");
        var hintService = new HintService();
        var hint = hintService.GetHint(session);
        Assert.NotEqual(0, hint.Position);
    }

    [Fact(DisplayName = "Подсказка не тратит попытку")]
    public void HitDoesNotSpendAttempt()
    {
        var input = new StringReader("1\n1\n1\nhint\nчайка\n2\n");
        var output = new StringWriter();
        var stats = new UserStats();
        var replayHistory = new ReplayHistory();
        var runner = new GameRunner(input, output, stats, replayHistory);
        runner.Run(10);

        Assert.Equal(1, stats.TotalAttempts);
    }
}