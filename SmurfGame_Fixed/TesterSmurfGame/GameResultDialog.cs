using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmurfGameBD.Model;

namespace TesterSmurfGame
{
    /// <summary>
    /// Dialogue de résultat de partie — victoire (bordure dorée) ou défaite (bordure rouge).
    /// Affiche joueur, type de Smurf, score, durée.
    /// </summary>
    public class GameResultDialog : Form
    {
        public GameResultDialog(bool won, int score, string player, SmurfType smurfType, int seconds)
        {
            var ts = TimeSpan.FromSeconds(seconds);

            FormBorderStyle = FormBorderStyle.None;
            Size            = new Size(500, 360);
            StartPosition   = FormStartPosition.CenterParent;
            BackColor       = won ? Color.FromArgb(10, 50, 10) : Color.FromArgb(50, 10, 10);
            DoubleBuffered  = true;

            Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(won ? Color.Gold : Color.Crimson, 3);
                g.DrawRectangle(pen, 2, 2, Width - 5, Height - 5);
                // Inner glow
                using var glowPen = new Pen(Color.FromArgb(60, won ? Color.Gold : Color.Crimson), 8);
                g.DrawRectangle(glowPen, 6, 6, Width - 13, Height - 13);
            };

            string emoji  = won ? "🎉" : "💀";
            string header = won ? "VICTOIRE !" : "GAME OVER";
            Color  hColor = won ? Color.Gold   : Color.Crimson;

            var lbHeader = new Label
            {
                Text      = $"{emoji} {header} {emoji}",
                Font      = new Font("Segoe UI Black", 26, FontStyle.Bold),
                ForeColor = hColor,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Size      = new Size(480, 62),
                Location  = new Point(10, 28),
                TextAlign = ContentAlignment.MiddleCenter
            };

            string smurfName = smurfType switch
            {
                SmurfType.Hefty     => "Costaud 💪",
                SmurfType.Brainy    => "À Lunettes 🤓",
                SmurfType.Smurfette => "Schtroumpfette 🌸",
                SmurfType.Papa      => "Grand Schtroumpf 🔮",
                _                   => "Schtroumpf"
            };

            string msg = won
                ? "Vous avez trouvé la Salsepareille !\nLe Grand Schtroumpf est fier de vous !"
                : "Les bugs vous ont eu...\nMais les Schtroumpfs ne baissent jamais les bras !";

            var lbMsg = new Label
            {
                Text      = msg,
                Font      = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Size      = new Size(480, 55),
                Location  = new Point(10, 98),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lbScore = new Label
            {
                Text      = $"Joueur  : {player}\n" +
                            $"Smurf   : {smurfName}\n" +
                            $"Score   : {score:N0} pts\n" +
                            $"Durée   : {ts.Minutes:D2}:{ts.Seconds:D2}",
                Font      = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = Color.LightCyan,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Size      = new Size(480, 90),
                Location  = new Point(10, 162),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnLead = new Button
            {
                Text      = "🏆  Voir le Classement",
                Font      = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = won ? Color.FromArgb(40, 140, 40) : Color.FromArgb(140, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(220, 42),
                Location  = new Point(22, 296),
                Cursor    = Cursors.Hand
            };
            btnLead.FlatAppearance.BorderSize = 0;
            btnLead.Click += (_, _) =>
            {
                new LeaderboardForm().ShowDialog(this);
            };

            var btnOk = new Button
            {
                Text      = "✔  Fermer",
                Font      = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(70, 70, 70),
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(220, 42),
                Location  = new Point(258, 296),
                Cursor    = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (_, _) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.AddRange(new Control[] { lbHeader, lbMsg, lbScore, btnLead, btnOk });
        }
    }
}
