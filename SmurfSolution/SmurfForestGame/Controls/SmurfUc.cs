using SmurfForestGame.Models;

namespace SmurfForestGame.Controls;

/// <summary>
/// UserControl Schtroumpf — pattern MarioControl.
/// 4 directions gérées par un dictionnaire d'images PNG.
/// CORRECTION : toutes les ressources GDI+ (Font, Brush, Pen) créées dans using().
/// Si l'image est absente → fallback dessiné sans exception.
/// </summary>
public partial class SmurfUc : UserControl
{
    private SmurfType _type = SmurfType.Hefty;
    private Direction _dir  = Direction.Right;
    private int       _frame;
    private Image?    _img;

    // Mapping (SmurfType, Direction) → nom de fichier PNG dans Resources/
    private static readonly Dictionary<(SmurfType, Direction), string> _map = new()
    {
        {(SmurfType.Hefty,     Direction.Right), "hefty_droite"},
        {(SmurfType.Hefty,     Direction.Left),  "hefty_gauche"},
        {(SmurfType.Hefty,     Direction.Up),    "hefty_haut"},
        {(SmurfType.Hefty,     Direction.Down),  "hefty_bas"},
        {(SmurfType.Hefty,     Direction.None),  "hefty_droite"},
        {(SmurfType.Brainy,    Direction.Right), "brainy_droite"},
        {(SmurfType.Brainy,    Direction.Left),  "brainy_gauche"},
        {(SmurfType.Brainy,    Direction.Up),    "brainy_haut"},
        {(SmurfType.Brainy,    Direction.Down),  "brainy_bas"},
        {(SmurfType.Brainy,    Direction.None),  "brainy_droite"},
        {(SmurfType.Smurfette, Direction.Right), "smurfette_droite"},
        {(SmurfType.Smurfette, Direction.Left),  "smurfette_gauche"},
        {(SmurfType.Smurfette, Direction.Up),    "smurfette_haut"},
        {(SmurfType.Smurfette, Direction.Down),  "smurfette_bas"},
        {(SmurfType.Smurfette, Direction.None),  "smurfette_droite"},
        {(SmurfType.Papa,      Direction.Right), "grandpa_droite"},
        {(SmurfType.Papa,      Direction.Left),  "grandpa_gauche"},
        {(SmurfType.Papa,      Direction.Up),    "grandpa_haut"},
        {(SmurfType.Papa,      Direction.Down),  "grandpa_bas"},
        {(SmurfType.Papa,      Direction.None),  "grandpa_droite"},
    };

    // Cache statique partagé (une seule lecture disque par image)
    private static readonly Dictionary<string, Image?> _cache = new();

    public SmurfType SmurfType { get => _type; set { _type = value; ReloadImage(); Invalidate(); } }
    public Direction Direction  { get => _dir;  set { _dir  = value; ReloadImage(); Invalidate(); } }

    private readonly System.Windows.Forms.Timer _anim;

    public SmurfUc()
    {
        InitializeComponent();
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint  |
                 ControlStyles.UserPaint, true);
        Size      = new Size(38, 38);
        BackColor = Color.Transparent;
        _anim = new System.Windows.Forms.Timer { Interval = 160 };
        _anim.Tick += (_, _) => { _frame = (_frame + 1) % 4; Invalidate(); };
        _anim.Start();
        ReloadImage();
    }

    private void ReloadImage()
    {
        if (!_map.TryGetValue((_type, _dir), out string? key))
            key = _map[(_type, Direction.Right)];
        if (!_cache.ContainsKey(key))
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", key + ".png");
            try   { _cache[key] = File.Exists(path) ? Image.FromFile(path) : null; }
            catch { _cache[key] = null; }
        }
        _img = _cache[key];
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        int bob = _frame % 2 == 1 ? 1 : 0;
        if (_img != null)
            g.DrawImage(_img, 0, bob, Width, Height - 1);
        else
            DrawFallback(g, bob);
    }

    private void DrawFallback(Graphics g, int bob)
    {
        bool left = _dir == Direction.Left;
        int  lo   = _frame switch { 1 => -2, 3 => 2, _ => 0 };

        using var body = new SolidBrush(Color.FromArgb(30, 144, 255));
        using var hatB = new SolidBrush(_type == SmurfType.Papa ? Color.Red : Color.White);

        g.FillEllipse(body, 5, 18 + bob, 22, 16);
        g.FillEllipse(body, 8,  5 + bob, 16, 16);
        g.FillPolygon(hatB, new Point[] { new(8, 12+bob), new(16, 1+bob), new(24, 12+bob) });
        g.FillRectangle(hatB, 6, 10+bob, 20, 4);

        int ex = left ? 9 : 15;
        g.FillEllipse(Brushes.White, ex, 9+bob, 5, 4);
        g.FillEllipse(Brushes.Black, ex+(left?1:2), 10+bob, 3, 3);

        switch (_type)
        {
            case SmurfType.Papa:     g.FillEllipse(Brushes.White, 8, 20+bob, 14, 7); break;
            case SmurfType.Hefty:    g.FillEllipse(Brushes.Red,   17,19+bob, 4, 3);  break;
            case SmurfType.Smurfette:g.FillEllipse(Brushes.Gold,  5,  8+bob,22, 9);  break;
        }

        using var legPen = new Pen(Color.FromArgb(30,144,255), 3f)
        {
            StartCap = System.Drawing.Drawing2D.LineCap.Round,
            EndCap   = System.Drawing.Drawing2D.LineCap.Round
        };
        g.DrawLine(legPen, 12, 32+bob, 10+lo, 37);
        g.DrawLine(legPen, 20, 32+bob, 22-lo, 37);
    }

    protected override void Dispose(bool disposing)
    { if (disposing) _anim.Dispose(); base.Dispose(disposing); }
}
