namespace Wordle.App.Domain;

public class UserStats
{
    public int GamesPlayed { get; private set; }
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public int TotalAttempts { get; private set; }

    public void AddWins(int attempts)
    {
        GamesPlayed++;
        Wins++;
        TotalAttempts += attempts;
    }
    
    public void AddLoss(int attempts)
    {
        GamesPlayed++;
        Losses++;
        TotalAttempts += attempts;
    }
}