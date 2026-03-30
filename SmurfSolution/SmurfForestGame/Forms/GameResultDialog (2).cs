namespace SmurfForestGame.Forms;

public class GameResultDialog : Form
{
    public GameResultDialog(bool won, int score, string player, int seconds)
    {
        var ts = TimeSpan.FromSeconds(seconds);

        FormBorderStyle = FormBorderStyle.None;
        Size            = new Size(480, 340);
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = won ? Color.FromArgb(10, 50, 10) : Color.FromArgb(50, 10, 10);
        DoubleBuffered  = true;

        Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(won ? Color.Gold : Color.Crimson, 3);
            g.DrawRectangle(pen, 2, 2, Width-5, Height-5);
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
            Size      = new Size(460, 60),
            Location  = new Point(10, 30),
            TextAlign = ContentAlignment.MiddleCenter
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
            Size      = new Size(460, 55),
            Location  = new Point(10, 100),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lbScore = new Label
        {
            Text      = $"Joueur : {player}\n" +
                        $"Score  : {score} pts\n" +
                        $"Durée  : {ts.Minutes:D2}:{ts.Seconds:D2}",
            Font      = new Font("Consolas", 12, FontStyle.Bold),
            ForeColor = Color.LightCyan,
            BackColor = Color.Transparent,
            AutoSize  = false,
            Size      = new Size(460, 75),
            Location  = new Point(10, 165),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnOk = new Button
        {
            Text      = "✔  OK  –  Voir le classement",
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = won ? Color.FromArgb(40, 140, 40) : Color.FromArgb(140, 40, 40),
            FlatStyle = FlatStyle.Flat,
            Size      = new Size(280, 46),
            Location  = new Point(100, 272),
            Cursor    = Cursors.Hand
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (_, _) =>
        {
            new LeaderboardForm().ShowDialog();
            DialogResult = DialogResult.OK;
            Close();
        };

        Controls.AddRange(new Control[] { lbHeader, lbMsg, lbScore, btnOk });
    }
}
