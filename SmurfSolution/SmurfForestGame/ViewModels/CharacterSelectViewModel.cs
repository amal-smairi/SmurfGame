using SmurfForestGame.Models;

namespace SmurfForestGame.ViewModels;

public class CharacterSelectViewModel : BaseViewModel
{
    private SmurfType _selected = SmurfType.Hefty;
    private string   _playerName = "Joueur1";

    public SmurfType SelectedType
    {
        get => _selected;
        set { SetProperty(ref _selected, value); OnPropertyChanged(nameof(SelectedInfo)); }
    }

    public string PlayerName
    {
        get => _playerName;
        set => SetProperty(ref _playerName, value);
    }

    public SmurfInfo SelectedInfo =>
        AllSmurfs.First(s => s.Type == _selected);

    public List<SmurfInfo> AllSmurfs { get; } = new()
    {
        new(SmurfType.Hefty,     "Costaud",               200, 1, 25, "Force brute, résistance maximale.\nParfait pour combattre les bugs."),
        new(SmurfType.Brainy,    "A lunettes",             100, 2, 10, "Rapide & Futé.\nVitesse maximale, intelligence +."),
        new(SmurfType.Smurfette, "Schtroumpfette",         120, 2, 12, "Agile & Équilibrée.\nBonus spéciaux sur les baies."),
        new(SmurfType.Papa,      "Grand Schtroumpf",       150, 1, 15, "Guérisseur sage, santé élevée.\nBonus de soin amplifiés."),
    };

    public Smurf CreateSmurf() =>
        Smurf.Create(_selected, string.IsNullOrWhiteSpace(_playerName) ? "Joueur" : _playerName);
}

public record SmurfInfo(SmurfType Type, string DisplayName, int MaxHp, int Speed, int Damage, string Description);
