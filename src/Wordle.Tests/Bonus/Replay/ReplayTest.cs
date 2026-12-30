using Wordle.App.Domain;
using Wordle.App.UI;

namespace Wordle.Tests.Bonus.Replay;

/// <summary>Тесты истории игр</summary>
public class ReplayTest
{
    [Fact(DisplayName = "Завершённая игра сохраняется")]
    public void FinishedGameIsSaved()
    {
        var input = new StringReader("1\n1\n1\nчайка\n2\n");
        var output = new StringWriter();
        var stats = new UserStats();
        var replayHistory = new ReplayHistory();
        var runner = new GameRunner(input, output, stats, replayHistory);
        runner.Run(10);
        var replay = replayHistory.Replays[0];

        Assert.Equal("чайка", replay.Answer);
        Assert.Equal(DifficultyLevel.Easy, replay.Level);
        Assert.Equal(WordCategory.Animals, replay.Category);
        Assert.Single(replay.Attempts);
        Assert.Equal("чайка", replay.Attempts[0]);
    }

    [Fact(DisplayName = "История выводится через меню")]
    public void ReplayIsShownByMenu()
    {
        var input = new StringReader("1\n1\n1\nчайка\n4\n1\n2\n");
        var output = new StringWriter();
        var stats = new UserStats();
        var replayHistory = new ReplayHistory();
        var runner = new GameRunner(input, output, stats, replayHistory);
        runner.Run(10);
        var result = output.ToString();
        Assert.Contains("Загаданное слово: чайка", result);
        Assert.Contains("Попытки:", result);
        Assert.Contains("чайка", result);
    }
}