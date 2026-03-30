using SmurfForestGame.Models;

namespace SmurfForestGame.Controls;

/// <summary>
/// Renders collectible items using real PNG images from Resources/.
/// Adds a gentle glow/pulsing animation. Falls back to drawn graphics.
/// </summary>
public class ItemUc : UserControl
{
    private ItemType _itemType;
    private int      _frame;
    private Image?   _img;

    private static readonly Dictionary<string, Image?> _cache = new();

    // Maps item types to image file names in Resources/
    private static string ImageKey(ItemType t) => t switch
    {
        ItemType.Berry        => "berry",
        ItemType.RedPotion    => "red_potion",
        ItemType.BluePotion   => "blue_potion",
        ItemType.Salsepareille=> "objectif",
        _ => "berry"
    };

    public ItemType ItemType
    {
        get => _itemType;
        set { _itemType = value; Reload(); Invalidate(); }
    }

    private readonly System.Windows.Forms.Timer _anim;

    public ItemUc()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint  |
                 ControlStyles.UserPaint, true);
        BackColor = Color.Transparent;
        Size      = new Size(28, 28);

        _anim = new System.Windows.Forms.Timer { Interval = 450 };
        _anim.Tick += (_, _) => { _frame = (_frame + 1) % 6; Invalidate(); };
        _anim.Start();
    }

    private void Reload()
    {
        string key = ImageKey(_itemType);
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

        // Pulse: scale slightly up/down over frames
        bool glow  = _frame % 2 == 0;
        int  pad   = glow ? 1 : 3;
        var  rect  = new Rectangle(pad, pad, Width - pad * 2, Height - pad * 2);

        if (_img != null)
        {
            // Glow halo for salsepareille
            if (_itemType == ItemType.Salsepareille)
            {
                int alpha = glow ? 90 : 40;
                using var glow2 = new SolidBrush(Color.FromArgb(alpha, 255, 215, 0));
                g.FillEllipse(glow2, 0, 0, Width, Height);
            }
            g.DrawImage(_img, rect);
        }
        else
        {
            DrawFallback(g, glow ? 2 : 0);
        }
    }

    private void DrawFallback(Graphics g, int glow)
    {
        switch (_itemType)
        {
            case ItemType.Berry:
                g.FillEllipse(new SolidBrush(Color.FromArgb(50, 200, 80)), 1+glow, 1+glow, 20-glow*2, 20-glow*2);
                g.FillEllipse(Brushes.LimeGreen, 3+glow, 3+glow, 16-glow*2, 16-glow*2);
                g.DrawLine(new Pen(Color.Green, 1.5f), 11, 2, 11, 6);
                break;
            case ItemType.RedPotion:
                DrawPotion(g, Color.Crimson, Color.Pink, glow);
                break;
            case ItemType.BluePotion:
                DrawPotion(g, Color.RoyalBlue, Color.LightBlue, glow);
                break;
            case ItemType.Salsepareille:
                g.FillEllipse(new SolidBrush(Color.FromArgb(80, 255, 215, 0)), 0, 0, 22, 22);
                g.FillEllipse(Brushes.Gold, 3+glow, 3+glow, 16-glow*2, 16-glow*2);
                g.DrawString("✦", new Font("Arial", 9, FontStyle.Bold), Brushes.DarkGoldenrod, 3, 4);
                break;
        }
    }

    private static void DrawPotion(Graphics g, Color main, Color shine, int glow)
    {
        Point[] bottle = { new(8,2), new(14,2), new(16,7), new(18,18), new(4,18), new(6,7) };
        g.FillPolygon(new SolidBrush(main), bottle);
        g.FillEllipse(new SolidBrush(Color.FromArgb(120, shine)), 6, 9, 6, 6);
        g.FillRectangle(Brushes.Silver, 7, 0, 8, 3);
        if (glow > 0) g.DrawPolygon(new Pen(shine, 1.5f), bottle);
    }

    protected override void Dispose(bool disposing) { if (disposing) _anim.Dispose(); base.Dispose(disposing); }
}
