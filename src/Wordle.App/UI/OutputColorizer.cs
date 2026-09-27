using Wordle.App.Domain;

namespace Wordle.App.UI;

public static class OutputColorizer
{
    private const string Green = "\u001b[32m";
    private const string Yellow = "\u001b[33m";
    private const string Red = "\u001b[31m";
    private const string Reset = "\u001b[0m";

    public static string ColorGuess(string guess, GuessResult result)
    {
        string coloredGuess = "";

        for (int i = 0; i < guess.Length; i++)
        {
            switch (result.LetterStatuses[i])
            {
                case LetterStatus.Correct:
                    coloredGuess += $"{Green}{guess[i]}{Reset}";
                    break;

                case LetterStatus.Exists:
                    coloredGuess += $"{Yellow}{guess[i]}{Reset}";
                    break;

                case LetterStatus.Wrong:
                    coloredGuess += $"{Red}{guess[i]}{Reset}";
                    break;
            }
        }

        return coloredGuess;
    }
    public static string GreenColor(string text)
    {
        return $"{Green}{text}{Reset}";
    }

    public static string YellowColor(string text)
    {
        return $"{Yellow}{text}{Reset}";
    }

    public static string RedColor(string text)
    {
        return $"{Red}{text}{Reset}";
    }
}