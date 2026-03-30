using SmurfForestGame.Data;
using SmurfForestGame.Models;

namespace SmurfForestGame.ViewModels;

public class LeaderboardViewModel : BaseViewModel
{
    private readonly GameRepository _repo = new();
    private List<Score> _scores = new();

    public List<Score> Scores
    {
        get => _scores;
        private set => SetProperty(ref _scores, value);
    }

    public LeaderboardViewModel() => Load();

    public void Load() => Scores = _repo.GetTopScores(20);
}
