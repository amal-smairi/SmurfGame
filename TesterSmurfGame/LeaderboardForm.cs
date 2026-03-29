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
    /// Tableau des scores — top 15 meilleurs joueurs avec médailles.
    /// </summary>
    public partial class LeaderboardForm : Form
    {
        public LeaderboardForm()
        {
            InitializeComponent();
            LoadScores();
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
                        Text      = "Aucun score enregistré pour l'instant.\nJouez une partie pour apparaître ici !",
                        Font      = new Font("Segoe UI", 11f, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        AutoSize  = false,
                        Size      = new Size(580, 60),
                        Location  = new Point(10, 80),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pnlScores.Controls.Add(empty);
                    return;
                }

                // En-tête colonnes
                AddRow(-1, "Rang", "Joueur", "Score", "Niveau", "HP", "Date", Color.FromArgb(40,40,80), Color.White, true);

                for (int i = 0; i < scores.Count; i++)
                {
                    var sr = scores[i];
                    Color bg = i switch
                    {
                        0 => Color.FromArgb(255, 245, 180),   // Or
                        1 => Color.FromArgb(235, 235, 240),   // Argent
                        2 => Color.FromArgb(255, 220, 190),   // Bronze
                        _ => i % 2 == 0 ? Color.FromArgb(245, 252, 240) : Color.White
                    };
                    Color fg = i < 3 ? Color.FromArgb(60, 40, 0) : Color.FromArgb(30, 30, 50);
                    bool bold = i < 3;
                    string rang = i switch { 0 => "🥇", 1 => "🥈", 2 => "🥉", _ => $"#{i+1}" };
                    AddRow(i, rang, sr.PlayerName, sr.Score.ToString("N0"),
                           $"Niv. {sr.Level}", $"{sr.HpRestant} HP",
                           sr.DatePartie.ToString("dd/MM/yy HH:mm"), bg, fg, bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des scores:\n{ex.Message}\n\nDétail: {ex.InnerException?.Message}", 
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddRow(int index, string rang, string name, string score,
            string level, string hp, string date, Color bg, Color fg, bool bold)
        {
            int rowH = index == -1 ? 30 : 36;
            int y    = index == -1 ? 0 : 30 + index * 36;

            var panel = new Panel
            {
                Location  = new Point(0, y),
                Size      = new Size(pnlScores.Width - 2, rowH),
                BackColor = bg
            };

            // Séparateur bas
            panel.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(40, 0, 0, 0), 1),
                    0, rowH-1, panel.Width, rowH-1);
            };

            FontStyle fs = bold ? FontStyle.Bold : FontStyle.Regular;
            float sz     = index == -1 ? 9f : 10f;
            var font     = new Font("Segoe UI", sz, fs);

            // Colonnes : rang(50), nom(170), score(90), niveau(70), hp(55), date(120)
            var cols = new[]
            {
                (rang,  50,  ContentAlignment.MiddleCenter),
                (name,  175, ContentAlignment.MiddleLeft),
                (score, 95,  ContentAlignment.MiddleRight),
                (level, 72,  ContentAlignment.MiddleCenter),
                (hp,    58,  ContentAlignment.MiddleCenter),
                (date,  125, ContentAlignment.MiddleCenter),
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
                // Score en couleur spéciale
                if (txt == score && index >= 0)
                    lbl.ForeColor = index == 0 ? Color.FromArgb(180,120,0)
                                  : index == 1 ? Color.FromArgb(80,80,100)
                                  : index == 2 ? Color.FromArgb(160,80,30)
                                  : Color.FromArgb(0,120,60);
                panel.Controls.Add(lbl);
                x += w;
            }

            pnlScores.Controls.Add(panel);
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadScores();

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Effacer tous les scores ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                GameManager.ClearScores();
                LoadScores();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
