using SmurfForestGame.Controls;
using SmurfForestGame.Data;
using SmurfForestGame.Models;
using SmurfForestGame.ViewModels;

namespace SmurfForestGame.Forms;

public class GameForm : Form
{
    private readonly GameViewModel _vm;
    private readonly System.Windows.Forms.Timer _spT = new() { Interval = 620 };
    private readonly System.Windows.Forms.Timer _bzT = new() { Interval = 280 };
    private readonly System.Windows.Forms.Timer _clT = new() { Interval = 1000 };

    private Label  _lblScore = new(), _lblBaies = new(), _lblTime = new(), _lblHpNum = new();
    private Panel  _mazePanel = new(), _hpBar = new(), _hpFill = new();
    private SmurfUc _smurfUc = new();
    private readonly List<BugUc>  _bugUcs  = new();
    private readonly List<ItemUc> _itemUcs = new();

    private const int CS = GameViewModel.CellSize;

    private static readonly string[] _wallKeys = {"tree","rock","stump","mushroom_green","mushroom_red","mushroom_blue","fence"};
    private static readonly Dictionary<string,Image?> _imgCache = new();
    private readonly int[,] _wallVar;

    private static readonly Color[] _floor =
    { Color.FromArgb(235,245,220), Color.FromArgb(228,240,215), Color.FromArgb(240,248,225) };

    public GameForm(Smurf smurf)
    {
        _vm = new GameViewModel(smurf);
        Text = $"La Foret Magique - {smurf.Name}";
        Size = new Size(GameViewModel.MazeCols*CS+26, GameViewModel.MazeRows*CS+150);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18,18,18); FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false; KeyPreview = true; DoubleBuffered = true;

        _wallVar = new int[GameViewModel.MazeRows, GameViewModel.MazeCols];
        for (int r=0;r<GameViewModel.MazeRows;r++)
            for (int c=0;c<GameViewModel.MazeCols;c++)
                _wallVar[r,c]=(r*7+c*13+r+c)%_wallKeys.Length;

        PreloadImages();
        BuildHud(); BuildMaze(); BuildStatusBar(); BuildSprites();

        _vm.BoardChanged += (_, _) => Invoke(RefreshAll);
        _vm.OnGameOver   += (_, _) => Invoke(ShowGameOver);
        _vm.OnGameWon    += (_, _) => Invoke(ShowVictory);
        _spT.Tick += (_, _) => _vm.TickSpiders();
        _bzT.Tick += (_, _) => _vm.TickBzzFlies();
        _clT.Tick += (_, _) => RefreshClock();
        _spT.Start(); _bzT.Start(); _clT.Start();
    }

    private static void PreloadImages()
    {
        foreach (var n in _wallKeys) TryLoad(n);
        TryLoad("house"); TryLoad("objectif");
    }

    private static void TryLoad(string key)
    {
        if (_imgCache.ContainsKey(key)) return;
        string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", key+".png");
        try   { _imgCache[key] = File.Exists(p) ? Image.FromFile(p) : null; }
        catch { _imgCache[key] = null; }
    }

    private void BuildHud()
    {
        var hud = new Panel { Dock=DockStyle.Top, Height=90, BackColor=Color.White };
        hud.Paint += (s,e) => { using var p=new Pen(Color.FromArgb(220,220,215),1); e.Graphics.DrawLine(p,0,hud.Height-1,hud.Width,hud.Height-1); };

        Label LH(string t, int x, int y, float fs=7, FontStyle fst=FontStyle.Bold, Color? col=null) =>
            new() { Text=t, Location=new Point(x,y), Size=new Size(140,20),
                Font=new Font("Segoe UI",fs,fst), ForeColor=col??Color.FromArgb(130,130,130),
                BackColor=Color.Transparent };

        hud.Controls.Add(LH("JOUEUR",16,10));
        hud.Controls.Add(LH(_vm.Smurf.Name,16,26,14,FontStyle.Bold,Color.FromArgb(30,30,30)));
        hud.Controls.Add(LH("SANTE",170,10));

        _hpBar = new Panel { Location=new Point(170,30), Size=new Size(160,10), BackColor=Color.FromArgb(220,220,220) };
        _hpFill = new Panel { Location=new Point(0,0), Size=new Size(160,10), BackColor=Color.FromArgb(50,200,80) };
        _hpBar.Controls.Add(_hpFill);
        _lblHpNum = new Label { Location=new Point(170,42), Size=new Size(160,36),
            Font=new Font("Segoe UI",9), ForeColor=Color.FromArgb(90,90,90),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter };

        hud.Controls.Add(LH("SCORE",350,10));
        _lblScore = new Label { Location=new Point(350,26), Size=new Size(100,38),
            Font=new Font("Segoe UI Black",20,FontStyle.Bold), ForeColor=Color.FromArgb(220,130,20),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter };

        hud.Controls.Add(LH("BAIES",465,10));
        _lblBaies = new Label { Location=new Point(465,26), Size=new Size(70,38),
            Font=new Font("Segoe UI Black",20,FontStyle.Bold), ForeColor=Color.FromArgb(30,30,30),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter };

        hud.Controls.Add(LH("TEMPS",550,10));
        _lblTime = new Label { Location=new Point(550,26), Size=new Size(90,38),
            Font=new Font("Segoe UI Black",14,FontStyle.Bold), ForeColor=Color.FromArgb(30,30,30),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter };

        var btnMenu = new Button { Text="Menu", Location=new Point(GameViewModel.MazeCols*CS-80,26),
            Size=new Size(70,34), FlatStyle=FlatStyle.Flat, BackColor=Color.White,
            ForeColor=Color.FromArgb(50,50,50), Font=new Font("Segoe UI",10,FontStyle.Bold), Cursor=Cursors.Hand };
        btnMenu.FlatAppearance.BorderColor=Color.FromArgb(200,200,200); btnMenu.FlatAppearance.BorderSize=1;
        btnMenu.Click += (_, _) =>
        {
            StopTimers();
            if (MessageBox.Show("Quitter la partie ?","Menu",MessageBoxButtons.YesNo)==DialogResult.Yes) Close();
            else { _spT.Start(); _bzT.Start(); _clT.Start(); }
        };

        hud.Controls.AddRange(new Control[]{_hpBar,_lblHpNum,_lblScore,_lblBaies,_lblTime,btnMenu});
        Controls.Add(hud);
    }

    private void RefreshClock()
    {
        var ts = TimeSpan.FromSeconds(_vm.ElapsedSeconds());
        _lblTime.Text = $"{ts.Minutes:D2}:{ts.Seconds:D2}";
    }

    private void BuildMaze()
    {
        _mazePanel = new Panel { Location=new Point(0,90),
            Size=new Size(GameViewModel.MazeCols*CS,GameViewModel.MazeRows*CS), BackColor=Color.FromArgb(18,18,18) };
        _mazePanel.Paint += DrawMaze;
        Controls.Add(_mazePanel);
    }

    private void DrawMaze(object? s, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

        for (int r=0;r<GameViewModel.MazeRows;r++)
        {
            for (int c=0;c<GameViewModel.MazeCols;c++)
            {
                int v = GameViewModel.MazeMap[r,c];
                var rc = new Rectangle(c*CS, r*CS, CS, CS);

                if (v == 1)
                {
                    using var wb = new SolidBrush(Color.FromArgb(56,115,56));
                    g.FillRectangle(wb, rc);
                    string key = _wallKeys[_wallVar[r,c]];
                    if (_imgCache.TryGetValue(key, out Image? img) && img!=null)
                        g.DrawImage(img, rc.X+2, rc.Y+2, CS-4, CS-4);
                    else
                    {
                        using var lb = new SolidBrush(Color.FromArgb(40,150,40));
                        g.FillEllipse(lb, rc.X+4,rc.Y+2,14,14); g.FillEllipse(lb,rc.X+10,rc.Y,18,18);
                    }
                }
                else
                {
                    using var fb = new SolidBrush(_floor[(r+c)%_floor.Length]);
                    g.FillRectangle(fb, rc);
                    using var gp = new Pen(Color.FromArgb(15,0,0,0)); g.DrawRectangle(gp,rc);

                    if (v == 2)
                    {
                        using var sb = new SolidBrush(Color.FromArgb(180,210,245,255)); g.FillRectangle(sb,rc);
                        if (_imgCache.TryGetValue("house", out var hi) && hi!=null)
                            g.DrawImage(hi, rc.X+4,rc.Y+4,CS-8,CS-8);
                    }
                    else if (v == 3)
                    {
                        using var gb = new SolidBrush(Color.FromArgb(255,252,210)); g.FillRectangle(gb,rc);
                        if (_imgCache.TryGetValue("objectif", out var oi) && oi!=null)
                            g.DrawImage(oi, rc.X+3,rc.Y+3,CS-6,CS-6);
                        else
                        {
                            // CORRECTION: Font dans using()
                            using var stf = new Font(FontFamily.GenericSansSerif, 14f, FontStyle.Bold);
                            g.DrawString("*", stf, Brushes.Gold, rc.X+8, rc.Y+8);
                        }
                    }
                }
            }
        }
    }

    private void BuildStatusBar()
    {
        var bar = new Panel { Dock=DockStyle.Bottom, Height=52, BackColor=Color.FromArgb(245,245,240) };
        bar.Paint += (s,e) => { using var p=new Pen(Color.FromArgb(210,210,205),1); e.Graphics.DrawLine(p,0,0,bar.Width,0); };
        bar.Controls.Add(new Label { Text="Touches : fleches ou ZQSD.  🍃 Berry  🔴 RedPotion  🔵 BluePotion  🕷 Spider  🦟 BzzFly  ✦ Salsepareille = VICTOIRE",
            Dock=DockStyle.Fill, Font=new Font("Segoe UI",8.5f), ForeColor=Color.FromArgb(90,90,90),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(12,0,0,0) });
        Controls.Add(bar);
    }

    private void BuildSprites()
    {
        _smurfUc = new SmurfUc { SmurfType=_vm.Smurf.SmurfType,
            Location=new Point(_vm.Smurf.GridX*CS, _vm.Smurf.GridY*CS+90), Size=new Size(CS,CS) };
        Controls.Add(_smurfUc); _smurfUc.BringToFront();

        foreach (var bug in _vm.Bugs)
        {
            var uc = new BugUc { BugType=bug.BugType,
                Location=new Point(bug.GridX*CS+1, bug.GridY*CS+91), Size=new Size(CS-2,CS-2) };
            _bugUcs.Add(uc); Controls.Add(uc); uc.BringToFront();
        }

        foreach (var item in _vm.Items)
        {
            var uc = new ItemUc { ItemType=item.ItemType,
                Location=new Point(item.GridX*CS+4, item.GridY*CS+94), Size=new Size(CS-8,CS-8), Visible=item.IsActive };
            _itemUcs.Add(uc); Controls.Add(uc);
        }

        _smurfUc.BringToFront(); foreach (var b in _bugUcs) b.BringToFront();
    }

    private void RefreshAll()
    {
        _smurfUc.Location  = new Point(_vm.Smurf.GridX*CS, _vm.Smurf.GridY*CS+90);
        _smurfUc.Direction = _vm.CurrentDirection;

        for (int i=0;i<_vm.Bugs.Count && i<_bugUcs.Count;i++)
            _bugUcs[i].Location = new Point(_vm.Bugs[i].GridX*CS+1, _vm.Bugs[i].GridY*CS+91);

        for (int i=0;i<_vm.Items.Count && i<_itemUcs.Count;i++)
            _itemUcs[i].Visible = _vm.Items[i].IsActive;

        _lblScore.Text = _vm.Score.ToString();
        _lblBaies.Text = _vm.Smurf.BerriesEaten.ToString();

        int hp=_vm.Smurf.Health, max=_vm.Smurf.MaxHealth;
        int pct = max>0 ? (int)(100f*hp/max) : 0;
        _hpFill.Width    = Math.Max(0, _hpBar.Width*pct/100);
        _hpFill.BackColor= pct>60?Color.FromArgb(50,200,80):pct>30?Color.Orange:Color.Crimson;
        _lblHpNum.Text   = $"{hp} / {max}";

        _smurfUc.BringToFront(); foreach (var b in _bugUcs) b.BringToFront();
    }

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

    private void StopTimers() { _spT.Stop(); _bzT.Stop(); _clT.Stop(); }

    private void ShowGameOver()
    {
        StopTimers(); SaveScore();
        using var dlg = new GameResultDialog(false, _vm.Score, _vm.Smurf.Name, _vm.ElapsedSeconds());
        dlg.ShowDialog(this); Close();
    }

    private void ShowVictory()
    {
        StopTimers(); SaveScore();
        using var dlg = new GameResultDialog(true, _vm.Score, _vm.Smurf.Name, _vm.ElapsedSeconds());
        dlg.ShowDialog(this); Close();
    }

    private void SaveScore()
    {
        try { new GameRepository().SaveScore(_vm.BuildScore()); } catch { }
    }

    protected override void OnFormClosed(FormClosedEventArgs e) { StopTimers(); base.OnFormClosed(e); }
}
