using SmurfForestGame.Controls;
using SmurfForestGame.Models;
using SmurfForestGame.ViewModels;

namespace SmurfForestGame.Forms;

/// <summary>
/// Character selection screen – clean light design matching the SmurfForestGame(3) screenshots.
/// Cards with real sprite images, stat bars (Force/Vitesse/Santé), difficulty & player name.
/// Auto-selects Costaud (Hefty) by default. No form fields required – game starts directly.
/// </summary>
public class CharacterSelectForm : Form
{
    private readonly CharacterSelectViewModel _vm = new();
    public Smurf? ChosenSmurf { get; private set; }

    private readonly List<Panel>  _cards  = new();
    private          SmurfUc      _preview = new();
    private          Label        _lblSelName = new();
    private          Label        _lblSelDesc = new();

    // Stat bars (Force, Vitesse, Santé) for selected character
    private Panel _barForce   = new();
    private Panel _barVitesse = new();
    private Panel _barSante   = new();
    private Label _lblForceVal   = new();
    private Label _lblVitesseVal = new();
    private Label _lblSanteVal   = new();

    // Image cache for portrait images shown on cards
    private static readonly Dictionary<SmurfType, Image?> _portraitCache = new();
    private static readonly string[] _portraitDirs = { "droite" };

    private static Image? LoadPortrait(SmurfType type)
    {
        if (_portraitCache.TryGetValue(type, out Image? cached)) return cached;
        string prefix = type switch
        {
            SmurfType.Hefty     => "hefty",
            SmurfType.Brainy    => "brainy",
            SmurfType.Smurfette => "smurfette",
            SmurfType.Papa      => "grandpa",
            _ => "hefty"
        };
        // prefer _droite sprite for the portrait
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", prefix + "_droite.png");
        if (!File.Exists(path))
            path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", prefix + "_haut.png");
        Image? img = null;
        try { if (File.Exists(path)) img = Image.FromFile(path); } catch { }
        _portraitCache[type] = img;
        return img;
    }

    public CharacterSelectForm()
    {
        Text            = "La Forêt Magique – Choisir ton Schtroumpf";
        Size            = new Size(940, 720);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = Color.FromArgb(248, 248, 244);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        DoubleBuffered  = true;

        BuildUI();
        SelectSmurf(SmurfType.Hefty); // default selection
    }

    private void BuildUI()
    {
        // ── Sub-title at top ──────────────────────────────────────────────
        var lblGame = new Label
        {
            Text      = "LA FORÊT MAGIQUE",
            Location  = new Point(0, 22),
            Size      = new Size(940, 20),
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 130, 130),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        var lblTitle = new Label
        {
            Text      = "Choisis ton Schtroumpf",
            Location  = new Point(0, 42),
            Size      = new Size(940, 46),
            Font      = new Font("Segoe UI", 26, FontStyle.Bold),
            ForeColor = Color.FromArgb(220, 130, 20),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        var lblSub = new Label
        {
            Text      = "Chaque personnage a des stats différentes",
            Location  = new Point(0, 88),
            Size      = new Size(940, 24),
            Font      = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(150, 150, 145),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // ── Character cards ───────────────────────────────────────────────
        int cardW = 196, cardH = 240, cardSpacing = 216;
        int totalW = 4 * cardW + 3 * 20;
        int startX = (940 - totalW) / 2;
        int cardY  = 124;

        int cx = startX;
        foreach (var info in _vm.AllSmurfs)
        {
            var card = BuildCard(info, cardW, cardH);
            card.Location = new Point(cx, cardY);
            Controls.Add(card);
            _cards.Add(card);
            cx += cardSpacing;
        }

        // ── Selected info panel ───────────────────────────────────────────
        var selPanel = new Panel
        {
            Location  = new Point(20, cardY + cardH + 18),
            Size      = new Size(900, 88),
            BackColor = Color.White,
        };
        selPanel.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 220, 215), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, selPanel.Width - 1, selPanel.Height - 1);
        };

        _preview = new SmurfUc
        {
            Location = new Point(14, 14),
            Size     = new Size(52, 52),
        };
        selPanel.Controls.Add(_preview);

        _lblSelName = new Label
        {
            Location  = new Point(76, 10),
            Size      = new Size(500, 30),
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
        };
        _lblSelDesc = new Label
        {
            Location  = new Point(76, 42),
            Size      = new Size(600, 32),
            Font      = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(100, 100, 95),
            BackColor = Color.Transparent,
        };

        var btnJouer = new Button
        {
            Text      = "Jouer ↗",
            Location  = new Point(770, 22),
            Size      = new Size(116, 44),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 30, 30),
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            Cursor    = Cursors.Hand,
        };
        btnJouer.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 195);
        btnJouer.FlatAppearance.BorderSize  = 1;
        btnJouer.Click += OnJouer;

        selPanel.Controls.AddRange(new Control[] { _preview, _lblSelName, _lblSelDesc, btnJouer });
        Controls.Add(selPanel);

        // ── Stats panel with Force/Vitesse/Santé bars ─────────────────────
        var statsPanel = new Panel
        {
            Location  = new Point(20, cardY + cardH + 18 + 100),
            Size      = new Size(560, 110),
            BackColor = Color.White,
        };
        statsPanel.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 220, 215), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, statsPanel.Width - 1, statsPanel.Height - 1);
        };

        // Force
        AddStatRow(statsPanel, "Force",   Color.FromArgb(210, 55, 55),  10,  10, ref _barForce,   ref _lblForceVal);
        AddStatRow(statsPanel, "Vitesse", Color.FromArgb(60, 130, 230), 10,  46, ref _barVitesse, ref _lblVitesseVal);
        AddStatRow(statsPanel, "Santé",   Color.FromArgb(55, 175, 75),  10,  80, ref _barSante,   ref _lblSanteVal);

        Controls.Add(statsPanel);

        // ── Difficulty selector ───────────────────────────────────────────
        var diffPanel = new Panel
        {
            Location  = new Point(20, cardY + cardH + 18 + 222),
            Size      = new Size(430, 80),
            BackColor = Color.White,
        };
        diffPanel.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 220, 215), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, diffPanel.Width - 1, diffPanel.Height - 1);
        };

        var lblDiff = new Label
        {
            Text      = "Difficulté",
            Location  = new Point(14, 10),
            Size      = new Size(400, 18),
            Font      = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(130, 130, 125),
            BackColor = Color.Transparent,
        };
        var cmbDiff = new ComboBox
        {
            Location       = new Point(14, 32),
            Size           = new Size(400, 32),
            Font           = new Font("Segoe UI", 11),
            FlatStyle      = FlatStyle.Flat,
            DropDownStyle  = ComboBoxStyle.DropDownList,
            BackColor      = Color.White,
        };
        cmbDiff.Items.AddRange(new object[] {
            "Facile (grille -10 à 10)",
            "Moyen  (grille -15 à 15)",
            "Difficile (grille -20 à 20)"
        });
        cmbDiff.SelectedIndex = 0;

        diffPanel.Controls.AddRange(new Control[] { lblDiff, cmbDiff });
        Controls.Add(diffPanel);

        // ── Player name ───────────────────────────────────────────────────
        var namePanel = new Panel
        {
            Location  = new Point(460, cardY + cardH + 18 + 222),
            Size      = new Size(460, 80),
            BackColor = Color.White,
        };
        namePanel.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(220, 220, 215), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, namePanel.Width - 1, namePanel.Height - 1);
        };

        var lblNom = new Label
        {
            Text      = "Nom du joueur",
            Location  = new Point(14, 10),
            Size      = new Size(440, 18),
            Font      = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(130, 130, 125),
            BackColor = Color.Transparent,
        };
        var txtName = new TextBox
        {
            Text        = _vm.PlayerName,
            Location    = new Point(14, 32),
            Size        = new Size(430, 32),
            Font        = new Font("Segoe UI", 12),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor   = Color.White,
        };
        txtName.TextChanged += (_, _) => _vm.PlayerName = txtName.Text;

        namePanel.Controls.AddRange(new Control[] { lblNom, txtName });
        Controls.Add(namePanel);

        Controls.AddRange(new Control[] { lblGame, lblTitle, lblSub });
    }

    // ── Stat row helper ──────────────────────────────────────────────────────
    private void AddStatRow(Panel parent, string label, Color barColor, int x, int y, ref Panel bar, ref Label valLbl)
    {
        var lbl = new Label
        {
            Text      = label,
            Location  = new Point(x, y + 2),
            Size      = new Size(68, 20),
            Font      = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(130, 130, 125),
            BackColor = Color.Transparent,
        };
        var track = new Panel
        {
            Location  = new Point(x + 72, y + 5),
            Size      = new Size(380, 12),
            BackColor = Color.FromArgb(228, 228, 225),
        };
        var fill = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(0, 12),
            BackColor = barColor,
        };
        track.Controls.Add(fill);
        bar = fill;

        var numLbl = new Label
        {
            Location  = new Point(x + 458, y + 2),
            Size      = new Size(35, 20),
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(80, 80, 75),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
        };
        valLbl = numLbl;

        parent.Controls.AddRange(new Control[] { lbl, track, numLbl });
    }

    // ── Card builder ─────────────────────────────────────────────────────────
    private Panel BuildCard(SmurfInfo info, int w, int h)
    {
        bool isFirst = info.Type == SmurfType.Hefty; // default selected

        var pnl = new Panel
        {
            Size      = new Size(w, h),
            BackColor = Color.FromArgb(248, 247, 242),
            Cursor    = Cursors.Hand,
            Tag       = info,
        };
        pnl.Paint += (s, e) =>
        {
            bool sel = _vm.SelectedType == info.Type;
            var  g   = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (sel)
            {
                // Selected: white bg + green border
                g.FillRectangle(Brushes.White, 0, 0, pnl.Width, pnl.Height);
                using var selPen = new Pen(Color.FromArgb(60, 170, 90), 2.5f);
                g.DrawRectangle(selPen, 1, 1, pnl.Width - 3, pnl.Height - 3);
            }
            else
            {
                using var pen = new Pen(Color.FromArgb(215, 215, 210), 1);
                g.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        };

        // Portrait circle background
        Color avatarBg = info.Type switch
        {
            SmurfType.Hefty     => Color.FromArgb(210, 230, 250),
            SmurfType.Brainy    => Color.FromArgb(225, 215, 255),
            SmurfType.Smurfette => Color.FromArgb(255, 215, 225),
            SmurfType.Papa      => Color.FromArgb(255, 235, 200),
            _ => Color.FromArgb(230, 230, 230)
        };

        var avatarPanel = new Panel
        {
            Location  = new Point((w - 72) / 2, 14),
            Size      = new Size(72, 72),
            BackColor = avatarBg,
        };
        // Round the avatar panel
        avatarPanel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var b = new SolidBrush(avatarBg);
            g.FillEllipse(b, 0, 0, 71, 71);

            // Draw portrait image
            Image? img = LoadPortrait(info.Type);
            if (img != null)
                g.DrawImage(img, 6, 6, 60, 60);
            else
            {
                // Fallback smurf drawn
                using var skin = new SolidBrush(Color.FromArgb(30, 144, 255));
                g.FillEllipse(skin, 14, 18, 44, 35);
                g.FillEllipse(skin, 20, 8, 32, 30);
                using var hat = new SolidBrush(info.Type == SmurfType.Papa ? Color.Red : Color.White);
                g.FillPolygon(hat, new Point[] { new(20, 22), new(36, 4), new(52, 22) });
            }
        };

        // French name
        var lblName = new Label
        {
            Text      = info.DisplayName,
            Location  = new Point(4, 94),
            Size      = new Size(w - 8, 26),
            Font      = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        // English subtitle
        string enName = info.Type switch
        {
            SmurfType.Hefty     => "Hefty Smurf",
            SmurfType.Brainy    => "Brainy Smurf",
            SmurfType.Smurfette => "Smurfette",
            SmurfType.Papa      => "Papa Smurf",
            _ => ""
        };
        var lblEn = new Label
        {
            Text      = enName,
            Location  = new Point(4, 118),
            Size      = new Size(w - 8, 20),
            Font      = new Font("Segoe UI", 8),
            ForeColor = Color.FromArgb(160, 160, 155),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };

        // Mini stat bars on card
        int sy = 144;
        AddMiniStat(pnl, "Force",   Color.FromArgb(210, 55, 55),  CalcForce(info),   sy);
        AddMiniStat(pnl, "Vitesse", Color.FromArgb(60, 130, 230), CalcVitesse(info), sy + 26);
        AddMiniStat(pnl, "Santé",   Color.FromArgb(55, 175, 75),  CalcSante(info),   sy + 52);

        pnl.Controls.AddRange(new Control[] { avatarPanel, lblName, lblEn });

        void Click(object? s, EventArgs e2)
        {
            SelectSmurf(info.Type);
            foreach (var c in _cards) c.Invalidate(true);
        }
        pnl.Click         += Click;
        avatarPanel.Click += Click;
        lblName.Click     += Click;
        lblEn.Click       += Click;

        return pnl;
    }

    private void AddMiniStat(Panel parent, string label, Color color, int pct, int y)
    {
        int x = 10, trackW = parent.Width - 52;
        var lbl = new Label
        {
            Text      = label,
            Location  = new Point(x, y),
            Size      = new Size(46, 16),
            Font      = new Font("Segoe UI", 7),
            ForeColor = Color.FromArgb(140, 140, 135),
            BackColor = Color.Transparent,
        };
        var track = new Panel
        {
            Location  = new Point(x + 48, y + 3),
            Size      = new Size(trackW, 8),
            BackColor = Color.FromArgb(224, 224, 220),
        };
        var fill = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(trackW * pct / 100, 8),
            BackColor = color,
        };
        track.Controls.Add(fill);

        var numLbl = new Label
        {
            Text      = pct.ToString(),
            Location  = new Point(parent.Width - 36, y - 1),
            Size      = new Size(30, 16),
            Font      = new Font("Segoe UI", 7, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 100, 95),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
        };
        parent.Controls.AddRange(new Control[] { lbl, track, numLbl });
    }

    // ── Stat helpers: map smurf stats to 0-100 scale ──────────────────────
    private static int CalcForce(SmurfInfo i)   => i.Damage * 4;        // max 25*4=100
    private static int CalcVitesse(SmurfInfo i) => i.Speed * 45;        // speed 1-2 → 45-90
    private static int CalcSante(SmurfInfo i)   => i.MaxHp / 2;        // max 200/2=100

    // ── Selection logic ───────────────────────────────────────────────────
    private void SelectSmurf(SmurfType type)
    {
        _vm.SelectedType = type;
        var info = _vm.SelectedInfo;

        _preview.SmurfType = type;

        _lblSelName.Text = $"{info.DisplayName} sélectionné";
        _lblSelDesc.Text = info.Description.Replace("\n", " — ");

        // Update big stat bars
        int force   = CalcForce(info);
        int vitesse = CalcVitesse(info);
        int sante   = CalcSante(info);

        // Find the stat panel (3rd panel from bottom)
        UpdateBigStatBar(_barForce,   _lblForceVal,   force);
        UpdateBigStatBar(_barVitesse, _lblVitesseVal, vitesse);
        UpdateBigStatBar(_barSante,   _lblSanteVal,   sante);

        foreach (var c in _cards) c.Invalidate(true);
    }

    private static void UpdateBigStatBar(Panel fill, Label valLbl, int pct)
    {
        if (fill.Parent == null) return;
        fill.Width    = fill.Parent.Width * pct / 100;
        valLbl.Text   = pct.ToString();
    }

    // ── Play ──────────────────────────────────────────────────────────────
    private void OnJouer(object? s, EventArgs e)
    {
        ChosenSmurf  = _vm.CreateSmurf();
        DialogResult = DialogResult.OK;
        Close();
    }
}
