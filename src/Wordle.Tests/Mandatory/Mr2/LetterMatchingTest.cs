using Wordle.App.Domain;
using Wordle.App.Services;

namespace Wordle.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: раскраска букв.</summary>
public class LetterMatchingTest
{
    [Fact(
        DisplayName = "Базовый случай: загадано \"озеро\", ввод \"арбуз\" -> ❌🟡❌❌🟡")]
    public void BasicCase()
    {
        var result = CheckGuess.Check("арбуз", "озеро");
        GuessResult expectedResult = new GuessResult([
            LetterStatus.Wrong,
            LetterStatus.Exists,
            LetterStatus.Wrong,
            LetterStatus.Wrong,
            LetterStatus.Exists,
        ]);
        Assert.Equal(expectedResult.LetterStatuses, result.LetterStatuses);
    }

    [Fact(
        DisplayName = "Полное совпадение: загадано \"озеро\", ввод \"озеро\" -> ✅✅✅✅✅")]
    public void ExactMatch()
    {
        var result = CheckGuess.Check("озеро", "озеро");
        GuessResult expectedResult = new GuessResult([
            LetterStatus.Correct,
            LetterStatus.Correct,
            LetterStatus.Correct,
            LetterStatus.Correct,
            LetterStatus.Correct,
        ]);

        Assert.Equal(expectedResult.LetterStatuses, result.LetterStatuses);
    }

    [Fact(
        DisplayName = "Повторяющиеся буквы: загадано \"сорок\", ввод \"оооом\" -> ❌✅❌✅❌")]
    public void RepeatedLettersAreNotDoubleCounted()
    {
        var result = CheckGuess.Check("оооом", "сорок");
        GuessResult expectedResult = new GuessResult([
            LetterStatus.Wrong,
            LetterStatus.Correct,
            LetterStatus.Wrong,
            LetterStatus.Correct,
            LetterStatus.Wrong,
        ]);
        
        Assert.Equal(expectedResult.LetterStatuses, result.LetterStatuses);
        
    }

    [Fact(
        DisplayName = "Ни одна буква не подошла: все позиции ❌")]
    public void NoMatchingLetters()
    {
        var result = CheckGuess.Check("ааааа", "ххххх");
        GuessResult expectedResult = new GuessResult([
            LetterStatus.Wrong,
            LetterStatus.Wrong,
            LetterStatus.Wrong,
            LetterStatus.Wrong,
            LetterStatus.Wrong,
        ]);
        
        Assert.Equal(expectedResult.LetterStatuses, result.LetterStatuses);

    }
}