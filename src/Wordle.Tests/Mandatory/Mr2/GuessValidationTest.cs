using Wordle.App.Data;
using Wordle.App.Domain;
using Wordle.App.Services;

namespace Wordle.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: валидация ввода.</summary>
public class GuessValidationTest
{
    [Theory(
        DisplayName = "Слово не из 5 букв отклоняется")]
    [InlineData("дом")]
    [InlineData("домики")]
    [InlineData("")]
    public void WordOfWrongLengthIsRejected(string guess)
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        Assert.Throws<ArgumentException>(()=> WordleGame.ApplyGuess(session, guess));
    }

    [Theory(
        DisplayName = "Ввод с не-буквами отклоняется")]
    [InlineData("дом12")]
    [InlineData("дом!!")]
    [InlineData("до ма")]
    public void NonLetterInputIsRejected(string guess)
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        Assert.Throws<ArgumentException>(()=> WordleGame.ApplyGuess(session, guess));
    }

    [Fact(
        DisplayName = "Слово, которого нет в словаре, отклоняется")]
    public void WordOutsideDictionaryIsRejected()
    {
        var dictionary = WordleDictionary.Words;
        var session = new GameSession("арбуз", 6, dictionary);
        Assert.Throws<ArgumentException>(()=> WordleGame.ApplyGuess(session, "кокос"));
        
    }

    [Fact(
        DisplayName = "Некорректный ввод не тратит попытку")]
    public void InvalidInputDoesNotConsumeAttempt()
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        Assert.Throws<ArgumentException>(() => WordleGame.ApplyGuess(session, "кокос"));
        Assert.Equal(0, session.AttemptsUsed);
    }

    [Fact(
        DisplayName = "Ввод не зависит от регистра: \"ОЗЕРО\" и \"озеро\" обрабатываются одинаково")]
    public void InputIsCaseInsensitive()
    {
        var session = new GameSession("озеро", 6, WordleDictionary.Words);
        WordleGame.ApplyGuess(session, "ОЗЕРО");
        Assert.Equal(GameStatus.Win, session.Status);
    }
}