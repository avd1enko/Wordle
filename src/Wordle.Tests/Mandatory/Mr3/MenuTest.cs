using Wordle.App.UI;

namespace Wordle.Tests.Mandatory.Mr3;

/// <summary>Обязательные тесты: меню и режим автопроверки.</summary>
public class MenuTest
{
    [Fact(
        DisplayName = "Некорректный пункт меню не роняет программу")]
    public void InvalidMenuChoiceDoesNotCrash()
    {
        var input = new StringReader("3\n2\n"); 
        var output = new StringWriter();
        var runner = new GameRunner(input, output);
        runner.Run();
        var result = output.ToString();
        Assert.Contains("Некорректный ввод", result);
        Assert.Contains("До свидания! :)", result);
    }

    [Fact(
        DisplayName = "Можно сыграть несколько партий подряд без перезапуска")]
    public void SeveralGamesInARow()
    {
        var input = new StringReader("1\nозеро\n1\nозеро\n2\n"); 
        var output = new StringWriter();
        var runner = new GameRunner(input, output);
        runner.Run(10);
        var result = output.ToString().Split("\n");
        int cnt = 0;
        foreach (var str in result)
        {
            if (str.Contains("Победа!"))
            {
                cnt++;
            }
        }
        Assert.Equal(2, cnt);
    }

    [Fact(
        DisplayName = "Детерминированный режим даёт предсказуемый вывод для автопроверки")]
    public void DeterministicModeProducesPredictableOutput()
    {
        var input1 = new StringReader("1\nозеро\n2\n"); 
        var output1 = new StringWriter();
        var runner1 = new GameRunner(input1, output1);
        runner1.Run(10);

        var input2 = new StringReader("1\nозеро\n2\n"); 
        var output2 = new StringWriter();
        var runner2 = new GameRunner(input2, output2);
        runner2.Run(10);

        Assert.Equal(output1.ToString(), output2.ToString());
    }
}