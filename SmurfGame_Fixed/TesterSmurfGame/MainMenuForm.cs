using SmurfGameBD.Data;
using SmurfGameBD.Services;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    /// <summary>
    /// Menu principal animé — forêt avec étoiles, nuages, arbres.
    /// Boutons : Jouer, Classement, Quitter.
    /// </summary>
    public class MainMenuForm : Form
    {
        private int _cloudX = -200;
        private int _starFrame;
        private readonly System.Windows.Forms.Timer _cloudTimer = new() { Interval = 40 };
        private readonly System.Windows.Forms.Timer _starTimer  = new() { Interval = 500 };

        private static Image? _treeImg, _mushImg, _rockImg, _stumpImg, _houseImg;

        public MainMenuForm()
        {
            // Ensure DB
            SmurfGameDbContext.EnsureCreated();

            Text            = "🍄 La Forêt Magique – SmurfGame";
            Size            = new Size(760, 600);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Color.FromArgb(12, 28, 12);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            DoubleBuffered  = true;

            LoadImages();
            BuildUI();

            _cloudTimer.Tick += (_, _) => { _cloudX = (_cloudX + 1) % (Width + 200); Invalidate(); };
            _starTimer.Tick  += (_, _) => { _starFrame++; Invalidate(); };
            _cloudTimer.Start(); _starTimer.Start();
        }

        private static void LoadImages()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            _treeImg  = LoadImg(dir, "tree.png");
            _mushImg  = LoadImg(dir, "mushroom_green.png");
            _rockImg  = LoadImg(dir, "rock.png");
            _stumpImg = LoadImg(dir, "stump.png");
            _houseImg = LoadImg(dir, "house.png");
        }

        private static Image? LoadImg(string dir, string file)
        {
            string p = Path.Combine(dir, file);
            try { return File.Exists(p) ? Image.FromStream(new MemoryStream(File.ReadAllBytes(p))) : null; }
            catch { return null; }
        }

        private void BuildUI()
        {
            var pnl = new Panel { Dock = DockStyle.Bottom, Height = 260, BackColor = Color.Transparent };

            Button MakeBtn(string text, Color c, EventHandler click)
            {
                var b = new Button
                {
                    Text      = text,
                    Width     = 340, Height = 58,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = c,
                    ForeColor = Color.White,
                    Font      = new Font("Segoe UI", 14, FontStyle.Bold),
                    Cursor    = Cursors.Hand,
                };
                b.FlatAppearance.BorderColor = Color.FromArgb(80, 255, 255, 255);
                b.FlatAppearance.BorderSize  = 1;
                b.Click += click;
                return b;
            }

            var btnPlay = MakeBtn("▶   JOUER",       Color.FromArgb(35, 130, 35), OnPlay);
            var btnLead = MakeBtn("🏆   CLASSEMENT", Color.FromArgb(35, 75, 160), OnLeaderboard);
            var btnQuit = MakeBtn("✖   QUITTER",     Color.FromArgb(130, 35, 35), (_, _) => Application.Exit());

            int cx = (760 - 340) / 2;
            btnPlay.Location = new Point(cx, 14);
            btnLead.Location = new Point(cx, 86);
            btnQuit.Location = new Point(cx, 158);

            pnl.Controls.AddRange(new Control[] { btnPlay, btnLead, btnQuit });
            Controls.Add(pnl);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Gradient ciel
            using var sky = new LinearGradientBrush(
                new Rectangle(0, 0, Width, 320),
                Color.FromArgb(8, 18, 55), Color.FromArgb(15, 65, 15),
                LinearGradientMode.Vertical);
            g.FillRectangle(sky, 0, 0, Width, 320);

            // Étoiles scintillantes
            var rng = new Random(42);
            for (int i = 0; i < 80; i++)
            {
                int x = rng.Next(Width); int y = rng.Next(210);
                int a = (_starFrame + i) % 2 == 0 ? 220 : 70;
                using var sb = new SolidBrush(Color.FromArgb(a, 255, 255, 230));
                g.FillEllipse(sb, x, y, 2, 2);
            }

            // Nuages animés
            DrawCloud(g, _cloudX,            55, 200);
            DrawCloud(g, (_cloudX + 350) % (Width + 200) - 200, 95, 140);

            // Sol
            using var gnd = new SolidBrush(Color.FromArgb(18, 90, 18));
            g.FillRectangle(gnd, 0, 260, Width, 80);

            // Ligne de forêt
            DrawForest(g);

            // Titre ombre
            string title = "LA FORÊT MAGIQUE";
            using var tf = new Font("Segoe UI Black", 34, FontStyle.Bold);
            var sz = g.MeasureString(title, tf);
            float tx = (Width - sz.Width) / 2f;
            g.DrawString(title, tf, new SolidBrush(Color.FromArgb(120, 0, 0, 0)), tx + 3, 35);
            using var gbr = new LinearGradientBrush(
                new RectangleF(tx, 32, sz.Width, sz.Height),
                Color.FromArgb(255, 255, 210), Color.FromArgb(255, 170, 0),
                LinearGradientMode.Vertical);
            g.DrawString(title, tf, gbr, tx, 32);

            // Sous-titre
            string sub = "🍄  Schtroumpfs & Forêt Magique  🍄";
            using var sf = new Font("Segoe UI", 12, FontStyle.Italic);
            var ss = g.MeasureString(sub, sf);
            g.DrawString(sub, sf, new SolidBrush(Color.FromArgb(180, 200, 255, 200)), (Width - ss.Width) / 2f, 82);

            // Version
            string ver = "SmurfGame Enhanced v2.0";
            using var vf = new Font("Segoe UI", 8f);
            g.DrawString(ver, vf, new SolidBrush(Color.FromArgb(100, 200, 255, 200)), 8, Height - 60);
        }

        private static void DrawCloud(Graphics g, int x, int y, int w)
        {
            using var b = new SolidBrush(Color.FromArgb(55, 200, 220, 255));
            g.FillEllipse(b, x,         y + 12, w / 2,  28);
            g.FillEllipse(b, x + w / 4, y,      w / 2,  38);
            g.FillEllipse(b, x + w / 2, y + 12, w / 2,  28);
        }

        private void DrawForest(Graphics g)
        {
            using var gnd2 = new SolidBrush(Color.FromArgb(22, 105, 22));
            g.FillRectangle(gnd2, 0, 252, Width, 18);

            int[]    xs   = { 20, 95, 180, 275, 370, 460, 555, 645 };
            Image?[] imgs = { _treeImg, _mushImg, _treeImg, _rockImg, _houseImg, _stumpImg, _treeImg, _mushImg };

            for (int i = 0; i < xs.Length; i++)
            {
                int x = xs[i];
                if (imgs[i] != null)
                {
                    int size = (i % 2 == 0) ? 52 : 36;
                    g.DrawImage(imgs[i]!, x, 230 - size / 2, size, size);
                }
                else
                {
                    DrawFallbackTree(g, x, 210);
                }
            }
        }

        private static void DrawFallbackTree(Graphics g, int x, int y)
        {
            using var trunk  = new SolidBrush(Color.FromArgb(90, 55, 18));
            g.FillRectangle(trunk, x + 10, y + 28, 12, 24);
            using var leaves = new SolidBrush(Color.FromArgb(28, 110, 28));
            g.FillEllipse(leaves, x,     y + 14, 32, 28);
            g.FillEllipse(leaves, x + 4, y + 4,  26, 28);
            g.FillEllipse(leaves, x + 8, y,      20, 24);
        }

        private void OnPlay(object? s, EventArgs e)
        {
            var sel = new CharacterSelectForm();
            if (sel.ShowDialog() == DialogResult.OK && sel.ChosenSmurf != null)
            {
                var game = new GameGridForm(sel.ChosenSmurf);
                game.FormClosed += (_, _) => Show();
                Hide(); game.Show();
            }
        }

        private void OnLeaderboard(object? s, EventArgs e)
            => new LeaderboardForm().ShowDialog();

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _cloudTimer.Dispose(); _starTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}
