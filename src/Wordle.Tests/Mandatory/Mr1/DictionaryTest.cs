using Wordle.App.Data;
using Wordle.App.Services;

namespace Wordle.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: словарь.</summary>
public class DictionaryTest
{
    [Fact(
        DisplayName = "Словарь содержит не меньше 50 слов")]
    public void DictionaryContainsAtLeastFiftyWords()
    {
        var words = WordleDictionary.Words;

        Assert.True(words.Count >= 50);
    }

    [Fact(
        DisplayName = "Все слова словаря состоят ровно из 5 букв")]
    public void AllWordsAreExactlyFiveLettersLong()
    {
        var words = WordleDictionary.Words;

        Assert.True(words.All(word => word.Length == 5));
    }

    [Fact(
        DisplayName = "Пустой словарь приводит к ошибке, а не к запуску игры без слова")]
    public void EmptyDictionaryIsRejected()
    {

        void StartGameWithEmptyDictionary()
        {
            var dictionary = new List<string>();
            WordleGame.StartGame(dictionary, 6, 11);
        }

        Assert.Throws<ArgumentException>(StartGameWithEmptyDictionary);
    }
}