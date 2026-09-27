using Wordle.App.Domain;

namespace Wordle.App.Services;

public class HintService
{
    public bool IsUsed { get; private set; }

    public (char Letter, int Position) GetHint(GameSession session)
    {
        if (IsUsed)
        {
            throw new InvalidOperationException("Подсказка уже использована");
        }
        var attempts = session.AttemptsHistory;
        var knownPositions = new HashSet<int>();
        
        foreach (var attempt in attempts)
        {
            var result = CheckGuess.Check(attempt, session.Answer);
            
            for (int i = 0; i < session.Answer.Length; i++)
            {
                if (result.LetterStatuses[i] == LetterStatus.Correct)
                {
                    knownPositions.Add(i);
                }
            }
        }
        var availablePositions = new List<int>();
        for (int i = 0; i < session.Answer.Length; i++)
        {
            if (!knownPositions.Contains(i))
            {
                availablePositions.Add(i);
            }
        }

        if (availablePositions.Count == 0)
        {
            throw new InvalidOperationException("Вам не нужна подсказка, вы уже знаете все буквы!");
        }
        
        int position = availablePositions[0];
        IsUsed = true;
        return (session.Answer[position], position);
    }
}