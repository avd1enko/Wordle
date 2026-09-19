namespace Wordle.App.Data;

public static class WordleDictionary
{
    private static readonly string[] InternalWords = [];
    
    public static IReadOnlyList<string> Words => InternalWords;
}