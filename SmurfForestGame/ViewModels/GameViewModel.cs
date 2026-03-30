using SmurfForestGame.Models;

namespace SmurfForestGame.ViewModels;

public class GameViewModel : BaseViewModel
{
    // 0=path, 1=wall, 2=start, 3=goal
    public static readonly int[,] MazeMap =
    {
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
        {1,2,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,1,1,0,1,1,1,0,1,1,1,0,1,1,0,1},
        {1,0,1,0,0,0,0,1,0,0,0,0,0,1,0,0,0,0,1,0,1},
        {1,0,0,0,1,0,0,0,0,1,0,1,0,0,0,1,0,0,0,0,1},
        {1,1,1,0,1,1,0,1,1,1,0,1,1,1,0,1,1,0,1,1,1},
        {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
        {1,0,1,1,0,1,0,1,0,0,0,0,0,1,0,1,0,1,1,0,1},
        {1,0,1,0,0,1,0,0,0,1,0,1,0,0,0,1,0,0,1,0,1},
        {1,0,0,0,1,1,0,1,0,0,0,0,0,1,0,1,1,0,0,0,1},
        {1,1,0,1,1,0,0,0,0,0,0,0,0,0,0,0,1,1,0,1,1},
        {1,0,0,0,1,1,0,1,0,0,0,0,0,1,0,1,1,0,0,0,1},
        {1,0,1,0,0,1,0,0,0,1,0,1,0,0,0,1,0,0,1,0,1},
        {1,0,1,1,0,1,0,1,0,0,0,0,0,1,0,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
        {1,1,1,0,1,1,0,1,1,1,0,1,1,1,0,1,1,0,1,1,1},
        {1,0,0,0,1,0,0,0,0,1,0,1,0,0,0,1,0,0,0,0,1},
        {1,0,1,0,0,0,0,1,0,0,0,0,0,1,0,0,0,0,1,0,1},
        {1,0,1,1,0,1,1,1,0,1,1,1,0,1,1,1,0,1,1,0,1},
        {1,0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,3,1},
        {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
    };

    public const int CellSize   = 36;   // Increased to 36 for real image sprites
    public const int MazeCols   = 21;
    public const int MazeRows   = 21;

    // ── state ──────────────────────────────────────────────────────────────
    private int       _score;
    private bool      _isGameOver;
    private bool      _isWon;
    private Direction _dir = Direction.Right;
    private DateTime  _start = DateTime.Now;

    public Smurf         Smurf    { get; }
    public List<Bug>     Bugs     { get; } = new();
    public List<Item>    Items    { get; } = new();

    public int Score
    {
        get => _score;
        set => SetProperty(ref _score, value);
    }
    public bool IsGameOver
    {
        get => _isGameOver;
        set => SetProperty(ref _isGameOver, value);
    }
    public bool IsWon
    {
        get => _isWon;
        set => SetProperty(ref _isWon, value);
    }
    public Direction CurrentDirection
    {
        get => _dir;
        set => SetProperty(ref _dir, value);
    }

    public event EventHandler? BoardChanged;
    public event EventHandler? OnGameOver;
    public event EventHandler? OnGameWon;

    // ── construction ───────────────────────────────────────────────────────
    public GameViewModel(Smurf smurf)
    {
        Smurf  = smurf;
        _start = DateTime.Now;
        InitGame();
    }

    private void InitGame()
    {
        // find start cell
        for (int r = 0; r < MazeRows; r++)
            for (int c = 0; c < MazeCols; c++)
                if (MazeMap[r, c] == 2) { Smurf.GridX = c; Smurf.GridY = r; }

        PlaceItems();
        PlaceBugs();
    }

    // ── items placement ────────────────────────────────────────────────────
    private void PlaceItems()
    {
        var rnd = new Random();

        // Salsepareille at goal cell
        for (int r = 0; r < MazeRows; r++)
            for (int c = 0; c < MazeCols; c++)
                if (MazeMap[r, c] == 3)
                    Items.Add(new Salsepareille { GridX = c, GridY = r });

        var free = FreeCells();
        SpawnItems(free, rnd, 9,  () => new Berry());
        SpawnItems(free, rnd, 3,  () => new RedPotion());
        SpawnItems(free, rnd, 2,  () => new BluePotion());
    }

    private void SpawnItems(List<(int c,int r)> pool, Random rnd, int n, Func<Item> fac)
    {
        for (int i = 0; i < n && pool.Count > 0; i++)
        {
            int idx = rnd.Next(pool.Count);
            var (c,r) = pool[idx]; pool.RemoveAt(idx);
            var item = fac(); item.GridX = c; item.GridY = r;
            Items.Add(item);
        }
    }

    // ── bugs placement ─────────────────────────────────────────────────────
    private void PlaceBugs()
    {
        var rnd  = new Random();
        var pool = FreeCells();
        pool.RemoveAll(p => Dist(p.c, p.r, Smurf.GridX, Smurf.GridY) < 5);

        void AddBug(Bug bug)
        {
            if (pool.Count == 0) return;
            int idx = rnd.Next(pool.Count);
            var (c,r) = pool[idx]; pool.RemoveAt(idx);
            bug.GridX = c; bug.GridY = r;
            Bugs.Add(bug);
        }
        AddBug(new Spider());
        AddBug(new Spider());
        AddBug(new BzzFly());
    }

    private List<(int c, int r)> FreeCells()
    {
        var list = new List<(int,int)>();
        for (int r = 0; r < MazeRows; r++)
            for (int c = 0; c < MazeCols; c++)
                if (MazeMap[r, c] != 1)
                    list.Add((c, r));
        return list;
    }

    private static int Dist(int x1,int y1,int x2,int y2) =>
        Math.Abs(x1-x2) + Math.Abs(y1-y2);

    // ── walkability ────────────────────────────────────────────────────────
    public bool IsWalkable(int col, int row)
    {
        if (col < 0 || col >= MazeCols || row < 0 || row >= MazeRows) return false;
        return MazeMap[row, col] != 1;
    }

    private (int c, int r) Step(int c, int r, Direction d) => d switch
    {
        Direction.Up    => (c, r-1),
        Direction.Down  => (c, r+1),
        Direction.Left  => (c-1, r),
        Direction.Right => (c+1, r),
        _ => (c, r)
    };

    // ── player movement ────────────────────────────────────────────────────
    public void MovePlayer(Direction dir)
    {
        if (IsGameOver || IsWon) return;
        CurrentDirection = dir;

        var (nc, nr) = Step(Smurf.GridX, Smurf.GridY, dir);
        if (!IsWalkable(nc, nr)) return;

        Smurf.GridX = nc; Smurf.GridY = nr;

        HandleItemCollision();
        if (!IsGameOver && !IsWon) HandleBugCollision();
        BoardChanged?.Invoke(this, EventArgs.Empty);
    }

    // ── enemy movement ─────────────────────────────────────────────────────
    public void TickSpiders()
    {
        if (IsGameOver || IsWon) return;
        var rnd  = new Random();
        var dirs = new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right };

        foreach (var sp in Bugs.OfType<Spider>())
        {
            var valid = dirs.Where(d => { var (c,r)=Step(sp.GridX,sp.GridY,d); return IsWalkable(c,r); }).ToList();
            if (valid.Count > 0)
            {
                var (c,r) = Step(sp.GridX, sp.GridY, valid[rnd.Next(valid.Count)]);
                sp.GridX = c; sp.GridY = r;
            }
        }
        HandleBugCollision();
        BoardChanged?.Invoke(this, EventArgs.Empty);
    }

    public void TickBzzFlies()
    {
        if (IsGameOver || IsWon) return;

        foreach (var fly in Bugs.OfType<BzzFly>())
        {
            int dx = Smurf.GridX - fly.GridX;
            int dy = Smurf.GridY - fly.GridY;

            Direction pref = Math.Abs(dx) >= Math.Abs(dy)
                ? (dx > 0 ? Direction.Right : Direction.Left)
                : (dy > 0 ? Direction.Down  : Direction.Up);

            var (nc, nr) = Step(fly.GridX, fly.GridY, pref);
            if (IsWalkable(nc, nr)) { fly.GridX = nc; fly.GridY = nr; }
            else
            {
                Direction alt = pref switch
                {
                    Direction.Up or Direction.Down => dx >= 0 ? Direction.Right : Direction.Left,
                    _                              => dy >= 0 ? Direction.Down  : Direction.Up
                };
                var (ac, ar) = Step(fly.GridX, fly.GridY, alt);
                if (IsWalkable(ac, ar)) { fly.GridX = ac; fly.GridY = ar; }
            }
        }
        HandleBugCollision();
        BoardChanged?.Invoke(this, EventArgs.Empty);
    }

    // ── collision helpers ──────────────────────────────────────────────────
    private void HandleItemCollision()
    {
        var all = Bugs.Cast<Creature>().Append(Smurf).ToList();

        foreach (var item in Items.Where(i => i.IsActive && i.GridX == Smurf.GridX && i.GridY == Smurf.GridY))
        {
            if (item is Salsepareille)
            {
                item.IsActive = false;
                Score += 500;
                IsWon  = true;
                OnGameWon?.Invoke(this, EventArgs.Empty);
                return;
            }
            item.Apply(all, Smurf);
            Score += item switch { Berry => 10, RedPotion => 30, BluePotion => 20, _ => 0 };
            if (item is Berry) Smurf.BerriesEaten++;
        }
    }

    private void HandleBugCollision()
    {
        foreach (var bug in Bugs)
        {
            if (bug.GridX == Smurf.GridX && bug.GridY == Smurf.GridY)
            {
                Smurf.TakeDamage(bug.Damage);
                Score = Math.Max(0, Score - 5);

                if (!Smurf.IsAlive)
                {
                    IsGameOver = true;
                    OnGameOver?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
        }
    }

    // ── score helper ───────────────────────────────────────────────────────
    public int ElapsedSeconds() => (int)(DateTime.Now - _start).TotalSeconds;

    public Models.Score BuildScore() => new()
    {
        PlayerName      = Smurf.Name,
        SmurfType       = Smurf.SmurfType,
        Points          = Score,
        BerriesEaten    = Smurf.BerriesEaten,
        PotionsUsed     = Smurf.PotionsUsed,
        Won             = IsWon,
        PlayedAt        = DateTime.Now,
        DurationSeconds = ElapsedSeconds()
    };
}
