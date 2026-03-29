namespace TesterSmurfGame
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabSmurfs = new System.Windows.Forms.TabPage();
            this.tabBugs = new System.Windows.Forms.TabPage();
            this.tabItems = new System.Windows.Forms.TabPage();

            // ── DataGridView Smurfs
            this.lblSmurfCount = new System.Windows.Forms.Label();
            this.dgvSmurfs = new System.Windows.Forms.DataGridView();
            this.colSmurfId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSmurfNom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSmurfPV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSmurfPos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBonnet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNbItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteSmurfs = new System.Windows.Forms.Button();

            // ── DataGridView Bugs
            this.lblBugCount = new System.Windows.Forms.Label();
            this.dgvBugs = new System.Windows.Forms.DataGridView();
            this.colBugId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugNom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugPV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugPos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugDanger = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugVenimeux = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBugExtra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteBugs = new System.Windows.Forms.Button();

            // ── DataGridView Items
            this.lblItemCount = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemPos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemOwner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteItems = new System.Windows.Forms.Button();

            // ── Buttons
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.tabControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvSmurfs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvBugs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvItems).BeginInit();
            this.SuspendLayout();

            // ── tabControl ────────────────────────────────────────────────
            this.tabControl.Location = new System.Drawing.Point(10, 10);
            this.tabControl.Size = new System.Drawing.Size(780, 350);
            this.tabControl.Controls.AddRange(new System.Windows.Forms.Control[] {
                tabSmurfs, tabBugs, tabItems });

            // ── tabSmurfs ─────────────────────────────────────────────────
            this.tabSmurfs.Text = "Smurfs";
            this.tabSmurfs.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblSmurfCount, dgvSmurfs, btnDeleteSmurfs });

            this.lblSmurfCount.AutoSize = true;
            this.lblSmurfCount.Location = new System.Drawing.Point(5, 5);
            this.lblSmurfCount.Text = "Smurfs : 0";

            this.dgvSmurfs.Location = new System.Drawing.Point(5, 25);
            this.dgvSmurfs.Size = new System.Drawing.Size(760, 260);
            this.dgvSmurfs.ReadOnly = true;
            this.dgvSmurfs.AllowUserToAddRows = false;
            this.dgvSmurfs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSmurfs.MultiSelect = false;
            this.dgvSmurfs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSmurfs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colSmurfId, colSmurfNom, colSmurfPV, colSmurfPos, colBonnet, colGrand, colNbItems });

            this.colSmurfId.HeaderText = "ID"; this.colSmurfId.FillWeight = 6; this.colSmurfId.ReadOnly = true;
            this.colSmurfNom.HeaderText = "Nom"; this.colSmurfNom.FillWeight = 20; this.colSmurfNom.ReadOnly = true;
            this.colSmurfPV.HeaderText = "PV"; this.colSmurfPV.FillWeight = 8; this.colSmurfPV.ReadOnly = true;
            this.colSmurfPos.HeaderText = "Position"; this.colSmurfPos.FillWeight = 14; this.colSmurfPos.ReadOnly = true;
            this.colBonnet.HeaderText = "Bonnet"; this.colBonnet.FillWeight = 14; this.colBonnet.ReadOnly = true;
            this.colGrand.HeaderText = "Grand Schtroumpf"; this.colGrand.FillWeight = 18; this.colGrand.ReadOnly = true;
            this.colNbItems.HeaderText = "Items"; this.colNbItems.FillWeight = 8; this.colNbItems.ReadOnly = true;

            this.btnDeleteSmurfs.Text = "Vider les Smurfs";
            this.btnDeleteSmurfs.Location = new System.Drawing.Point(5, 292);
            this.btnDeleteSmurfs.Size = new System.Drawing.Size(150, 25);
            this.btnDeleteSmurfs.UseVisualStyleBackColor = true;
            this.btnDeleteSmurfs.Click += new System.EventHandler(this.btnDeleteSmurfs_Click);

            // ── tabBugs ───────────────────────────────────────────────────
            this.tabBugs.Text = "Bugs (Spider / BzzFly)";
            this.tabBugs.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblBugCount, dgvBugs, btnDeleteBugs });

            this.lblBugCount.AutoSize = true;
            this.lblBugCount.Location = new System.Drawing.Point(5, 5);
            this.lblBugCount.Text = "Bugs : 0";

            this.dgvBugs.Location = new System.Drawing.Point(5, 25);
            this.dgvBugs.Size = new System.Drawing.Size(760, 260);
            this.dgvBugs.ReadOnly = true;
            this.dgvBugs.AllowUserToAddRows = false;
            this.dgvBugs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBugs.MultiSelect = false;
            this.dgvBugs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBugs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colBugId, colBugType, colBugNom, colBugPV, colBugPos, colBugDanger, colBugVenimeux, colBugExtra });

            this.colBugId.HeaderText = "ID"; this.colBugId.FillWeight = 6; this.colBugId.ReadOnly = true;
            this.colBugType.HeaderText = "Type"; this.colBugType.FillWeight = 12; this.colBugType.ReadOnly = true;
            this.colBugNom.HeaderText = "Nom"; this.colBugNom.FillWeight = 18; this.colBugNom.ReadOnly = true;
            this.colBugPV.HeaderText = "PV"; this.colBugPV.FillWeight = 8; this.colBugPV.ReadOnly = true;
            this.colBugPos.HeaderText = "Position"; this.colBugPos.FillWeight = 14; this.colBugPos.ReadOnly = true;
            this.colBugDanger.HeaderText = "Danger"; this.colBugDanger.FillWeight = 10; this.colBugDanger.ReadOnly = true;
            this.colBugVenimeux.HeaderText = "Venimeux"; this.colBugVenimeux.FillWeight = 10; this.colBugVenimeux.ReadOnly = true;
            this.colBugExtra.HeaderText = "Extra"; this.colBugExtra.FillWeight = 22; this.colBugExtra.ReadOnly = true;

            this.btnDeleteBugs.Text = "Vider les Bugs";
            this.btnDeleteBugs.Location = new System.Drawing.Point(5, 292);
            this.btnDeleteBugs.Size = new System.Drawing.Size(150, 25);
            this.btnDeleteBugs.UseVisualStyleBackColor = true;
            this.btnDeleteBugs.Click += new System.EventHandler(this.btnDeleteBugs_Click);

            // ── tabItems ──────────────────────────────────────────────────
            this.tabItems.Text = "Items";
            this.tabItems.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblItemCount, dgvItems, btnDeleteItems });

            this.lblItemCount.AutoSize = true;
            this.lblItemCount.Location = new System.Drawing.Point(5, 5);
            this.lblItemCount.Text = "Items : 0";

            this.dgvItems.Location = new System.Drawing.Point(5, 25);
            this.dgvItems.Size = new System.Drawing.Size(760, 260);
            this.dgvItems.ReadOnly = true;
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colItemId, colItemType, colItemPos, colItemVal, colItemOwner });

            this.colItemId.HeaderText = "ID"; this.colItemId.FillWeight = 8; this.colItemId.ReadOnly = true;
            this.colItemType.HeaderText = "Type"; this.colItemType.FillWeight = 20; this.colItemType.ReadOnly = true;
            this.colItemPos.HeaderText = "Position"; this.colItemPos.FillWeight = 20; this.colItemPos.ReadOnly = true;
            this.colItemVal.HeaderText = "Valeur soin"; this.colItemVal.FillWeight = 18; this.colItemVal.ReadOnly = true;
            this.colItemOwner.HeaderText = "Smurf propriétaire"; this.colItemOwner.FillWeight = 34; this.colItemOwner.ReadOnly = true;

            this.btnDeleteItems.Text = "Vider les Items";
            this.btnDeleteItems.Location = new System.Drawing.Point(5, 292);
            this.btnDeleteItems.Size = new System.Drawing.Size(150, 25);
            this.btnDeleteItems.UseVisualStyleBackColor = true;
            this.btnDeleteItems.Click += new System.EventHandler(this.btnDeleteItems_Click);

            // ── Buttons bas de page ────────────────────────────────────────
            this.btnRefresh.Location = new System.Drawing.Point(300, 370);
            this.btnRefresh.Size = new System.Drawing.Size(130, 30);
            this.btnRefresh.Text = "Rafraîchir";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnReset.Location = new System.Drawing.Point(450, 370);
            this.btnReset.Size = new System.Drawing.Size(130, 30);
            this.btnReset.Text = "Reset complet BD";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.btnClose.Location = new System.Drawing.Point(625, 370);
            this.btnClose.Size = new System.Drawing.Size(130, 30);
            this.btnClose.Text = "Fermer";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ── Form2 ─────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 415);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vue BD — SmurfGame";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                tabControl, btnRefresh, btnReset, btnClose });

            this.tabControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvSmurfs).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvBugs).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvItems).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabSmurfs;
        private System.Windows.Forms.TabPage tabBugs;
        private System.Windows.Forms.TabPage tabItems;
        // Smurfs
        private System.Windows.Forms.Label lblSmurfCount;
        private System.Windows.Forms.DataGridView dgvSmurfs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSmurfId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSmurfNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSmurfPV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSmurfPos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBonnet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNbItems;
        private System.Windows.Forms.Button btnDeleteSmurfs;
        // Bugs
        private System.Windows.Forms.Label lblBugCount;
        private System.Windows.Forms.DataGridView dgvBugs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugPV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugPos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugDanger;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugVenimeux;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBugExtra;
        private System.Windows.Forms.Button btnDeleteBugs;
        // Items
        private System.Windows.Forms.Label lblItemCount;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemPos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemVal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemOwner;
        private System.Windows.Forms.Button btnDeleteItems;
        // Bottom
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnClose;
    }
}