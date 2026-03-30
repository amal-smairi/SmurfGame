using SmurfForestGame.Models;
using SmurfForestGame.ViewModels;

namespace SmurfForestGame.Forms;

/// <summary>
/// Leaderboard screen – matches the SmurfForestGame(3) screenshot design exactly:
/// tabs at top, gold/silver/bronze card rows, avatar circles, score formula at bottom.
/// </summary>
public class LeaderboardForm : Form
{
    private readonly LeaderboardViewModel _vm = new();

    // Portrait image cache
    private static readonly Dictionary<SmurfType, Image?> _imgCache = new();

    private static Image? GetPortrait(SmurfType type)
    {
        if (_imgCache.TryGetValue(type, out Image? cached)) return cached;
        string prefix = type switch
        {
            SmurfType.Hefty     => "hefty",
            SmurfType.Brainy    => "brainy",
            SmurfType.Smurfette => "smurfette",
            SmurfType.Papa      => "grandpa",
            _ => "hefty"
        };
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", prefix + "_droite.png");
        Image? img = null;
        try { if (File.Exists(path)) img = Image.FromFile(path); } catch { }
        _imgCache[type] = img;
        return img;
    }

    public LeaderboardForm()
    {
        Text            = "La Forêt Magique – Classement";
        Size            = new Size(1000, 680);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = Color.FromArgb(18, 18, 18);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        DoubleBuffered  = true;

        BuildUI();
    }

    private void BuildUI()
    {
        // ── Top tab bar ───────────────────────────────────────────────────
        var tabPanel = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(1000, 52),
            BackColor = Color.FromArgb(25, 25, 25),
        };

        string[] tabs = { "Classement", "Architecture MVVM", "Déroulement du jeu" };
        int tx = 30;
        foreach (string tab in tabs)
        {
            bool isActive = tab == "Classement";
            var btn = new Button
            {
                Text      = tab,
                Location  = new Point(tx, 10),
                Size      = new Size(tab.Length * 9 + 20, 32),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10, isActive ? FontStyle.Regular : FontStyle.Regular),
                ForeColor = isActive ? Color.White : Color.FromArgb(130, 130, 125),
                BackColor = isActive ? Color.FromArgb(60, 60, 60) : Color.Transparent,
                Cursor    = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            tabPanel.Controls.Add(btn);
            tx += btn.Width + 10;
        }

        // Jouer button top-right
        var btnJouer = new Button
        {
            Text      = "Jouer ↗",
            Location  = new Point(900, 10),
            Size      = new Size(84, 32),
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 125),
            BackColor = Color.Transparent,
            Cursor    = Cursors.Hand,
        };
        btnJouer.FlatAppearance.BorderSize = 0;
        btnJouer.Click += (_, _) => Close();
        tabPanel.Controls.Add(btnJouer);
        Controls.Add(tabPanel);

        // ── Subtitle ──────────────────────────────────────────────────────
        var lblSub = new Label
        {
            Text      = "Sauvegardé en base de données via Entity Framework",
            Location  = new Point(16, 58),
            Size      = new Size(700, 24),
            Font      = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(140, 140, 135),
            BackColor = Color.Transparent,
        };
        Controls.Add(lblSub);

        // ── Score rows ────────────────────────────────────────────────────
        var scrollPanel = new Panel
        {
            Location   = new Point(10, 86),
            Size       = new Size(978, 500),
            BackColor  = Color.Transparent,
            AutoScroll = true,
        };

        int ry = 0;
        var scores = _vm.Scores;

        if (scores.Count == 0)
        {
            var lbl = new Label
            {
                Text      = "Aucun score enregistré. Joue une partie pour apparaître ici !",
                Location  = new Point(0, 40),
                Size      = new Size(978, 60),
                Font      = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(130, 130, 125),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            scrollPanel.Controls.Add(lbl);
        }
        else
        {
            for (int i = 0; i < scores.Count; i++)
            {
                var row = BuildScoreRow(scores[i], i + 1, scrollPanel.Width - 20);
                row.Location = new Point(0, ry);
                scrollPanel.Controls.Add(row);
                ry += row.Height + 8;
            }
        }

        Controls.Add(scrollPanel);

        // ── Score formula ─────────────────────────────────────────────────
        var formulaPanel = new Panel
        {
            Location  = new Point(10, 598),
            Size      = new Size(978, 42),
            BackColor = Color.FromArgb(30, 30, 28),
        };
        var lblFormula = new Label
        {
            Text      = "Score = (Baies × 100) + (Bugs tués × 200) + (Potions × 150) + Bonus de temps restant",
            Dock      = DockStyle.Fill,
            Font      = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(200, 200, 195),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(14, 0, 0, 0),
        };
        formulaPanel.Controls.Add(lblFormula);
        Controls.Add(formulaPanel);

        // ── OK button (for testing) ───────────────────────────────────────
        var btnOk = new Button
        {
            Text      = "OK",
            Location  = new Point(850, 610),
            Size      = new Size(120, 40),
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(60, 60, 60),
            Cursor    = Cursors.Hand,
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (_, _) => {
            new LeaderboardForm().ShowDialog();
            // Dispose current form
            Close();
        };
        Controls.Add(btnOk);
    }

    private Panel BuildScoreRow(Score score, int rank, int width)
    {
        bool isFirst = rank == 1;
        Color rowBg = isFirst
            ? Color.FromArgb(255, 245, 225) // gold tint for #1
            : Color.FromArgb(255, 255, 255);
        Color rowBorder = isFirst
            ? Color.FromArgb(240, 180, 60)
            : Color.FromArgb(220, 220, 215);

        var pnl = new Panel
        {
            Size      = new Size(width, 80),
            BackColor = rowBg,
        };
        pnl.Paint += (s, e) =>
        {
            using var pen = new Pen(rowBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
        };

        // ── Rank badge ────────────────────────────────────────────────────
        Color badgeBg = rank switch
        {
            1 => Color.FromArgb(210, 140, 30),
            2 => Color.FromArgb(140, 140, 140),
            3 => Color.FromArgb(180, 105, 60),
            _ => Color.FromArgb(80, 80, 80)
        };
        var badgePanel = new Panel
        {
            Location  = new Point(14, 24),
            Size      = new Size(34, 34),
            BackColor = Color.Transparent,
        };
        badgePanel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var b = new SolidBrush(badgeBg);
            g.FillEllipse(b, 0, 0, 33, 33);
            string rankStr = rank.ToString();
            using var f = new Font("Segoe UI", rank < 10 ? 12 : 10, FontStyle.Bold);
            var sz = g.MeasureString(rankStr, f);
            g.DrawString(rankStr, f, Brushes.White, (34 - sz.Width) / 2f, (34 - sz.Height) / 2f);
        };
        pnl.Controls.Add(badgePanel);

        // ── Avatar circle ────────────────────────────────────────────────
        Color avatarBg = score.SmurfType switch
        {
            SmurfType.Hefty     => Color.FromArgb(210, 230, 250),
            SmurfType.Brainy    => Color.FromArgb(225, 215, 255),
            SmurfType.Smurfette => Color.FromArgb(255, 215, 225),
            SmurfType.Papa      => Color.FromArgb(255, 235, 200),
            _ => Color.FromArgb(220, 220, 220)
        };
        Image? portrait = GetPortrait(score.SmurfType);

        var avatarPanel = new Panel
        {
            Location  = new Point(56, 16),
            Size      = new Size(48, 48),
            BackColor = Color.Transparent,
        };
        avatarPanel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            using var b = new SolidBrush(avatarBg);
            g.FillEllipse(b, 0, 0, 47, 47);
            if (portrait != null)
                g.DrawImage(portrait, 5, 5, 38, 38);
        };
        pnl.Controls.Add(avatarPanel);

        // ── Player name ────────────────────────────────────────────────
        Color nameColor = isFirst ? Color.FromArgb(160, 90, 10) : Color.FromArgb(30, 30, 30);
        var lblName = new Label
        {
            Text      = score.PlayerName,
            Location  = new Point(114, 14),
            Size      = new Size(320, 26),
            Font      = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = nameColor,
            BackColor = Color.Transparent,
        };
        pnl.Controls.Add(lblName);

        // ── Tags (smurf type + level) ─────────────────────────────────
        string smurfLabel = score.SmurfType switch
        {
            SmurfType.Hefty     => "Costaud",
            SmurfType.Brainy    => "À lunettes",
            SmurfType.Smurfette => "Schtroumpfette",
            SmurfType.Papa      => "Grand Schtroumpf",
            _ => "?"
        };
        AddTag(pnl, smurfLabel, 114, 44);
        AddTag(pnl, $"Niveau {(score.Points / 1000) + 1}", 114 + smurfLabel.Length * 7 + 22, 44);

        // ── Score value ───────────────────────────────────────────────
        Color scoreColor = isFirst ? Color.FromArgb(200, 120, 10) : Color.FromArgb(30, 30, 30);
        var lblScore = new Label
        {
            Text      = score.Points.ToString("N0").Replace(",", " "),
            Location  = new Point(width - 130, 20),
            Size      = new Size(120, 40),
            Font      = new Font("Segoe UI Black", 20, FontStyle.Bold),
            ForeColor = scoreColor,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
        };
        pnl.Controls.Add(lblScore);

        // ── Extra info (result + time) ─────────────────────────────────
        var lblResult = new Label
        {
            Text      = score.Won ? "✔ Gagné" : "✖ Perdu",
            Location  = new Point(width - 130, 54),
            Size      = new Size(120, 18),
            Font      = new Font("Segoe UI", 8.5f),
            ForeColor = score.Won ? Color.FromArgb(60, 170, 80) : Color.FromArgb(190, 50, 50),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
        };
        pnl.Controls.Add(lblResult);

        return pnl;
    }

    private static void AddTag(Panel parent, string text, int x, int y)
    {
        var tag = new Panel
        {
            Location  = new Point(x, y),
            Size      = new Size(text.Length * 7 + 16, 22),
            BackColor = Color.FromArgb(238, 238, 235),
        };
        tag.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(210, 210, 205), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, tag.Width - 1, tag.Height - 1);
        };
        var lbl = new Label
        {
            Text      = text,
            Dock      = DockStyle.Fill,
            Font      = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(80, 80, 75),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        tag.Controls.Add(lbl);
        parent.Controls.Add(tag);
    }
}
