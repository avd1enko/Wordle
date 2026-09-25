using Wordle.App.Data;
using Wordle.App.Domain;
using Wordle.App.Services;

namespace Wordle.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: завершение партии.</summary>
public class GameOutcomeTest
{
    [Fact(
        DisplayName = "Угаданное слово переводит сессию в статус WIN")]
    public void CorrectGuessWinsTheGame()
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        WordleGame.ApplyGuess(session, "арбуз");
        Assert.Equal(GameStatus.Win, session.Status);
    }
    
    [Fact(
        DisplayName = "После 6 неудачных попыток сессия переходит в статус LOSE")]
    public void SixFailedAttemptsLoseTheGame()
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        for (int i = 0; i < 6; i++)
        {
            WordleGame.ApplyGuess(session, "книга");
        }
        Assert.Equal(GameStatus.Lose, session.Status);
    }

    [Fact(
        DisplayName = "При поражении показывается загаданное слово")]
    public void AnswerIsRevealedOnLoss()
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        for (int i = 0; i < 6; i++)
        {
            WordleGame.ApplyGuess(session, "книга");
        }
        Assert.Equal("арбуз", session.RevealedAnswer);
    }

    [Fact(
        DisplayName = "Завершённая партия больше не принимает попытки")]
    public void FinishedGameRejectsFurtherGuesses()
    {
        var session = new GameSession("арбуз", 6, WordleDictionary.Words);
        WordleGame.ApplyGuess(session, "арбуз");
        Assert.Throws<InvalidOperationException>(()=> WordleGame.ApplyGuess(session, "книга"));
    }
}