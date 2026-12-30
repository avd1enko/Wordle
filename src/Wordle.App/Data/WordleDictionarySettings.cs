using Wordle.App.Domain;

namespace Wordle.App.Data;

public static class WordleDictionarySettings
{
    public static IReadOnlyList<string> GetWords(DifficultyLevel difficulty, WordCategory category)
    {
        switch (difficulty, category)
        {
            case (DifficultyLevel.Easy, WordCategory.Animals):
                return WordleDictionary.EasyAnimals;

            case (DifficultyLevel.Easy, WordCategory.Food):
                return WordleDictionary.EasyFood;

            case (DifficultyLevel.Normal, WordCategory.Animals):
                return WordleDictionary.NormalAnimals;

            case (DifficultyLevel.Normal, WordCategory.Food):
                return WordleDictionary.NormalFood;

            case (DifficultyLevel.Hard, WordCategory.Animals):
                return WordleDictionary.HardAnimals;

            case (DifficultyLevel.Hard, WordCategory.Food):
                return WordleDictionary.HardFood;

            default:
                throw new ArgumentException(
                    "Некорректная комбинация сложности и категории");
        }
    }
}