using Wordle.App.Services;
using Wordle.App.Data;
using Wordle.App.Domain;

namespace Wordle.App.UI;

public class GameRunner
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    
    public GameRunner(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public void Run(int? seed = null)
    {
        while (true)
        {
            _output.WriteLine("1. Новая игра");
            _output.WriteLine("2. Выход");

            var selection = _input.ReadLine();

            if (selection != "1" && selection != "2")
            {
                _output.WriteLine("Некорректный ввод. Выберите 1 или 2");
                continue;
            }

            if (selection == "2")
            {
                _output.WriteLine("До свидания! :)");
                return;
            }

            var random = new Random();
            var gameSeed = seed ?? random.Next();
            var session = WordleGame.StartGame(WordleDictionary.Words, 6, gameSeed);
            while (session.Status == GameStatus.InProgress)
            {
                _output.WriteLine("Вводите вашу догадку!");
                var guess = _input.ReadLine();
                if (guess is null)
                {
                    _output.WriteLine("Некорректный ввод");
                    continue;
                }

                try
                {
                    var guessResult = WordleGame.ApplyGuess(session, guess);
                    string coloredGuess = "";
                    foreach (LetterStatus status in guessResult.LetterStatuses)
                    {
                        if (status == LetterStatus.Wrong)
                        {
                            coloredGuess += "❌";
                        }
                        else if (status == LetterStatus.Correct)
                        {
                            coloredGuess += "✅";
                        }
                        else if (status == LetterStatus.Exists)
                        {
                            coloredGuess += "🟡";
                        }
                    }
                    _output.WriteLine($"{coloredGuess} {guess}");

                    if (session.Status == GameStatus.Win)
                    { 
                        _output.WriteLine($"Победа! Слово угадано за {session.AttemptsUsed} попытки");
                        break;
                    }
                    
                    if (session.Status == GameStatus.Lose)
                    { 
                        _output.WriteLine($"Неудача. Загаданное слово: {session.Answer}");
                        break;
                    }

                    if (session.Status == GameStatus.InProgress)
                    {
                        _output.WriteLine($"Осталось попыток: {session.MaxAttempts - session.AttemptsUsed}");
                    }
                }
                catch (ArgumentException e)
                {
                    _output.WriteLine(e.Message);
                }
            }
        }
    }
}