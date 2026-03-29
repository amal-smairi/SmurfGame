namespace TesterSmurfGame
{
    partial class LeaderboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlScores  = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClear   = new System.Windows.Forms.Button();
            this.btnClose   = new System.Windows.Forms.Button();
            this.lblTitle   = new System.Windows.Forms.Label();
            this.lblSub     = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // ── Title ─────────────────────────────────────────────────
            this.lblTitle.Text      = "🏆  TABLEAU DES SCORES";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 100, 180);
            this.lblTitle.Location  = new System.Drawing.Point(0, 10);
            this.lblTitle.Size      = new System.Drawing.Size(610, 40);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.AutoSize  = false;

            this.lblSub.Text      = "La Forêt Magique des Schtroumpfs — Meilleurs Aventuriers";
            this.lblSub.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location  = new System.Drawing.Point(0, 52);
            this.lblSub.Size      = new System.Drawing.Size(610, 22);
            this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSub.AutoSize  = false;

            // ── Scores Panel ──────────────────────────────────────────
            this.pnlScores.Location    = new System.Drawing.Point(8, 80);
            this.pnlScores.Size        = new System.Drawing.Size(596, 570);
            this.pnlScores.AutoScroll  = true;
            this.pnlScores.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlScores.BackColor   = System.Drawing.Color.White;

            // ── Buttons ───────────────────────────────────────────────
            this.btnRefresh.Text      = "↺ Actualiser";
            this.btnRefresh.Location  = new System.Drawing.Point(8, 660);
            this.btnRefresh.Size      = new System.Drawing.Size(130, 36);
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(40, 120, 200);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Click    += new System.EventHandler(this.btnRefresh_Click);

            this.btnClear.Text      = "🗑 Effacer tout";
            this.btnClear.Location  = new System.Drawing.Point(148, 660);
            this.btnClear.Size      = new System.Drawing.Size(130, 36);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(180, 50, 50);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnClear.Click    += new System.EventHandler(this.btnClear_Click);

            this.btnClose.Text      = "✖ Fermer";
            this.btnClose.Location  = new System.Drawing.Point(474, 660);
            this.btnClose.Size      = new System.Drawing.Size(130, 36);
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnClose.Click    += new System.EventHandler(this.btnClose_Click);

            // ── Form ──────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(612, 710);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "🏆 Tableau des Scores — SmurfGame";
            this.BackColor           = System.Drawing.Color.FromArgb(240, 248, 255);
            this.Font                = new System.Drawing.Font("Segoe UI", 9f);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitle, lblSub, pnlScores, btnRefresh, btnClear, btnClose
            });

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel  pnlScores;
        private System.Windows.Forms.Button btnRefresh, btnClear, btnClose;
        private System.Windows.Forms.Label  lblTitle, lblSub;
    }
}
