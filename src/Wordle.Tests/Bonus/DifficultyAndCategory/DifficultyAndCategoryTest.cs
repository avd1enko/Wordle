using Wordle.App.Data;
using Wordle.App.Domain;
using Wordle.App.UI;

namespace Wordle.Tests.Bonus.DifficultyAndCategory;

/// <summary>Тесты сложности и категорий</summary>
public class DifficultyAndCategoryTest
{
    [Fact(DisplayName = "Все комбинации сложности и категории возвращают правильный словарь")]
    public void AllDifficultyAndCategoryCombinationsReturnCorrectDictionary()
    {
        Assert.Equal(WordleDictionary.EasyAnimals, WordleDictionarySettings.GetWords(DifficultyLevel.Easy, WordCategory.Animals));
        Assert.Equal(WordleDictionary.NormalAnimals, WordleDictionarySettings.GetWords(DifficultyLevel.Normal, WordCategory.Animals));
        Assert.Equal(WordleDictionary.HardAnimals, WordleDictionarySettings.GetWords(DifficultyLevel.Hard, WordCategory.Animals));
        Assert.Equal(WordleDictionary.EasyFood, WordleDictionarySettings.GetWords(DifficultyLevel.Easy, WordCategory.Food));
        Assert.Equal(WordleDictionary.NormalFood, WordleDictionarySettings.GetWords(DifficultyLevel.Normal, WordCategory.Food));
        Assert.Equal(WordleDictionary.HardFood, WordleDictionarySettings.GetWords(DifficultyLevel.Hard, WordCategory.Food));
    }

    [Fact(DisplayName = "Не правильные сложность и категория запрашиваются повторно")]
    public void InvalidDifficultyAndCategoryRequestAgain()
    {
        var input = new StringReader("1\n10\n1\n10\n1\nчайка\n2\n");
        var output = new StringWriter();
        var userStats = new UserStats();
        var replayHistory = new ReplayHistory();
        var runner = new GameRunner(input, output, userStats, replayHistory);
        runner.Run(10);
        var result = output.ToString();

        Assert.Contains("Некорректный ввод. Выберите 1, 2 или 3", result);
        Assert.Contains("Некорректный ввод. Выберите 1 или 2", result);
        Assert.Contains("Победа!", result);
    }
}