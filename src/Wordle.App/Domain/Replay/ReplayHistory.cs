namespace Wordle.App.Domain;

public class ReplayHistory
{
    private readonly List<GameReplay> _replays = [];
    public IReadOnlyList<GameReplay> Replays => _replays;

    public void AddReplay(GameReplay replay)
    {
        _replays.Add(replay);
    }

}