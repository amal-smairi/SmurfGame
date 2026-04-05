namespace TesterSmurfGame
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Controls ─────────────────────────────────────────────────
            tabControl      = new System.Windows.Forms.TabControl();
            tabSmurfs       = new System.Windows.Forms.TabPage();
            tabBugs         = new System.Windows.Forms.TabPage();
            tabItems        = new System.Windows.Forms.TabPage();

            lblSmurfCount   = new System.Windows.Forms.Label();
            dgvSmurfs       = new System.Windows.Forms.DataGridView();
            colSmurfId      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSmurfNom     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSmurfType    = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSmurfPV      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSmurfPos     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBonnet       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGrand        = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSalsa        = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNbItems      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnDeleteSmurfs = new System.Windows.Forms.Button();

            lblBugCount     = new System.Windows.Forms.Label();
            dgvBugs         = new System.Windows.Forms.DataGridView();
            colBugId        = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugType      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugNom       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugPV        = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugPos       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugDanger    = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugVenimeux  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBugExtra     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnDeleteBugs   = new System.Windows.Forms.Button();

            lblItemCount    = new System.Windows.Forms.Label();
            dgvItems        = new System.Windows.Forms.DataGridView();
            colItemId       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemType     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemPos      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemVal      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colItemOwner    = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnDeleteItems  = new System.Windows.Forms.Button();

            btnRefresh      = new System.Windows.Forms.Button();
            btnReset        = new System.Windows.Forms.Button();
            btnClose        = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ── TabControl ───────────────────────────────────────────────
            tabControl.Location = new System.Drawing.Point(8, 8);
            tabControl.Size     = new System.Drawing.Size(900, 520);
            tabControl.TabPages.AddRange(new System.Windows.Forms.TabPage[] { tabSmurfs, tabBugs, tabItems });

            // ── Tab Smurfs ───────────────────────────────────────────────
            tabSmurfs.Text = "🌀 Smurfs";

            colSmurfId.HeaderText   = "ID";   colSmurfId.Width   = 40;
            colSmurfNom.HeaderText  = "Nom";  colSmurfNom.Width  = 130;
            colSmurfType.HeaderText = "Type"; colSmurfType.Width = 140;
            colSmurfPV.HeaderText   = "HP";   colSmurfPV.Width   = 55;
            colSmurfPos.HeaderText  = "Pos";  colSmurfPos.Width  = 80;
            colBonnet.HeaderText    = "Bonnet";colBonnet.Width   = 70;
            colGrand.HeaderText     = "Grand?"; colGrand.Width   = 55;
            colSalsa.HeaderText     = "Salsepareilles"; colSalsa.Width = 90;
            colNbItems.HeaderText   = "Items"; colNbItems.Width  = 55;

            dgvSmurfs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            { colSmurfId, colSmurfNom, colSmurfType, colSmurfPV, colSmurfPos, colBonnet, colGrand, colSalsa, colNbItems });
            dgvSmurfs.Location       = new System.Drawing.Point(0, 30);
            dgvSmurfs.Size           = new System.Drawing.Size(880, 400);
            dgvSmurfs.ReadOnly       = true;
            dgvSmurfs.AllowUserToAddRows = false;
            dgvSmurfs.BackgroundColor = System.Drawing.Color.White;

            lblSmurfCount.Location = new System.Drawing.Point(4, 6);
            lblSmurfCount.Size     = new System.Drawing.Size(300, 20);
            lblSmurfCount.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            btnDeleteSmurfs.Text     = "🗑 Vider Smurfs";
            btnDeleteSmurfs.Location = new System.Drawing.Point(4, 436);
            btnDeleteSmurfs.Size     = new System.Drawing.Size(140, 30);
            btnDeleteSmurfs.BackColor= System.Drawing.Color.FromArgb(180,40,40);
            btnDeleteSmurfs.ForeColor= System.Drawing.Color.White;
            btnDeleteSmurfs.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            btnDeleteSmurfs.Click   += btnDeleteSmurfs_Click;

            tabSmurfs.Controls.AddRange(new System.Windows.Forms.Control[] { lblSmurfCount, dgvSmurfs, btnDeleteSmurfs });

            // ── Tab Bugs ─────────────────────────────────────────────────
            tabBugs.Text = "🕷 Bugs";

            colBugId.HeaderText      = "ID";      colBugId.Width      = 40;
            colBugType.HeaderText    = "Type";    colBugType.Width    = 90;
            colBugNom.HeaderText     = "Nom";     colBugNom.Width     = 120;
            colBugPV.HeaderText      = "HP";      colBugPV.Width      = 50;
            colBugPos.HeaderText     = "Pos";     colBugPos.Width     = 80;
            colBugDanger.HeaderText  = "Danger";  colBugDanger.Width  = 60;
            colBugVenimeux.HeaderText= "Venimeux";colBugVenimeux.Width= 70;
            colBugExtra.HeaderText   = "Extra";   colBugExtra.Width   = 200;

            dgvBugs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            { colBugId, colBugType, colBugNom, colBugPV, colBugPos, colBugDanger, colBugVenimeux, colBugExtra });
            dgvBugs.Location       = new System.Drawing.Point(0, 30);
            dgvBugs.Size           = new System.Drawing.Size(880, 400);
            dgvBugs.ReadOnly       = true;
            dgvBugs.AllowUserToAddRows = false;
            dgvBugs.BackgroundColor = System.Drawing.Color.White;

            lblBugCount.Location = new System.Drawing.Point(4, 6);
            lblBugCount.Size     = new System.Drawing.Size(300, 20);
            lblBugCount.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            btnDeleteBugs.Text     = "🗑 Vider Bugs";
            btnDeleteBugs.Location = new System.Drawing.Point(4, 436);
            btnDeleteBugs.Size     = new System.Drawing.Size(140, 30);
            btnDeleteBugs.BackColor= System.Drawing.Color.FromArgb(180,40,40);
            btnDeleteBugs.ForeColor= System.Drawing.Color.White;
            btnDeleteBugs.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            btnDeleteBugs.Click   += btnDeleteBugs_Click;

            tabBugs.Controls.AddRange(new System.Windows.Forms.Control[] { lblBugCount, dgvBugs, btnDeleteBugs });

            // ── Tab Items ────────────────────────────────────────────────
            tabItems.Text = "🫐 Items";

            colItemId.HeaderText    = "ID";      colItemId.Width    = 40;
            colItemType.HeaderText  = "Type";    colItemType.Width  = 120;
            colItemPos.HeaderText   = "Pos";     colItemPos.Width   = 80;
            colItemVal.HeaderText   = "Valeur";  colItemVal.Width   = 70;
            colItemOwner.HeaderText = "Propriét.";colItemOwner.Width= 120;

            dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            { colItemId, colItemType, colItemPos, colItemVal, colItemOwner });
            dgvItems.Location       = new System.Drawing.Point(0, 30);
            dgvItems.Size           = new System.Drawing.Size(880, 400);
            dgvItems.ReadOnly       = true;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.BackgroundColor = System.Drawing.Color.White;

            lblItemCount.Location = new System.Drawing.Point(4, 6);
            lblItemCount.Size     = new System.Drawing.Size(300, 20);
            lblItemCount.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            btnDeleteItems.Text     = "🗑 Vider Items";
            btnDeleteItems.Location = new System.Drawing.Point(4, 436);
            btnDeleteItems.Size     = new System.Drawing.Size(140, 30);
            btnDeleteItems.BackColor= System.Drawing.Color.FromArgb(180,40,40);
            btnDeleteItems.ForeColor= System.Drawing.Color.White;
            btnDeleteItems.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            btnDeleteItems.Click   += btnDeleteItems_Click;

            tabItems.Controls.AddRange(new System.Windows.Forms.Control[] { lblItemCount, dgvItems, btnDeleteItems });

            // ── Boutons globaux ──────────────────────────────────────────
            btnRefresh.Text     = "↺ Rafraîchir tout";
            btnRefresh.Location = new System.Drawing.Point(8, 538);
            btnRefresh.Size     = new System.Drawing.Size(160, 34);
            btnRefresh.BackColor= System.Drawing.Color.FromArgb(50,100,200);
            btnRefresh.ForeColor= System.Drawing.Color.White;
            btnRefresh.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Click   += btnRefresh_Click;

            btnReset.Text     = "⚠ Reset complet DB";
            btnReset.Location = new System.Drawing.Point(178, 538);
            btnReset.Size     = new System.Drawing.Size(180, 34);
            btnReset.BackColor= System.Drawing.Color.FromArgb(160,60,20);
            btnReset.ForeColor= System.Drawing.Color.White;
            btnReset.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            btnReset.Click   += btnReset_Click;

            btnClose.Text     = "✖ Fermer";
            btnClose.Location = new System.Drawing.Point(368, 538);
            btnClose.Size     = new System.Drawing.Size(120, 34);
            btnClose.BackColor= System.Drawing.Color.FromArgb(80,80,80);
            btnClose.ForeColor= System.Drawing.Color.White;
            btnClose.FlatStyle= System.Windows.Forms.FlatStyle.Flat;
            btnClose.Click   += btnClose_Click;

            // ── Form ─────────────────────────────────────────────────────
            this.ClientSize = new System.Drawing.Size(918, 582);
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            { tabControl, btnRefresh, btnReset, btnClose });
            this.Text            = "🔧 Dashboard Admin – SmurfGame";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = System.Drawing.Color.FromArgb(240, 245, 255);

            this.ResumeLayout(false);
        }

        // ── Champs ────────────────────────────────────────────────────────
        private System.Windows.Forms.TabControl tabControl = null!;
        private System.Windows.Forms.TabPage tabSmurfs = null!, tabBugs = null!, tabItems = null!;

        private System.Windows.Forms.Label lblSmurfCount = null!;
        private System.Windows.Forms.DataGridView dgvSmurfs = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSmurfId = null!, colSmurfNom = null!, colSmurfType = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSmurfPV = null!, colSmurfPos = null!, colBonnet = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrand = null!, colSalsa = null!, colNbItems = null!;
        private System.Windows.Forms.Button btnDeleteSmurfs = null!;

        private System.Windows.Forms.Label lblBugCount = null!;
        private System.Windows.Forms.DataGridView dgvBugs = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugId = null!, colBugType = null!, colBugNom = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugPV = null!, colBugPos = null!, colBugDanger = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugVenimeux = null!, colBugExtra = null!;
        private System.Windows.Forms.Button btnDeleteBugs = null!;

        private System.Windows.Forms.Label lblItemCount = null!;
        private System.Windows.Forms.DataGridView dgvItems = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemId = null!, colItemType = null!;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemPos = null!, colItemVal = null!, colItemOwner = null!;
        private System.Windows.Forms.Button btnDeleteItems = null!;

        private System.Windows.Forms.Button btnRefresh = null!, btnReset = null!, btnClose = null!;
    }
}
