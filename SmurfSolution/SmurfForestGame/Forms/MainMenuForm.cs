using SmurfForestGame.Data;

namespace SmurfForestGame.Forms;

public class MainMenuForm : Form
{
    private int _cloudX = -200, _starFrame;
    private readonly System.Windows.Forms.Timer _cloud = new() { Interval = 40 };
    private readonly System.Windows.Forms.Timer _star  = new() { Interval = 500 };

    private static readonly Dictionary<string, Image?> _imgs = new();

    public MainMenuForm()
    {
        using var ctx = new ForestGameContext();
        ctx.Database.EnsureCreated();

        Text = "La Foret Magique"; Size = new Size(760, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(12,28,12);
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; DoubleBuffered = true;

        foreach (var n in new[]{"tree","mushroom_green","rock","stump"}) LoadImg(n);
        BuildUI();
        _cloud.Tick += (_, _) => { _cloudX = (_cloudX+1)%(Width+200); Invalidate(); };
        _star.Tick  += (_, _) => { _starFrame++; Invalidate(); };
        _cloud.Start(); _star.Start();
    }

    private static void LoadImg(string n)
    {
        if (_imgs.ContainsKey(n)) return;
        string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", n+".png");
        try   { _imgs[n] = File.Exists(p) ? Image.FromFile(p) : null; }
        catch { _imgs[n] = null; }
    }

    private void BuildUI()
    {
        var pnl = new Panel { Dock = DockStyle.Bottom, Height = 260, BackColor = Color.Transparent };

        Button Btn(string txt, Color c, EventHandler h)
        {
            var b = new Button { Text=txt, Width=340, Height=54, FlatStyle=FlatStyle.Flat,
                BackColor=c, ForeColor=Color.White, Font=new Font("Segoe UI",13,FontStyle.Bold), Cursor=Cursors.Hand };
            b.FlatAppearance.BorderColor = Color.FromArgb(60,255,255,255);
            b.FlatAppearance.BorderSize  = 1; b.Click += h; return b;
        }

        var bPlay = Btn("▶   JOUER",        Color.FromArgb(35,130,35),  OnPlay);
        var bLead = Btn("🏆   CLASSEMENT",  Color.FromArgb(35,75,160),  OnLeaderboard);
        var bQuit = Btn("✖   QUITTER",      Color.FromArgb(130,35,35),  (_, _) => Application.Exit());

        int cx = (760-340)/2;
        bPlay.Location = new Point(cx, 10); bLead.Location = new Point(cx, 76); bQuit.Location = new Point(cx,150);
        pnl.Controls.AddRange(new Control[]{ bPlay, bLead, bQuit });
        Controls.Add(pnl);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

        using var sky = new System.Drawing.Drawing2D.LinearGradientBrush(
            new Rectangle(0,0,Width,310), Color.FromArgb(8,18,55), Color.FromArgb(15,65,15),
            System.Drawing.Drawing2D.LinearGradientMode.Vertical);
        g.FillRectangle(sky, 0, 0, Width, 310);

        var rng = new Random(42);
        for (int i = 0; i < 70; i++)
        {
            int a = (_starFrame+i)%2==0 ? 210 : 80;
            using var sb = new SolidBrush(Color.FromArgb(a,255,255,230));
            g.FillEllipse(sb, rng.Next(Width), rng.Next(200), 2, 2);
        }

        DrawCloud(g, _cloudX, 55, 200);
        DrawCloud(g, (_cloudX+350)%(Width+200)-200, 95, 140);

        using var gnd = new SolidBrush(Color.FromArgb(18,90,18));
        g.FillRectangle(gnd, 0, 260, Width, 60);

        // Forest
        int[] xs = {20,95,180,275,370,460,555,645};
        string[] names = {"tree","mushroom_green","tree","rock","tree","stump","tree","mushroom_green"};
        for (int i = 0; i < xs.Length; i++)
        {
            var img = _imgs.GetValueOrDefault(names[i]);
            if (img != null) { int sz = i%2==0?52:36; g.DrawImage(img, xs[i], 235-sz/2, sz, sz); }
            else DrawTree(g, xs[i], 215);
        }

        // Title — CORRECTION : Font dans using()
        string title = "LA FORET MAGIQUE";
        using var tf = new Font("Segoe UI Black", 34, FontStyle.Bold);
        var sz2 = g.MeasureString(title, tf);
        float tx = (Width-sz2.Width)/2f;
        using var shadow = new SolidBrush(Color.FromArgb(120,0,0,0));
        g.DrawString(title, tf, shadow, tx+3, 35);
        using var gbr = new System.Drawing.Drawing2D.LinearGradientBrush(
            new RectangleF(tx,32,sz2.Width,sz2.Height),
            Color.FromArgb(255,255,210), Color.FromArgb(255,170,0),
            System.Drawing.Drawing2D.LinearGradientMode.Vertical);
        g.DrawString(title, tf, gbr, tx, 32);

        string sub = "Schtroumpfs & Foret Magique";
        using var sf = new Font("Segoe UI", 12, FontStyle.Italic);
        var ss = g.MeasureString(sub, sf);
        using var subBrush = new SolidBrush(Color.FromArgb(180,200,255,200));
        g.DrawString(sub, sf, subBrush, (Width-ss.Width)/2f, 82);
    }

    private static void DrawCloud(Graphics g, int x, int y, int w)
    {
        using var b = new SolidBrush(Color.FromArgb(55,200,220,255));
        g.FillEllipse(b, x, y+12, w/2, 28); g.FillEllipse(b, x+w/4, y, w/2, 38); g.FillEllipse(b, x+w/2, y+12, w/2, 28);
    }

    private static void DrawTree(Graphics g, int x, int y)
    {
        using var trunk  = new SolidBrush(Color.FromArgb(90,55,18));
        using var leaves = new SolidBrush(Color.FromArgb(28,110,28));
        g.FillRectangle(trunk,  x+10,y+28,12,24);
        g.FillEllipse(leaves,x,y+14,32,28); g.FillEllipse(leaves,x+4,y+4,26,28); g.FillEllipse(leaves,x+8,y,20,24);
    }

    private void OnPlay(object? s, EventArgs e)
    {
        var sel = new CharacterSelectForm();
        if (sel.ShowDialog() == DialogResult.OK && sel.ChosenSmurf != null)
        {
            var game = new GameForm(sel.ChosenSmurf);
            game.FormClosed += (_, _) => Show();
            Hide(); game.Show();
        }
    }

    private void OnLeaderboard(object? s, EventArgs e) => new LeaderboardForm().ShowDialog();

    protected override void OnFormClosed(FormClosedEventArgs e)
    { _cloud.Dispose(); _star.Dispose(); base.OnFormClosed(e); }
}
