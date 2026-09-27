using Wordle.App.UI;
using Wordle.App.Domain;

var userStats = new UserStats();
var replayHistory = new ReplayHistory();
var runner = new GameRunner(Console.In, Console.Out, userStats, replayHistory);

int? seed = null;
if (args.Length == 2 && args[0] == "--seed")
{
    try
    {
        seed = int.Parse(args[1]);
    }
    catch
    {
        Console.WriteLine("Некорректный seed");
        return;
    }
}

runner.Run(seed);
