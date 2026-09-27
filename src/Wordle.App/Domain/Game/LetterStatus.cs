namespace Wordle.App.Domain;

public enum LetterStatus
{
    Unchecked,
    Correct,
    Exists,
    Wrong
}