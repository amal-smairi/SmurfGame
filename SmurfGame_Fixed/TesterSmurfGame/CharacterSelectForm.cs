using SmurfControlLibrary;
using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    /// <summary>
    /// Écran de sélection de personnage inspiré de SmurfForestGameV2.
    /// Cartes cliquables avec image, stats, description.
    /// Saisie du nom du joueur + bouton Jouer.
    /// </summary>
    public class CharacterSelectForm : Form
    {
        public Smurf? ChosenSmurf { get; private set; }

        private SmurfType _selectedType = SmurfType.Hefty;
        private readonly List<Panel> _cards = new();
        private Label _lblSelName  = null!;
        private Label _lblSelDesc  = null!;
        private TextBox _txtName   = null!;
        private Panel _barForce    = null!;
        private Panel _barVitesse  = null!;
        private Panel _barSante    = null!;
        private Label _lblForceV   = null!;
        private Label _lblVitesseV = null!;
        private Label _lblSanteV   = null!;
        private PictureBox _pbPreview = null!;

        // ── Données des personnages ──────────────────────────────────────
        private record SmurfInfo(
            SmurfType Type, string DisplayName, string Description,
            int MaxHp, int Force, int Vitesse);

        private static readonly SmurfInfo[] AllSmurfs =
        {
            new(SmurfType.Hefty,     "Costaud",       "200 HP · Fort · Résistant\nPrend 50% moins de dégâts", 200, 90, 30),
            new(SmurfType.Brainy,    "À Lunettes",    "100 HP · Ultra rapide\nTimer 60ms, bonus vitesse",     100, 40, 95),
            new(SmurfType.Smurfette, "Schtroumpfette","120 HP · Soins ×1.5\nBerries et potions renforcées",  120, 55, 65),
            new(SmurfType.Papa,      "Grand Schtroumpf","150 HP · Magie\nBlue Potion double effet",          150, 70, 50),
        };

        // ── Cache images ──────────────────────────────────────────────────
        private static readonly Dictionary<SmurfType, Image?> _imgCache = new();

        private static Image? LoadPortrait(SmurfType type)
        {
            if (_imgCache.TryGetValue(type, out var cached)) return cached;
            string prefix = type switch
            {
                SmurfType.Hefty     => "hefty",
                SmurfType.Brainy    => "brainy",
                SmurfType.Smurfette => "smurfette",
                SmurfType.Papa      => "grandpa",
                _                   => "smurf"
            };
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            foreach (var suf in new[] { "_droite", "_haut", "_bas" })
            {
                string p = Path.Combine(dir, prefix + suf + ".png");
                if (File.Exists(p))
                {
                    try
                    {
                        var img = Image.FromStream(new MemoryStream(File.ReadAllBytes(p)));
                        _imgCache[type] = img;
                        return img;
                    }
                    catch { }
                }
            }
            _imgCache[type] = null;
            return null;
        }

        public CharacterSelectForm()
        {
            Text            = "Choisir ton Schtroumpf — La Forêt Magique";
            Size            = new Size(940, 720);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Color.FromArgb(248, 248, 244);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            DoubleBuffered  = true;

            BuildUI();
            SelectSmurf(SmurfType.Hefty);
        }

        private void BuildUI()
        {
            // ── En-tête ─────────────────────────────────────────────────
            var lblGame = new Label
            {
                Text      = "LA FORÊT MAGIQUE",
                Location  = new Point(0, 18),
                Size      = new Size(940, 20),
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 130, 130),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            var lblTitle = new Label
            {
                Text      = "Choisis ton Schtroumpf",
                Location  = new Point(0, 38),
                Size      = new Size(940, 46),
                Font      = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 130, 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            var lblSub = new Label
            {
                Text      = "Chaque personnage a des statistiques différentes",
                Location  = new Point(0, 84),
                Size      = new Size(940, 24),
                Font      = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(150, 150, 145),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            // ── Cartes personnages ───────────────────────────────────────
            int cardW = 196, cardH = 240, cardSpacing = 216;
            int totalW = 4 * cardW + 3 * 20;
            int startX = (940 - totalW) / 2;
            int cardY  = 120;

            int cx = startX;
            foreach (var info in AllSmurfs)
            {
                var card = BuildCard(info, cardW, cardH);
                card.Location = new Point(cx, cardY);
                Controls.Add(card);
                _cards.Add(card);
                cx += cardSpacing;
            }

            // ── Panneau infos personnage sélectionné ─────────────────────
            int selY = cardY + cardH + 16;
            var selPanel = new Panel
            {
                Location  = new Point(20, selY),
                Size      = new Size(900, 86),
                BackColor = Color.White,
            };
            selPanel.Paint += PaintBordure;

            _pbPreview = new PictureBox
            {
                Location  = new Point(14, 14),
                Size      = new Size(56, 56),
                SizeMode  = PictureBoxSizeMode.Zoom,
            };
            selPanel.Controls.Add(_pbPreview);

            _lblSelName = new Label
            {
                Location  = new Point(80, 10),
                Size      = new Size(580, 30),
                Font      = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                BackColor = Color.Transparent,
            };
            _lblSelDesc = new Label
            {
                Location  = new Point(80, 42),
                Size      = new Size(580, 32),
                Font      = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 95),
                BackColor = Color.Transparent,
            };

            var btnJouer = new Button
            {
                Text      = "Jouer ↗",
                Location  = new Point(764, 20),
                Size      = new Size(122, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 130, 35),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor    = Cursors.Hand,
            };
            btnJouer.FlatAppearance.BorderSize = 0;
            btnJouer.Click += OnJouer;
            selPanel.Controls.AddRange(new Control[] { _pbPreview, _lblSelName, _lblSelDesc, btnJouer });
            Controls.Add(selPanel);

            // ── Stats barres ─────────────────────────────────────────────
            var statsPanel = new Panel
            {
                Location  = new Point(20, selY + 100),
                Size      = new Size(560, 110),
                BackColor = Color.White,
            };
            statsPanel.Paint += PaintBordure;
            AddStatRow(statsPanel, "Force",   Color.FromArgb(210, 55, 55),  10, 10,  ref _barForce,   ref _lblForceV);
            AddStatRow(statsPanel, "Vitesse", Color.FromArgb(60, 130, 230), 10, 44,  ref _barVitesse, ref _lblVitesseV);
            AddStatRow(statsPanel, "Santé",   Color.FromArgb(55, 175, 75),  10, 78,  ref _barSante,   ref _lblSanteV);
            Controls.Add(statsPanel);

            // ── Panneau HP spécial ────────────────────────────────────────
            var hpPanel = new Panel
            {
                Location  = new Point(596, selY + 100),
                Size      = new Size(324, 110),
                BackColor = Color.White,
            };
            hpPanel.Paint += PaintBordure;
            var lblHpTitle = new Label
            {
                Text      = "Points de vie de départ",
                Location  = new Point(14, 10),
                Size      = new Size(295, 20),
                Font      = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(130, 130, 125),
                BackColor = Color.Transparent,
            };
            hpPanel.Controls.Add(lblHpTitle);
            // Affichage HP des 4 smurfs
            int hy = 34;
            foreach (var info in AllSmurfs)
            {
                var lbl = new Label
                {
                    Text      = $"{GetEmoji(info.Type)} {info.DisplayName}: {info.MaxHp} HP",
                    Location  = new Point(14, hy),
                    Size      = new Size(295, 18),
                    Font      = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(60, 60, 60),
                    BackColor = Color.Transparent,
                    Tag       = info.Type
                };
                hpPanel.Controls.Add(lbl);
                hy += 19;
            }
            Controls.Add(hpPanel);

            // ── Nom du joueur ────────────────────────────────────────────
            var namePanel = new Panel
            {
                Location  = new Point(20, selY + 224),
                Size      = new Size(900, 76),
                BackColor = Color.White,
            };
            namePanel.Paint += PaintBordure;
            var lblNom = new Label
            {
                Text      = "Nom du joueur (sera enregistré dans le classement)",
                Location  = new Point(14, 10),
                Size      = new Size(870, 20),
                Font      = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(130, 130, 125),
                BackColor = Color.Transparent,
            };
            _txtName = new TextBox
            {
                Text        = "Schtroumpf",
                Location    = new Point(14, 34),
                Size        = new Size(870, 28),
                Font        = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.White,
            };
            namePanel.Controls.AddRange(new Control[] { lblNom, _txtName });
            Controls.Add(namePanel);

            Controls.AddRange(new Control[] { lblGame, lblTitle, lblSub });
        }

        private static void PaintBordure(object? s, PaintEventArgs e)
        {
            if (s is not Panel p) return;
            using var pen = new Pen(Color.FromArgb(220, 220, 215), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        }

        // ── Ligne stat ────────────────────────────────────────────────────
        private void AddStatRow(Panel parent, string label, Color color, int x, int y, ref Panel bar, ref Label valLbl)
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
                Size      = new Size(368, 12),
                BackColor = Color.FromArgb(228, 228, 225),
            };
            var fill = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(0, 12),
                BackColor = color,
            };
            track.Controls.Add(fill);
            bar = fill;

            var numLbl = new Label
            {
                Location  = new Point(x + 448, y + 2),
                Size      = new Size(38, 20),
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 75),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
            };
            valLbl = numLbl;
            parent.Controls.AddRange(new Control[] { lbl, track, numLbl });
        }

        // ── Construction carte ────────────────────────────────────────────
        private Panel BuildCard(SmurfInfo info, int w, int h)
        {
            Color avatarBg = info.Type switch
            {
                SmurfType.Hefty     => Color.FromArgb(210, 230, 250),
                SmurfType.Brainy    => Color.FromArgb(225, 215, 255),
                SmurfType.Smurfette => Color.FromArgb(255, 215, 225),
                SmurfType.Papa      => Color.FromArgb(255, 235, 200),
                _                   => Color.FromArgb(230, 230, 230)
            };

            var pnl = new Panel
            {
                Size      = new Size(w, h),
                BackColor = Color.FromArgb(248, 247, 242),
                Cursor    = Cursors.Hand,
                Tag       = info,
            };
            pnl.Paint += (s, e) =>
            {
                bool sel = _selectedType == info.Type;
                var  g   = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (sel)
                {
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

            // Avatar circulaire avec image
            var avatarPanel = new Panel
            {
                Location  = new Point((w - 72) / 2, 14),
                Size      = new Size(72, 72),
                BackColor = Color.Transparent,
            };
            avatarPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var b = new SolidBrush(avatarBg);
                g.FillEllipse(b, 0, 0, 71, 71);
                Image? img = LoadPortrait(info.Type);
                if (img != null)
                    g.DrawImage(img, 6, 6, 60, 60);
                else
                    DrawFallbackSmurf(g, info.Type);
            };

            // Emoji + nom
            var lblEmoji = new Label
            {
                Text      = GetEmoji(info.Type),
                Location  = new Point(4, 94),
                Size      = new Size(w - 8, 22),
                Font      = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(30, 30, 30),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            var lblName = new Label
            {
                Text      = info.DisplayName,
                Location  = new Point(4, 114),
                Size      = new Size(w - 8, 24),
                Font      = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            var lblHp = new Label
            {
                Text      = $"❤ {info.MaxHp} HP",
                Location  = new Point(4, 136),
                Size      = new Size(w - 8, 18),
                Font      = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(160, 30, 30),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            // Mini barres stat
            int sy = 160;
            AddMiniStat(pnl, "Force",   Color.FromArgb(210, 55, 55),  info.Force,   sy);
            AddMiniStat(pnl, "Vitesse", Color.FromArgb(60, 130, 230), info.Vitesse, sy + 22);

            pnl.Controls.AddRange(new Control[] { avatarPanel, lblEmoji, lblName, lblHp });

            void Click(object? s2, EventArgs e2)
            {
                SelectSmurf(info.Type);
                foreach (var c in _cards) c.Invalidate(true);
            }
            pnl.Click         += Click;
            avatarPanel.Click += Click;
            lblName.Click     += Click;
            lblEmoji.Click    += Click;
            lblHp.Click       += Click;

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
            int fillW = trackW * Math.Min(100, pct) / 100;
            var fill = new Panel { Location = new Point(0, 0), Size = new Size(fillW, 8), BackColor = color };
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

        // ── Sélection ──────────────────────────────────────────────────────
        private void SelectSmurf(SmurfType type)
        {
            _selectedType = type;
            var info = Array.Find(AllSmurfs, i => i.Type == type) ?? AllSmurfs[0];

            // Portrait preview
            var img = LoadPortrait(type);
            _pbPreview.Image = img;

            _lblSelName.Text = $"{GetEmoji(type)} {info.DisplayName} sélectionné";
            _lblSelDesc.Text = info.Description.Replace("\n", " — ");

            // Barres stats
            UpdateBar(_barForce,   _lblForceV,   info.Force);
            UpdateBar(_barVitesse, _lblVitesseV, info.Vitesse);
            UpdateBar(_barSante,   _lblSanteV,   info.MaxHp / 2);

            foreach (var c in _cards) c.Invalidate(true);
        }

        private static void UpdateBar(Panel fill, Label lbl, int pct)
        {
            if (fill.Parent == null) return;
            fill.Width = fill.Parent.Width * Math.Min(100, pct) / 100;
            lbl.Text   = pct.ToString();
        }

        private static string GetEmoji(SmurfType t) => t switch
        {
            SmurfType.Hefty     => "💪",
            SmurfType.Brainy    => "🤓",
            SmurfType.Smurfette => "🌸",
            SmurfType.Papa      => "🔮",
            _                   => "💙"
        };

        private static void DrawFallbackSmurf(Graphics g, SmurfType type)
        {
            using var skin = new SolidBrush(Color.FromArgb(30, 144, 255));
            g.FillEllipse(skin, 16, 20, 40, 34);
            g.FillEllipse(skin, 20, 8,  32, 28);
            Color hatColor = type == SmurfType.Papa ? Color.Crimson : Color.White;
            using var hat = new SolidBrush(hatColor);
            g.FillPolygon(hat, new Point[] { new(18, 22), new(36, 2), new(54, 22) });
        }

        // ── Jouer ─────────────────────────────────────────────────────────
        private void OnJouer(object? s, EventArgs e)
        {
            string name = string.IsNullOrWhiteSpace(_txtName.Text) ? "Schtroumpf" : _txtName.Text.Trim();

            // Reset DB, créer le smurf automatiquement selon le type
            GameManager.ResetGame();
            ChosenSmurf  = GameManager.AutoInitializeGame(_selectedType, name, 1);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
