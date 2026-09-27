using Wordle.App.Services;
using Wordle.App.Data;
using Wordle.App.Domain;

namespace Wordle.App.UI;

public class GameRunner
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly UserStats _userStats;
    private readonly ReplayHistory _replayHistory;
    
    public GameRunner(TextReader input, TextWriter output, UserStats userStats, ReplayHistory replayHistory)
    {
        _input = input;
        _output = output;
        _userStats = userStats;
        _replayHistory = replayHistory;
    }

    public void Run(int? seed = null)
    {
        while (true)
        {

            ShowMainMenu();
            var selection = _input.ReadLine();

            if (selection is not ("1" or "2" or "3" or "4"))
            {
                _output.WriteLine(OutputColorizer.RedColor("Некорректный ввод. Выберите 1, 2, 3 или 4"));
                continue;
            }

            if (selection == "2")
            {
                _output.WriteLine(OutputColorizer.GreenColor("До свидания! :)"));
                return;
            }

            if (selection == "3")
            {
                ShowStats();
                continue;
            }
            if (selection == "4")
            {
                ShowReplayHistory();
                continue;
            }

            PlayGame(seed);
        }
    }

    private void PlayGame(int? seed)
    {
        DifficultyLevel difficulty = GetDifficulty();
        WordCategory category = GetCategory();
        var random = new Random();
        var gameSeed = seed ?? random.Next();
        var dictionary = WordleDictionarySettings.GetWords(difficulty, category);
        var session = WordleGame.StartGame(dictionary, 6, gameSeed);
        var hintService = new HintService();
        while (session.Status == GameStatus.InProgress)
        { 
            if (!hintService.IsUsed)
            {
                _output.WriteLine("Вводите вашу догадку или hint, чтобы получить подсказку!");
            }
            else
            {
                _output.WriteLine("Вводите вашу догадку!");
            }

            var guess = _input.ReadLine();
            if (guess == "hint")
            {
                ShowHint(hintService, session);
                continue;
            }

            if (guess is null)
            {
                _output.WriteLine(OutputColorizer.RedColor("Некорректный ввод"));
                return;
            }
            try
            {
                var guessResult = WordleGame.ApplyGuess(session, guess);
                var coloredWord = OutputColorizer.ColorGuess(guess, guessResult);
                string guessStatuses = "";
                foreach (LetterStatus status in guessResult.LetterStatuses)
                {
                    if (status == LetterStatus.Wrong)
                    {
                        guessStatuses += " ❌ ";
                    }
                    else if (status == LetterStatus.Correct)
                    {
                        guessStatuses += " ✅ ";
                    }
                    else if (status == LetterStatus.Exists)
                    {
                        guessStatuses += " 🟡";
                    }
                }
                _output.WriteLine($"{guessStatuses}   {coloredWord}");

                if (session.Status == GameStatus.Win)
                { 
                    _output.WriteLine(OutputColorizer.GreenColor($"Победа! Слово угадано за {session.AttemptsUsed} попытки"));
                    _userStats.AddWins(session.AttemptsUsed);
                    SaveReplay(gameSeed, session.Answer, difficulty, category, session.AttemptsHistory);
                    break;
                }
                    
                if (session.Status == GameStatus.Lose)
                { 
                    _output.WriteLine(OutputColorizer.RedColor($"Неудача. Загаданное слово: {session.Answer}"));
                    _userStats.AddLoss(session.AttemptsUsed);
                    SaveReplay(gameSeed, session.Answer, difficulty, category, session.AttemptsHistory);
                    break;
                }

                if (session.Status == GameStatus.InProgress)
                {
                    _output.WriteLine(
                        $"Осталось попыток: {OutputColorizer.RedColor((session.MaxAttempts - session.AttemptsUsed).ToString())}");
                }
            }
            catch (ArgumentException e)
            {
                _output.WriteLine(e.Message);
            }
        }
    }

    private DifficultyLevel GetDifficulty()
    {
        while (true)
        {
            _output.WriteLine("Выберите уровень сложности:\n" + OutputColorizer.GreenColor("1. Легкий\n") + OutputColorizer.YellowColor("2. Средний\n") 
            + OutputColorizer.RedColor("3. Сложный"));
            var difficultySelection = _input.ReadLine();
            switch (difficultySelection)
            {
                case "1":
                    return DifficultyLevel.Easy;
                
                case "2":
                    return DifficultyLevel.Normal;
                
                case "3":
                    return DifficultyLevel.Hard;
                
                default:
                    _output.WriteLine(OutputColorizer.RedColor("Некорректный ввод. Выберите 1, 2 или 3"));
                    break;
            }
        }
    }

    private WordCategory GetCategory()
    {
        while (true)
        {
            _output.WriteLine("Выберите номер категории слов:\n1. Животные\n2. Еда");
            var categorySelection = _input.ReadLine();
            switch (categorySelection)
            {
                case "1":
                    return WordCategory.Animals;
                
                case "2":
                    return WordCategory.Food;

                default:
                    _output.WriteLine("Некорректный ввод. Выберите 1 или 2");
                    break;
            }
        }
    }

    private void SaveReplay(int seed, string answer, DifficultyLevel difficulty, WordCategory category, IReadOnlyList<string> attempts)
    {
        var replay = new GameReplay(seed, answer, difficulty, category, attempts);
        
        _replayHistory.AddReplay(replay);
    }

    private void ShowReplayHistory()
    {
        if (_replayHistory.Replays.Count == 0)
        {
            _output.WriteLine("История игр пуста");
            return;
        }

        for (int i = 0; i < _replayHistory.Replays.Count; i++)
        {
            var replay = _replayHistory.Replays[i];
            _output.WriteLine($"{i + 1}. {replay.Level}, {replay.Category}, попыток: {replay.Attempts.Count}");
        }
        
        _output.WriteLine("Выберите номер игры для replay:");
        
        var input = _input.ReadLine();

        if (!int.TryParse(input, out int gameNumber))
        {
            _output.WriteLine(OutputColorizer.RedColor("Введите число"));
            return;
        }

        if (gameNumber < 1 || gameNumber > _replayHistory.Replays.Count)
        {
            _output.WriteLine(OutputColorizer.RedColor("Такой игры нет"));
            return;
        }

        var selectedReplay = _replayHistory.Replays[gameNumber - 1];
        
        _output.WriteLine($"Загаданное слово: {selectedReplay.Answer}");
        
        _output.WriteLine("Попытки:");

        foreach (var attempt in selectedReplay.Attempts)
        {
            _output.WriteLine(attempt);
        }
    }

    private void ShowMainMenu()
    {
        _output.WriteLine("1. Новая игра");
        _output.WriteLine("2. Выход");
        _output.WriteLine("3. Показать статистику");
        _output.WriteLine("4. Показать историю игр");
    }

    private void ShowStats()
    {
        _output.WriteLine($"Сыграно игр: {_userStats.GamesPlayed}");
        _output.WriteLine("Победы " + OutputColorizer.GreenColor($"{_userStats.Wins}"));
        _output.WriteLine("Поражения " + OutputColorizer.RedColor($"{_userStats.Losses}"));
        _output.WriteLine($"Всего попыток: {_userStats.TotalAttempts}");
    }

    private void ShowHint(HintService hintService, GameSession session)
    {
        try
        {
            var hint = hintService.GetHint(session);
            _output.WriteLine($"Буква {hint.Letter} находится на позиции {hint.Position + 1}");
        }
        catch (InvalidOperationException e)
        {
            _output.WriteLine(OutputColorizer.RedColor(e.Message));
        }
    }
}