using Wordle.App.Data;

namespace Wordle.Tests.Bonus.Dictionary;

/// <summary>Тесты бонусных словарей</summary>
public class DictionaryTest
{
    [Fact(DisplayName = "Каждый словарь содержит не менее 50 слов")]
    public void EveryDictionaryContainsAtLeast50Words()
    {
        var dictionaries = new[]
        {
            WordleDictionary.EasyAnimals,
            WordleDictionary.NormalAnimals,
            WordleDictionary.HardAnimals,
            WordleDictionary.EasyFood,
            WordleDictionary.NormalFood,
            WordleDictionary.HardFood
        };

        foreach (var dictionary in dictionaries)
        {
            Assert.True(dictionary.Count >= 50);
        }
    }

    [Fact(DisplayName = "Все слова во всех словарях состоят из пяти букв")]
    public void EveryWordContainsFiveLetters()
    {
        var dictionaries = new[]
        {
            WordleDictionary.EasyAnimals,
            WordleDictionary.NormalAnimals,
            WordleDictionary.HardAnimals,
            WordleDictionary.EasyFood,
            WordleDictionary.NormalFood,
            WordleDictionary.HardFood
        };

        foreach (var dictionary in dictionaries)
        {
            foreach (var word in dictionary)
            {
                Assert.Equal(5, word.Length);
            }
        }
    }
}