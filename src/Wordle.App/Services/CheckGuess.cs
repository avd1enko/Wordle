using Wordle.App.Domain;
namespace Wordle.App.Services;

public static class CheckGuess
{
    public static GuessResult Check(string guess, string answer)
    {
        LetterStatus[] statuses = new LetterStatus[5];
        bool[] usedAnswerPositions = new bool[5];

        for (int i = 0; i < 5; i++)
        {
            if (guess[i] == answer[i])
            {
                statuses[i] = LetterStatus.Correct;
                usedAnswerPositions[i] = true;
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (statuses[i] == LetterStatus.Correct)
            {
                continue;
            }

            for (int j = 0; j < 5; j++)
            {
                if (!usedAnswerPositions[j] && (guess[i] == answer[j]))
                {
                    statuses[i] = LetterStatus.Exists;
                    usedAnswerPositions[j] = true;
                    break;
                }
            }

            if (statuses[i] != LetterStatus.Exists)
            {
                statuses[i] = LetterStatus.Wrong;
            }
        }

        return new GuessResult(statuses);
    }
}