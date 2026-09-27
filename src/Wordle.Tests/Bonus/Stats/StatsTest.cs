using Wordle.App.Domain;
using Wordle.App.UI;

namespace Wordle.Tests.Bonus.Stats;

/// <summary>Тесты статистики</summary>
public class StatsTest
{
    [Fact(DisplayName = "Победа и поражение обновляют статистику")]
    public void WinAndLossUpdateStats()
    {
        var stats = new UserStats();
        stats.AddWins(3);
        stats.AddLoss(6);

        Assert.Equal(2, stats.GamesPlayed);
        Assert.Equal(1, stats.Wins);
        Assert.Equal(1, stats.Losses);
        Assert.Equal(9, stats.TotalAttempts);
    }

    [Fact(DisplayName = "Статистика сохраняется между играми и показывается через меню")]
    public void StatsStaysBetweenGamesAndDisplayable()
    {
        var input = new StringReader("1\n1\n1\nчайка\n" + "1\n1\n1\nчайка\n" + "3\n2\n");
        var output = new StringWriter();
        var stats = new UserStats();
        var replayHistory = new ReplayHistory();
        var runner = new GameRunner(input, output, stats, replayHistory);
        runner.Run(10);
        var result = output.ToString();

        Assert.Equal(2, stats.GamesPlayed);
        Assert.Equal(2, stats.Wins);
        Assert.Equal(0, stats.Losses);
        Assert.Equal(2, stats.TotalAttempts);
        Assert.Contains("Сыграно игр: 2", result);
        Assert.Contains("Всего попыток: 2", result);
    }
}