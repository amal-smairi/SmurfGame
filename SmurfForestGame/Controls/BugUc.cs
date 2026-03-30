using SmurfForestGame.Models;

namespace SmurfForestGame.Controls;

/// <summary>
/// Renders bugs (Spider / BzzFly) using real PNG sprite images from Resources/.
/// Falls back to drawn graphics if image not found.
/// </summary>
public class BugUc : UserControl
{
    private BugType _bugType;
    private int     _frame;
    private Image?  _img;

    private static readonly Dictionary<string, Image?> _cache = new();

    public BugType BugType
    {
        get => _bugType;
        set { _bugType = value; Reload(); Invalidate(); }
    }

    private readonly System.Windows.Forms.Timer _anim;

    public BugUc()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint  |
                 ControlStyles.UserPaint, true);
        BackColor = Color.Transparent;
        Size      = new Size(34, 34);

        _anim = new System.Windows.Forms.Timer { Interval = 200 };
        _anim.Tick += (_, _) => { _frame = (_frame + 1) % 4; Invalidate(); };
        _anim.Start();
    }

    private void Reload()
    {
        string key = _bugType == BugType.Spider ? "spider" : "bzzfly";
        if (!_cache.ContainsKey(key))
        {
            string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", key + ".png");
            try { _cache[key] = File.Exists(p) ? Image.FromFile(p) : null; }
            catch { _cache[key] = null; }
        }
        _img = _cache[key];
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        int bob = _frame % 2 == 0 ? 0 : 1;

        if (_img != null)
        {
            // Draw with a subtle bob animation
            g.DrawImage(_img, 0, bob, Width, Height - 1);
        }
        else
        {
            if (_bugType == BugType.Spider) DrawSpider(g, bob);
            else                             DrawBzzFly(g, bob);
        }
    }

    private void DrawSpider(Graphics g, int bob)
    {
        g.FillEllipse(Brushes.DarkRed,   8, 10+bob, 12, 10);
        g.FillEllipse(Brushes.Firebrick,  9,  5+bob, 10,  8);
        g.FillEllipse(Brushes.Red, 10, 6+bob, 3, 3);
        g.FillEllipse(Brushes.Red, 15, 6+bob, 3, 3);
        using var pen = new Pen(Color.DarkRed, 1.5f);
        int lo = _frame % 2 == 0 ? 0 : 2;
        g.DrawLine(pen,  8, 14+bob,  1, 10+lo);
        g.DrawLine(pen,  8, 16+bob,  1, 17+lo);
        g.DrawLine(pen, 20, 14+bob, 27, 10+lo);
        g.DrawLine(pen, 20, 16+bob, 27, 17+lo);
        g.DrawLine(pen,  8, 12+bob,  2,  7+lo);
        g.DrawLine(pen, 20, 12+bob, 26,  7+lo);
    }

    private void DrawBzzFly(Graphics g, int bob)
    {
        using var wing = new SolidBrush(Color.FromArgb(140, 200, 200, 255));
        g.FillEllipse(wing,  1, 5+bob, 10, 7);
        g.FillEllipse(wing, 17, 5+bob, 10, 7);
        g.FillEllipse(Brushes.DarkViolet, 8, 9+bob, 12, 14);
        using var stripe = new Pen(Color.MediumPurple, 1.5f);
        g.DrawLine(stripe, 8, 13+bob, 20, 13+bob);
        g.DrawLine(stripe, 8, 17+bob, 20, 17+bob);
        g.FillEllipse(Brushes.Red, 10, 9+bob, 3, 3);
        g.FillEllipse(Brushes.Red, 15, 9+bob, 3, 3);
        g.DrawLine(new Pen(Color.DarkViolet, 2), 14, 23+bob, 14, 27+bob);
    }

    protected override void Dispose(bool disposing) { if (disposing) _anim.Dispose(); base.Dispose(disposing); }
}
