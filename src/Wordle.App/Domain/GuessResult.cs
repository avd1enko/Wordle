namespace Wordle.App.Domain;

public class GuessResult
{
    public IReadOnlyList<LetterStatus> LetterStatuses { get;  }
    
    public GuessResult(IReadOnlyList<LetterStatus> letterStatus)
    {
        LetterStatuses = letterStatus;
    }
}