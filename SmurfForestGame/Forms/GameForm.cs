using SmurfForestGame.Controls;
using SmurfForestGame.Data;
using SmurfForestGame.Models;
using SmurfForestGame.ViewModels;

namespace SmurfForestGame.Forms;

/// <summary>
/// Main game form – polished design inspired by SmurfForestGame(3).
/// Wall cells use real tree/rock/stump/mushroom images from Resources/.
/// Floor cells use grass texture. HUD matches the screenshot design.
/// </summary>
public class GameForm : Form
{
    // ── VM & timers ─────────────────────────────────────────────────────────
    private readonly GameViewModel _vm;
    private readonly System.Windows.Forms.Timer _spiderTimer = new() { Interval = 620 };
    private readonly System.Windows.Forms.Timer _bzzTimer    = new() { Interval = 280 };
    private readonly System.Windows.Forms.Timer _clockTimer  = new() { Interval = 1000 };

    // ── HUD controls ────────────────────────────────────────────────────────
    private Panel  _hudPanel = new();
    private Label  _lblName  = new();
    private Label  _lblScore = new();
    private Label  _lblBaies = new();
    private Label  _lblLevel = new();
    private Label  _lblTime  = new();
    private Panel  _hpBar    = new();
    private Panel  _hpFill   = new();
    private Label  _lblHpNum = new();

    // ── maze panel ──────────────────────────────────────────────────────────
    private Panel   _mazePanel = new();
    private SmurfUc _smurfUc   = new();

    private readonly List<BugUc>  _bugUcs  = new();
    private readonly List<ItemUc> _itemUcs = new();

    private const int CS = GameViewModel.CellSize; // 36

    // ── wall image cache ────────────────────────────────────────────────────
    private static readonly string[] _wallImages = { "tree", "rock", "stump", "mushroom_green", "mushroom_red", "mushroom_blue", "fence" };
    private static readonly Dictionary<string, Image?> _imgCache = new();
    private static Image? _houseImg;
    private static Image? _goalImg;
    private readonly int[,] _wallVariant; // per-cell wall image index (seeded from position)

    // Floor tiles
    private static readonly Color[] _floorColors =
    {
        Color.FromArgb(235, 245, 220),
        Color.FromArgb(228, 240, 215),
        Color.FromArgb(240, 248, 225),
    };

    public GameForm(Smurf smurf)
    {
        _vm = new GameViewModel(smurf);

        Text            = $"La Forêt Magique — {smurf.Name}";
        Size            = new Size(GameViewModel.MazeCols * CS + 26,
                                   GameViewModel.MazeRows * CS + 145);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = Color.FromArgb(18, 18, 18);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        KeyPreview      = true;
        DoubleBuffered  = true;

        // Precompute a stable wall-variant per cell (based on position, never changes)
        _wallVariant = new int[GameViewModel.MazeRows, GameViewModel.MazeCols];
        for (int r = 0; r < GameViewModel.MazeRows; r++)
            for (int c = 0; c < GameViewModel.MazeCols; c++)
                _wallVariant[r, c] = (r * 7 + c * 13 + r + c) % _wallImages.Length;

        PreloadImages();
        BuildHud();
        BuildMaze();
        BuildStatusBar();
        BuildSprites();

        _vm.BoardChanged += (_, _) => Invoke(RefreshAll);
        _vm.OnGameOver   += (_, _) => Invoke(ShowGameOver);
        _vm.OnGameWon    += (_, _) => Invoke(ShowVictory);

        _spiderTimer.Tick += (_, _) => _vm.TickSpiders();
        _bzzTimer.Tick    += (_, _) => _vm.TickBzzFlies();
        _clockTimer.Tick  += (_, _) => RefreshClock();

        _spiderTimer.Start(); _bzzTimer.Start(); _clockTimer.Start();
    }

    // ── image preloading ────────────────────────────────────────────────────
    private static void PreloadImages()
    {
        foreach (string name in _wallImages)
        {
            if (!_imgCache.ContainsKey(name))
                _imgCache[name] = LoadImg(name);
        }
        _houseImg = LoadImg("house");
        _goalImg  = LoadImg("objectif");
    }

    private static Image? LoadImg(string name)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", name + ".png");
        try { return File.Exists(path) ? Image.FromFile(path) : null; }
        catch { return null; }
    }

    // ── HUD ─────────────────────────────────────────────────────────────────
    private void BuildHud()
    {
        _hudPanel = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 90,
            BackColor = Color.White,
        };
        _hudPanel.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 220, 215), 1);
            e.Graphics.DrawLine(pen, 0, _hudPanel.Height - 1, _hudPanel.Width, _hudPanel.Height - 1);
        };

        // ── Left: Player name
        var lblJoueur = new Label
        {
            Text      = "JOUEUR",
            Location  = new Point(16, 10),
            Size      = new Size(120, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
        };
        _lblName = new Label
        {
            Text      = _vm.Smurf.Name,
            Location  = new Point(16, 26),
            Size      = new Size(140, 28),
            Font      = new Font("Segoe UI Black", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
        };

        // ── Health section
        var lblSanteTitle = new Label
        {
            Text      = "SANTÉ",
            Location  = new Point(170, 10),
            Size      = new Size(160, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _hpBar = new Panel
        {
            Location  = new Point(170, 28),
            Size      = new Size(160, 10),
            BackColor = Color.FromArgb(220, 220, 220),
        };
        _hpFill = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(160, 10),
            BackColor = Color.FromArgb(50, 200, 80),
        };
        _hpBar.Controls.Add(_hpFill);
        _lblHpNum = new Label
        {
            Text      = $"{_vm.Smurf.Health} /\n{_vm.Smurf.MaxHealth}",
            Location  = new Point(170, 40),
            Size      = new Size(160, 38),
            Font      = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(90, 90, 90),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // ── Score
        var lblScoreTitle = new Label
        {
            Text      = "SCORE",
            Location  = new Point(350, 10),
            Size      = new Size(100, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _lblScore = new Label
        {
            Text      = "0",
            Location  = new Point(350, 26),
            Size      = new Size(100, 38),
            Font      = new Font("Segoe UI Black", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(220, 130, 20),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // ── Berries
        var lblBaiesTitle = new Label
        {
            Text      = "BAIES",
            Location  = new Point(465, 10),
            Size      = new Size(70, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _lblBaies = new Label
        {
            Text      = "0",
            Location  = new Point(465, 26),
            Size      = new Size(70, 38),
            Font      = new Font("Segoe UI Black", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // ── Level
        var lblLevelTitle = new Label
        {
            Text      = "NIVEAU",
            Location  = new Point(550, 10),
            Size      = new Size(70, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _lblLevel = new Label
        {
            Text      = "1",
            Location  = new Point(550, 26),
            Size      = new Size(70, 38),
            Font      = new Font("Segoe UI Black", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // ── Timer
        var lblTimeTitle = new Label
        {
            Text      = "TEMPS",
            Location  = new Point(630, 10),
            Size      = new Size(90, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _lblTime = new Label
        {
            Text      = "00:00",
            Location  = new Point(630, 26),
            Size      = new Size(90, 38),
            Font      = new Font("Segoe UI Black", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // ── Menu button
        var btnMenu = new Button
        {
            Text      = "Menu",
            Location  = new Point(GameViewModel.MazeCols * CS - 80, 26),
            Size      = new Size(70, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(50, 50, 50),
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor    = Cursors.Hand,
        };
        btnMenu.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        btnMenu.FlatAppearance.BorderSize  = 1;
        btnMenu.Click += (_, _) =>
        {
            StopTimers();
            var res = MessageBox.Show("Quitter la partie en cours ?", "Menu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) Close();
            else { _spiderTimer.Start(); _bzzTimer.Start(); _clockTimer.Start(); }
        };

        _hudPanel.Controls.AddRange(new Control[]
        {
            lblJoueur, _lblName,
            lblSanteTitle, _hpBar, _lblHpNum,
            lblScoreTitle, _lblScore,
            lblBaiesTitle, _lblBaies,
            lblLevelTitle, _lblLevel,
            lblTimeTitle,  _lblTime,
            btnMenu,
        });
        Controls.Add(_hudPanel);
    }

    private void RefreshClock()
    {
        var ts = TimeSpan.FromSeconds(_vm.ElapsedSeconds());
        _lblTime.Text = $"{ts.Minutes:D2}:{ts.Seconds:D2}";
    }

    // ── Maze ────────────────────────────────────────────────────────────────
    private void BuildMaze()
    {
        _mazePanel = new Panel
        {
            Location  = new Point(0, 90),
            Size      = new Size(GameViewModel.MazeCols * CS, GameViewModel.MazeRows * CS),
            BackColor = Color.FromArgb(18, 18, 18),
        };
        _mazePanel.Paint += DrawMaze;
        Controls.Add(_mazePanel);
    }

    private void DrawMaze(object? s, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

        for (int r = 0; r < GameViewModel.MazeRows; r++)
        {
            for (int c = 0; c < GameViewModel.MazeCols; c++)
            {
                int v  = GameViewModel.MazeMap[r, c];
                var rc = new Rectangle(c * CS, r * CS, CS, CS);

                if (v == 1) // Wall cell: grass-green background + real image
                {
                    using var b = new SolidBrush(Color.FromArgb(56, 115, 56));
                    g.FillRectangle(b, rc);

                    // Draw wall image (tree / rock / stump / mushroom…)
                    string imgKey = _wallImages[_wallVariant[r, c]];
                    if (_imgCache.TryGetValue(imgKey, out Image? img) && img != null)
                    {
                        int pad = 2;
                        g.DrawImage(img, rc.X + pad, rc.Y + pad, CS - pad * 2, CS - pad * 2);
                    }
                    else
                    {
                        // Fallback: drawn tree
                        g.FillEllipse(new SolidBrush(Color.FromArgb(40, 150, 40)), rc.X + 4, rc.Y + 2, 14, 14);
                        g.FillEllipse(new SolidBrush(Color.FromArgb(30, 120, 30)), rc.X + 10, rc.Y,    18, 18);
                    }
                }
                else // Path cell
                {
                    // Slightly varied floor color based on position
                    var floorColor = _floorColors[(r + c) % _floorColors.Length];
                    using var fb = new SolidBrush(floorColor);
                    g.FillRectangle(fb, rc);

                    // Subtle grid line
                    using var pen = new Pen(Color.FromArgb(15, 0, 0, 0));
                    g.DrawRectangle(pen, rc);

                    if (v == 2) // Start cell (Départ)
                    {
                        using var sb = new SolidBrush(Color.FromArgb(180, 210, 245, 255));
                        g.FillRectangle(sb, rc);
                        // Draw small house if we have the image
                        if (_houseImg != null)
                            g.DrawImage(_houseImg, rc.X + 4, rc.Y + 4, CS - 8, CS - 8);
                    }
                    else if (v == 3) // Goal cell (Salsepareille)
                    {
                        // Golden glow background
                        using var gb = new SolidBrush(Color.FromArgb(255, 252, 210));
                        g.FillRectangle(gb, rc);
                        if (_goalImg != null)
                            g.DrawImage(_goalImg, rc.X + 3, rc.Y + 3, CS - 6, CS - 6);
                        else
                            g.DrawString("✦", new Font("Arial", 14, FontStyle.Bold), Brushes.Gold, rc.X + 8, rc.Y + 8);
                    }
                }
            }
        }
    }

    // ── status bar at bottom ────────────────────────────────────────────────
    private void BuildStatusBar()
    {
        var bar = new Panel
        {
            Dock      = DockStyle.Bottom,
            Height    = 52,
            BackColor = Color.FromArgb(245, 245, 240),
        };
        bar.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(210, 210, 205), 1);
            e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
        };

        var legend = new Label
        {
            Text      = "Contrôles: ↑ ↓ ← → pour déplacer.  🟢 Mur  ⬜ Chemin  🏠 Départ  ✦ Salsepareille (objectif)  🔴 Spider  🟣 BzzFly  🫐 Baie  🔴💊 Potion rouge  🔵💊 Potion bleue",
            Dock      = DockStyle.Fill,
            Font      = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(90, 90, 90),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(12, 0, 0, 0),
        };
        bar.Controls.Add(legend);
        Controls.Add(bar);
    }

    // ── sprites ─────────────────────────────────────────────────────────────
    private void BuildSprites()
    {
        // smurf
        _smurfUc = new SmurfUc
        {
            SmurfType = _vm.Smurf.SmurfType,
            Location  = new Point(_vm.Smurf.GridX * CS, _vm.Smurf.GridY * CS + 90),
            Size      = new Size(CS, CS),
        };
        Controls.Add(_smurfUc);
        _smurfUc.BringToFront();

        // bugs
        foreach (var bug in _vm.Bugs)
        {
            var uc = new BugUc
            {
                BugType  = bug.BugType,
                Location = new Point(bug.GridX * CS + 1, bug.GridY * CS + 91),
                Size     = new Size(CS - 2, CS - 2),
            };
            _bugUcs.Add(uc);
            Controls.Add(uc);
            uc.BringToFront();
        }

        // items
        foreach (var item in _vm.Items)
        {
            var uc = new ItemUc
            {
                ItemType = item.ItemType,
                Location = new Point(item.GridX * CS + 4, item.GridY * CS + 94),
                Size     = new Size(CS - 8, CS - 8),
                Visible  = item.IsActive,
            };
            _itemUcs.Add(uc);
            Controls.Add(uc);
        }

        _smurfUc.BringToFront();
        foreach (var b in _bugUcs) b.BringToFront();
    }

    private void RefreshAll()
    {
        // Smurf
        _smurfUc.Location  = new Point(_vm.Smurf.GridX * CS, _vm.Smurf.GridY * CS + 90);
        _smurfUc.Direction = _vm.CurrentDirection;

        // Bugs
        for (int i = 0; i < _vm.Bugs.Count && i < _bugUcs.Count; i++)
            _bugUcs[i].Location = new Point(_vm.Bugs[i].GridX * CS + 1, _vm.Bugs[i].GridY * CS + 91);

        // Items visibility
        for (int i = 0; i < _vm.Items.Count && i < _itemUcs.Count; i++)
            _itemUcs[i].Visible = _vm.Items[i].IsActive;

        // HUD
        _lblScore.Text = _vm.Score.ToString("N0").Replace(",", " ");
        _lblBaies.Text = _vm.Smurf.BerriesEaten.ToString();

        int hp  = _vm.Smurf.Health;
        int max = _vm.Smurf.MaxHealth;
        int pct = max > 0 ? (int)(100f * hp / max) : 0;
        _hpFill.Width     = Math.Max(0, _hpBar.Width * pct / 100);
        _hpFill.BackColor = pct > 60 ? Color.FromArgb(50, 200, 80)
                          : pct > 30 ? Color.Orange
                          : Color.Crimson;
        _lblHpNum.Text = $"{hp} /\n{max}";

        _smurfUc.BringToFront();
        foreach (var b in _bugUcs) b.BringToFront();
    }

    // ── keyboard ─────────────────────────────────────────────────────────────
    protected override bool ProcessCmdKey(ref Message msg, Keys key)
    {
        Direction? d = key switch
        {
            Keys.Up    or Keys.Z or Keys.W => Direction.Up,
            Keys.Down  or Keys.S           => Direction.Down,
            Keys.Left  or Keys.Q or Keys.A => Direction.Left,
            Keys.Right or Keys.D           => Direction.Right,
            _ => null
        };
        if (d.HasValue) { _vm.MovePlayer(d.Value); return true; }
        return base.ProcessCmdKey(ref msg, key);
    }

    // ── end game ─────────────────────────────────────────────────────────────
    private void StopTimers() { _spiderTimer.Stop(); _bzzTimer.Stop(); _clockTimer.Stop(); }

    private void ShowGameOver()
    {
        StopTimers();
        SaveScore();
        using var dlg = new GameResultDialog(false, _vm.Score, _vm.Smurf.Name, _vm.ElapsedSeconds());
        dlg.ShowDialog(this);
        Close();
    }

    private void ShowVictory()
    {
        StopTimers();
        SaveScore();
        using var dlg = new GameResultDialog(true, _vm.Score, _vm.Smurf.Name, _vm.ElapsedSeconds());
        dlg.ShowDialog(this);
        Close();
    }

    private void SaveScore()
    {
        try { new GameRepository().SaveScore(_vm.BuildScore()); }
        catch { /* ignore if DB not available */ }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        StopTimers();
        base.OnFormClosed(e);
    }
}
