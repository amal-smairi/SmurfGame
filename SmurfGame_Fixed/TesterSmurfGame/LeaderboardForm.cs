using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    /// <summary>
    /// Tableau des scores — top 15 avec médailles, type de smurf, durée.
    /// </summary>
    public class LeaderboardForm : Form
    {
        private Panel pnlScores = null!;

        public LeaderboardForm()
        {
            Text            = "🏆 Classement – La Forêt Magique";
            Size            = new Size(760, 600);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Color.FromArgb(20, 28, 50);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            DoubleBuffered  = true;

            BuildUI();
            LoadScores();
        }

        private void BuildUI()
        {
            // Titre
            var lblTitle = new Label
            {
                Text      = "🏆  CLASSEMENT",
                Location  = new Point(0, 16),
                Size      = new Size(740, 42),
                Font      = new Font("Segoe UI Black", 22, FontStyle.Bold),
                ForeColor = Color.Gold,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            Controls.Add(lblTitle);

            // Panel scrollable pour les scores
            pnlScores = new Panel
            {
                Location    = new Point(14, 66),
                Size        = new Size(718, 440),
                BackColor   = Color.FromArgb(15, 22, 42),
                AutoScroll  = true,
            };
            Controls.Add(pnlScores);

            // Boutons
            var btnRefresh = MakeBtn("↺ Rafraîchir", Color.FromArgb(40, 80, 160), 14,  520);
            btnRefresh.Click += (s, e) => LoadScores();

            var btnClear = MakeBtn("🗑 Effacer scores", Color.FromArgb(140, 40, 40), 194, 520);
            btnClear.Click += (s, e) =>
            {
                if (MessageBox.Show("Effacer tous les scores ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                { GameManager.ClearScores(); LoadScores(); }
            };

            var btnClose = MakeBtn("✖ Fermer", Color.FromArgb(70, 70, 70), 374, 520);
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { btnRefresh, btnClear, btnClose });
        }

        private Button MakeBtn(string text, Color bg, int x, int y)
        {
            var b = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(170, 36),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor    = Cursors.Hand,
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void LoadScores()
        {
            try
            {
                pnlScores.Controls.Clear();
                var scores = GameManager.GetTopScores(15);

                if (scores.Count == 0)
                {
                    var empty = new Label
                    {
                        Text      = "Aucun score enregistré.\nJouez une partie pour apparaître ici !",
                        Font      = new Font("Segoe UI", 12f, FontStyle.Italic),
                        ForeColor = Color.FromArgb(160, 160, 180),
                        AutoSize  = false,
                        Size      = new Size(680, 80),
                        Location  = new Point(10, 60),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pnlScores.Controls.Add(empty);
                    return;
                }

                // En-tête
                AddRow(-1, "Rang", "Joueur", "Smurf", "Score", "Niv.", "Durée",
                       Color.FromArgb(40, 50, 100), Color.FromArgb(200, 200, 255), true);

                for (int i = 0; i < scores.Count; i++)
                {
                    var sr = scores[i];
                    Color bg = i switch
                    {
                        0 => Color.FromArgb(60, 50, 15),
                        1 => Color.FromArgb(45, 45, 55),
                        2 => Color.FromArgb(55, 35, 15),
                        _ => i % 2 == 0 ? Color.FromArgb(25, 30, 52) : Color.FromArgb(20, 25, 45)
                    };
                    Color fg = i < 3 ? Color.White : Color.FromArgb(200, 210, 230);
                    bool bold = i < 3;
                    string rang = i switch { 0 => "🥇", 1 => "🥈", 2 => "🥉", _ => $"#{i+1}" };

                    string smurfLabel = sr.TypeSmurf switch
                    {
                        SmurfType.Hefty     => "💪 Costaud",
                        SmurfType.Brainy    => "🤓 Lunettes",
                        SmurfType.Smurfette => "🌸 Schtroumpfette",
                        SmurfType.Papa      => "🔮 Grand S.",
                        _                   => "💙 Schtroumpf"
                    };

                    var ts = TimeSpan.FromSeconds(sr.DureeSecondes);
                    string duree = $"{ts.Minutes:D2}:{ts.Seconds:D2}";

                    AddRow(i, rang, sr.PlayerName, smurfLabel, sr.Score.ToString("N0"),
                           $"Niv.{sr.Level}", duree, bg, fg, bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement:\n{ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddRow(int index, string rang, string name, string smurf,
            string score, string level, string duree, Color bg, Color fg, bool bold)
        {
            int rowH = index == -1 ? 28 : 34;
            int y    = index == -1 ?  0 : 28 + index * 34;

            var panel = new Panel
            {
                Location  = new Point(0, y),
                Size      = new Size(pnlScores.Width - SystemInformation.VerticalScrollBarWidth - 2, rowH),
                BackColor = bg
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(30, 255, 255, 255), 1);
                e.Graphics.DrawLine(pen, 0, rowH-1, panel.Width, rowH-1);
            };

            FontStyle fs = bold ? FontStyle.Bold : FontStyle.Regular;
            float sz     = index == -1 ? 8.5f : 9.5f;
            var font     = new Font("Segoe UI", sz, fs);

            // Colonnes: rang(44), nom(150), smurf(130), score(90), niveau(55), durée(65)
            var cols = new[]
            {
                (rang,  44,  ContentAlignment.MiddleCenter),
                (name,  148, ContentAlignment.MiddleLeft),
                (smurf, 132, ContentAlignment.MiddleLeft),
                (score, 92,  ContentAlignment.MiddleRight),
                (level, 57,  ContentAlignment.MiddleCenter),
                (duree, 68,  ContentAlignment.MiddleCenter),
            };

            int x = 4;
            foreach (var (txt, w, align) in cols)
            {
                var lbl = new Label
                {
                    Text      = txt,
                    Font      = font,
                    ForeColor = fg,
                    Location  = new Point(x, 0),
                    Size      = new Size(w, rowH),
                    AutoSize  = false,
                    TextAlign = align
                };
                if (txt == score && index >= 0)
                    lbl.ForeColor = index == 0 ? Color.Gold
                                  : index == 1 ? Color.Silver
                                  : index == 2 ? Color.FromArgb(205, 127, 50)
                                  : Color.FromArgb(100, 200, 120);
                panel.Controls.Add(lbl);
                x += w;
            }
            pnlScores.Controls.Add(panel);
        }
    }
}
