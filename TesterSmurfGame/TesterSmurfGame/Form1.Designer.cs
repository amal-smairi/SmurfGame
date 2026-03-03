namespace TesterSmurfGame
{
    partial class Form1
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
            // ─── Instancier tous les controles ───────────────────────────────
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabSmurf = new System.Windows.Forms.TabPage();
            this.tabSpider = new System.Windows.Forms.TabPage();
            this.tabBzzFly = new System.Windows.Forms.TabPage();
            this.tabItems = new System.Windows.Forms.TabPage();
            this.tabInit = new System.Windows.Forms.TabPage();
            this.lblStatut = new System.Windows.Forms.Label();
            this.btnOuvrirDashboard = new System.Windows.Forms.Button();
            this.lblSmurfTitre = new System.Windows.Forms.Label();
            this.sepSmurf = new System.Windows.Forms.Label();
            this.lblSmurfPVRange = new System.Windows.Forms.Label();
            this.lblSmurfPosRange = new System.Windows.Forms.Label();
            this.lblSpiderTitre = new System.Windows.Forms.Label();
            this.sepSpider = new System.Windows.Forms.Label();
            this.lblSpiderDangerInfo = new System.Windows.Forms.Label();
            this.lblSpiderVitesseInfo = new System.Windows.Forms.Label();
            this.lblBzzFlyTitre = new System.Windows.Forms.Label();
            this.sepBzzFly = new System.Windows.Forms.Label();
            this.lblVolInfo = new System.Windows.Forms.Label();
            this.lblItemTitre = new System.Windows.Forms.Label();
            this.sepItems = new System.Windows.Forms.Label();
            this.lblPropInfo = new System.Windows.Forms.Label();
            this.lblJeuTitre = new System.Windows.Forms.Label();
            this.sepInit = new System.Windows.Forms.Label();
            this.sepReset = new System.Windows.Forms.Label();
            this.lblResetInfo = new System.Windows.Forms.Label();
            this.lblSmurfNom = new System.Windows.Forms.Label();
            this.lblSmurfPV = new System.Windows.Forms.Label();
            this.lblSmurfPos = new System.Windows.Forms.Label();
            this.lblSmurfX = new System.Windows.Forms.Label();
            this.lblSmurfY = new System.Windows.Forms.Label();
            this.lblCouleurBonnet = new System.Windows.Forms.Label();
            this.txtSmurfNom = new System.Windows.Forms.TextBox();
            this.txtCouleurBonnet = new System.Windows.Forms.TextBox();
            this.numSmurfPV = new System.Windows.Forms.NumericUpDown();
            this.numSmurfX = new System.Windows.Forms.NumericUpDown();
            this.numSmurfY = new System.Windows.Forms.NumericUpDown();
            this.chkGrandSchtroumpf = new System.Windows.Forms.CheckBox();
            this.btnAjouterSmurf = new System.Windows.Forms.Button();
            this.btnViderSmurf = new System.Windows.Forms.Button();
            this.lblSpiderNom = new System.Windows.Forms.Label();
            this.lblSpiderPV = new System.Windows.Forms.Label();
            this.lblSpiderPos = new System.Windows.Forms.Label();
            this.lblSpiderX = new System.Windows.Forms.Label();
            this.lblSpiderY = new System.Windows.Forms.Label();
            this.lblSpiderDanger = new System.Windows.Forms.Label();
            this.lblSpiderVitesse = new System.Windows.Forms.Label();
            this.txtSpiderNom = new System.Windows.Forms.TextBox();
            this.numSpiderPV = new System.Windows.Forms.NumericUpDown();
            this.numSpiderX = new System.Windows.Forms.NumericUpDown();
            this.numSpiderY = new System.Windows.Forms.NumericUpDown();
            this.numSpiderDanger = new System.Windows.Forms.NumericUpDown();
            this.numSpiderVitesse = new System.Windows.Forms.NumericUpDown();
            this.chkSpiderVenimeux = new System.Windows.Forms.CheckBox();
            this.chkWebActif = new System.Windows.Forms.CheckBox();
            this.btnAjouterSpider = new System.Windows.Forms.Button();
            this.btnViderSpider = new System.Windows.Forms.Button();
            this.lblBzzFlyNom = new System.Windows.Forms.Label();
            this.lblBzzFlyPV = new System.Windows.Forms.Label();
            this.lblBzzFlyPos = new System.Windows.Forms.Label();
            this.lblBzzFlyX = new System.Windows.Forms.Label();
            this.lblBzzFlyY = new System.Windows.Forms.Label();
            this.lblBzzFlyDanger = new System.Windows.Forms.Label();
            this.lblBzzFlyVitesse = new System.Windows.Forms.Label();
            this.lblBzzFlyVitesseVol = new System.Windows.Forms.Label();
            this.lblBruit = new System.Windows.Forms.Label();
            this.txtBzzFlyNom = new System.Windows.Forms.TextBox();
            this.txtBruit = new System.Windows.Forms.TextBox();
            this.numBzzFlyPV = new System.Windows.Forms.NumericUpDown();
            this.numBzzFlyX = new System.Windows.Forms.NumericUpDown();
            this.numBzzFlyY = new System.Windows.Forms.NumericUpDown();
            this.numBzzFlyDanger = new System.Windows.Forms.NumericUpDown();
            this.numBzzFlyVitesse = new System.Windows.Forms.NumericUpDown();
            this.numBzzFlyVitesseVol = new System.Windows.Forms.NumericUpDown();
            this.chkBzzFlyVenimeux = new System.Windows.Forms.CheckBox();
            this.chkPeutVoler = new System.Windows.Forms.CheckBox();
            this.btnAjouterBzzFly = new System.Windows.Forms.Button();
            this.btnViderBzzFly = new System.Windows.Forms.Button();
            this.lblTypeItem = new System.Windows.Forms.Label();
            this.lblTypeDescription = new System.Windows.Forms.Label();
            this.lblItemX = new System.Windows.Forms.Label();
            this.lblItemY = new System.Windows.Forms.Label();
            this.lblItemValeurInfo = new System.Windows.Forms.Label();
            this.lblSmurfProp = new System.Windows.Forms.Label();
            this.lblItemPos = new System.Windows.Forms.Label();
            this.cmbTypeItem = new System.Windows.Forms.ComboBox();
            this.cmbSmurfProprietaire = new System.Windows.Forms.ComboBox();
            this.numItemX = new System.Windows.Forms.NumericUpDown();
            this.numItemY = new System.Windows.Forms.NumericUpDown();
            this.numItemValeur = new System.Windows.Forms.NumericUpDown();
            this.btnAjouterItem = new System.Windows.Forms.Button();
            this.lblInitNom = new System.Windows.Forms.Label();
            this.lblInitInfo = new System.Windows.Forms.Label();
            this.txtInitNom = new System.Windows.Forms.TextBox();
            this.btnInitPartie = new System.Windows.Forms.Button();
            this.btnResetPartie = new System.Windows.Forms.Button();

            // ─── BeginInit ───────────────────────────────────────────────────
            this.tabControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSmurfPV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSmurfX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSmurfY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderPV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderDanger)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderVitesse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyPV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyDanger)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyVitesse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyVitesseVol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numItemX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numItemY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numItemValeur)).BeginInit();
            this.SuspendLayout();

            // ════════════════════════════════════════════════════════════════
            //  TAB CONTROL
            // ════════════════════════════════════════════════════════════════
            this.tabControl.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.tabSmurf, this.tabSpider, this.tabBzzFly, this.tabItems, this.tabInit });
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular);
            this.tabControl.Location = new System.Drawing.Point(10, 10);
            this.tabControl.Size = new System.Drawing.Size(560, 580);
            this.tabControl.TabIndex = 0;
            this.tabSmurf.Text = "Smurf";
            this.tabSpider.Text = "Spider";
            this.tabBzzFly.Text = "BzzFly";
            this.tabItems.Text = "Items";
            this.tabInit.Text = "Jeu";

            // ════════════════════════════════════════════════════════════════
            //  ONGLET SMURF  (col=140, spacing=38)
            //  Rows: titre=20, sep=60, nom=72, pv=110, pos=148, bonnet=186, chk=224, btn=272
            // ════════════════════════════════════════════════════════════════

            this.lblSmurfTitre.Text = "Creer un nouveau Smurf dans la base de donnees";
            this.lblSmurfTitre.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblSmurfTitre.ForeColor = System.Drawing.Color.FromArgb(0, 100, 200);
            this.lblSmurfTitre.Location = new System.Drawing.Point(10, 20);
            this.lblSmurfTitre.Size = new System.Drawing.Size(500, 25);

            this.sepSmurf.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sepSmurf.Location = new System.Drawing.Point(10, 60);
            this.sepSmurf.Size = new System.Drawing.Size(510, 2);

            this.lblSmurfNom.Text = "Nom du Smurf :";
            this.lblSmurfNom.Location = new System.Drawing.Point(20, 72);
            this.lblSmurfNom.Size = new System.Drawing.Size(115, 23);
            this.txtSmurfNom.Location = new System.Drawing.Point(140, 72);
            this.txtSmurfNom.Size = new System.Drawing.Size(200, 23);
            this.txtSmurfNom.PlaceholderText = "ex: Schtroumpf Grognon";

            this.lblSmurfPV.Text = "Points de vie :";
            this.lblSmurfPV.Location = new System.Drawing.Point(20, 110);
            this.lblSmurfPV.Size = new System.Drawing.Size(115, 23);
            this.numSmurfPV.Location = new System.Drawing.Point(140, 110);
            this.numSmurfPV.Size = new System.Drawing.Size(80, 23);
            this.numSmurfPV.Minimum = 0;
            this.numSmurfPV.Maximum = 100;
            this.numSmurfPV.Value = 100;
            this.lblSmurfPVRange.Text = "(0-100)";
            this.lblSmurfPVRange.ForeColor = System.Drawing.Color.Gray;
            this.lblSmurfPVRange.Location = new System.Drawing.Point(230, 110);
            this.lblSmurfPVRange.Size = new System.Drawing.Size(60, 23);

            this.lblSmurfPos.Text = "Position (X, Y) :";
            this.lblSmurfPos.Location = new System.Drawing.Point(20, 148);
            this.lblSmurfPos.Size = new System.Drawing.Size(115, 23);
            this.lblSmurfX.Text = "X:";
            this.lblSmurfX.Location = new System.Drawing.Point(140, 148);
            this.lblSmurfX.Size = new System.Drawing.Size(20, 23);
            this.numSmurfX.Location = new System.Drawing.Point(162, 148);
            this.numSmurfX.Size = new System.Drawing.Size(70, 23);
            this.numSmurfX.Minimum = -10;
            this.numSmurfX.Maximum = 10;
            this.lblSmurfY.Text = "Y:";
            this.lblSmurfY.Location = new System.Drawing.Point(245, 148);
            this.lblSmurfY.Size = new System.Drawing.Size(20, 23);
            this.numSmurfY.Location = new System.Drawing.Point(267, 148);
            this.numSmurfY.Size = new System.Drawing.Size(70, 23);
            this.numSmurfY.Minimum = -10;
            this.numSmurfY.Maximum = 10;
            this.lblSmurfPosRange.Text = "(-10 a 10)";
            this.lblSmurfPosRange.ForeColor = System.Drawing.Color.Gray;
            this.lblSmurfPosRange.Location = new System.Drawing.Point(350, 148);
            this.lblSmurfPosRange.Size = new System.Drawing.Size(80, 23);

            this.lblCouleurBonnet.Text = "Couleur bonnet :";
            this.lblCouleurBonnet.Location = new System.Drawing.Point(20, 186);
            this.lblCouleurBonnet.Size = new System.Drawing.Size(115, 23);
            this.txtCouleurBonnet.Location = new System.Drawing.Point(140, 186);
            this.txtCouleurBonnet.Size = new System.Drawing.Size(150, 23);
            this.txtCouleurBonnet.Text = "Blanc";

            this.chkGrandSchtroumpf.Text = "Est le Grand Schtroumpf";
            this.chkGrandSchtroumpf.Location = new System.Drawing.Point(140, 224);
            this.chkGrandSchtroumpf.Size = new System.Drawing.Size(220, 23);

            this.btnAjouterSmurf.Text = "Ajouter Smurf";
            this.btnAjouterSmurf.Location = new System.Drawing.Point(140, 272);
            this.btnAjouterSmurf.Size = new System.Drawing.Size(150, 35);
            this.btnAjouterSmurf.BackColor = System.Drawing.Color.FromArgb(0, 150, 80);
            this.btnAjouterSmurf.ForeColor = System.Drawing.Color.White;
            this.btnAjouterSmurf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterSmurf.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnAjouterSmurf.Click += new System.EventHandler(this.btnAjouterSmurf_Click);

            this.btnViderSmurf.Text = "Vider";
            this.btnViderSmurf.Location = new System.Drawing.Point(300, 272);
            this.btnViderSmurf.Size = new System.Drawing.Size(90, 35);
            this.btnViderSmurf.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnViderSmurf.ForeColor = System.Drawing.Color.White;
            this.btnViderSmurf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViderSmurf.Click += new System.EventHandler(this.btnViderSmurf_Click);

            this.tabSmurf.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSmurfTitre, this.sepSmurf,
                this.lblSmurfNom, this.txtSmurfNom,
                this.lblSmurfPV, this.numSmurfPV, this.lblSmurfPVRange,
                this.lblSmurfPos, this.lblSmurfX, this.numSmurfX,
                this.lblSmurfY, this.numSmurfY, this.lblSmurfPosRange,
                this.lblCouleurBonnet, this.txtCouleurBonnet,
                this.chkGrandSchtroumpf,
                this.btnAjouterSmurf, this.btnViderSmurf });

            // ════════════════════════════════════════════════════════════════
            //  ONGLET SPIDER
            //  Rows: titre=20, sep=60, nom=72, pv=110, pos=148, danger=186,
            //        vitesse=224, chk=262, btn=310
            // ════════════════════════════════════════════════════════════════

            this.lblSpiderTitre.Text = "Creer une araignee (Spider) ennemie";
            this.lblSpiderTitre.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblSpiderTitre.ForeColor = System.Drawing.Color.DarkRed;
            this.lblSpiderTitre.Location = new System.Drawing.Point(10, 20);
            this.lblSpiderTitre.Size = new System.Drawing.Size(500, 25);

            this.sepSpider.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sepSpider.Location = new System.Drawing.Point(10, 60);
            this.sepSpider.Size = new System.Drawing.Size(510, 2);

            this.lblSpiderNom.Text = "Nom :";
            this.lblSpiderNom.Location = new System.Drawing.Point(20, 72);
            this.lblSpiderNom.Size = new System.Drawing.Size(115, 23);
            this.txtSpiderNom.Location = new System.Drawing.Point(140, 72);
            this.txtSpiderNom.Size = new System.Drawing.Size(200, 23);
            this.txtSpiderNom.PlaceholderText = "ex: Araignee Noire";

            this.lblSpiderPV.Text = "Points de vie :";
            this.lblSpiderPV.Location = new System.Drawing.Point(20, 110);
            this.lblSpiderPV.Size = new System.Drawing.Size(115, 23);
            this.numSpiderPV.Location = new System.Drawing.Point(140, 110);
            this.numSpiderPV.Size = new System.Drawing.Size(80, 23);
            this.numSpiderPV.Minimum = 0;
            this.numSpiderPV.Maximum = 100;
            this.numSpiderPV.Value = 100;

            this.lblSpiderPos.Text = "Position (X, Y) :";
            this.lblSpiderPos.Location = new System.Drawing.Point(20, 148);
            this.lblSpiderPos.Size = new System.Drawing.Size(115, 23);
            this.lblSpiderX.Text = "X:";
            this.lblSpiderX.Location = new System.Drawing.Point(140, 148);
            this.lblSpiderX.Size = new System.Drawing.Size(20, 23);
            this.numSpiderX.Location = new System.Drawing.Point(162, 148);
            this.numSpiderX.Size = new System.Drawing.Size(70, 23);
            this.numSpiderX.Minimum = -10;
            this.numSpiderX.Maximum = 10;
            this.lblSpiderY.Text = "Y:";
            this.lblSpiderY.Location = new System.Drawing.Point(245, 148);
            this.lblSpiderY.Size = new System.Drawing.Size(20, 23);
            this.numSpiderY.Location = new System.Drawing.Point(267, 148);
            this.numSpiderY.Size = new System.Drawing.Size(70, 23);
            this.numSpiderY.Minimum = -10;
            this.numSpiderY.Maximum = 10;

            this.lblSpiderDanger.Text = "Niveau de danger :";
            this.lblSpiderDanger.Location = new System.Drawing.Point(20, 186);
            this.lblSpiderDanger.Size = new System.Drawing.Size(115, 23);
            this.numSpiderDanger.Location = new System.Drawing.Point(140, 186);
            this.numSpiderDanger.Size = new System.Drawing.Size(80, 23);
            this.numSpiderDanger.Minimum = 1;
            this.numSpiderDanger.Maximum = 10;
            this.numSpiderDanger.Value = 1;
            this.lblSpiderDangerInfo.Text = "(1-10)";
            this.lblSpiderDangerInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblSpiderDangerInfo.Location = new System.Drawing.Point(230, 186);
            this.lblSpiderDangerInfo.Size = new System.Drawing.Size(60, 23);

            this.lblSpiderVitesse.Text = "Vitesse :";
            this.lblSpiderVitesse.Location = new System.Drawing.Point(20, 224);
            this.lblSpiderVitesse.Size = new System.Drawing.Size(115, 23);
            this.numSpiderVitesse.Location = new System.Drawing.Point(140, 224);
            this.numSpiderVitesse.Size = new System.Drawing.Size(80, 23);
            this.numSpiderVitesse.Minimum = 1;
            this.numSpiderVitesse.Maximum = 5;
            this.numSpiderVitesse.Value = 1;
            this.lblSpiderVitesseInfo.Text = "(1-5)";
            this.lblSpiderVitesseInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblSpiderVitesseInfo.Location = new System.Drawing.Point(230, 224);
            this.lblSpiderVitesseInfo.Size = new System.Drawing.Size(60, 23);

            this.chkSpiderVenimeux.Text = "Est venimeux";
            this.chkSpiderVenimeux.Location = new System.Drawing.Point(140, 262);
            this.chkSpiderVenimeux.Size = new System.Drawing.Size(150, 23);
            this.chkWebActif.Text = "Possede une toile active";
            this.chkWebActif.Location = new System.Drawing.Point(300, 262);
            this.chkWebActif.Size = new System.Drawing.Size(180, 23);

            this.btnAjouterSpider.Text = "Ajouter Spider";
            this.btnAjouterSpider.Location = new System.Drawing.Point(140, 310);
            this.btnAjouterSpider.Size = new System.Drawing.Size(150, 35);
            this.btnAjouterSpider.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.btnAjouterSpider.ForeColor = System.Drawing.Color.White;
            this.btnAjouterSpider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterSpider.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnAjouterSpider.Click += new System.EventHandler(this.btnAjouterSpider_Click);

            this.btnViderSpider.Text = "Vider";
            this.btnViderSpider.Location = new System.Drawing.Point(300, 310);
            this.btnViderSpider.Size = new System.Drawing.Size(90, 35);
            this.btnViderSpider.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnViderSpider.ForeColor = System.Drawing.Color.White;
            this.btnViderSpider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViderSpider.Click += new System.EventHandler(this.btnViderSpider_Click);

            this.tabSpider.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSpiderTitre, this.sepSpider,
                this.lblSpiderNom, this.txtSpiderNom,
                this.lblSpiderPV, this.numSpiderPV,
                this.lblSpiderPos, this.lblSpiderX, this.numSpiderX,
                this.lblSpiderY, this.numSpiderY,
                this.lblSpiderDanger, this.numSpiderDanger, this.lblSpiderDangerInfo,
                this.lblSpiderVitesse, this.numSpiderVitesse, this.lblSpiderVitesseInfo,
                this.chkSpiderVenimeux, this.chkWebActif,
                this.btnAjouterSpider, this.btnViderSpider });

            // ════════════════════════════════════════════════════════════════
            //  ONGLET BZZFLY
            //  Rows: titre=20, sep=60, nom=72, pv=110, pos=148, danger=186,
            //        vit=224, vol=262, bruit=300, chk=338, btn=386
            // ════════════════════════════════════════════════════════════════

            this.lblBzzFlyTitre.Text = "Creer un insecte volant (BzzFly) ennemi";
            this.lblBzzFlyTitre.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblBzzFlyTitre.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBzzFlyTitre.Location = new System.Drawing.Point(10, 20);
            this.lblBzzFlyTitre.Size = new System.Drawing.Size(500, 25);

            this.sepBzzFly.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sepBzzFly.Location = new System.Drawing.Point(10, 60);
            this.sepBzzFly.Size = new System.Drawing.Size(510, 2);

            this.lblBzzFlyNom.Text = "Nom :";
            this.lblBzzFlyNom.Location = new System.Drawing.Point(20, 72);
            this.lblBzzFlyNom.Size = new System.Drawing.Size(115, 23);
            this.txtBzzFlyNom.Location = new System.Drawing.Point(140, 72);
            this.txtBzzFlyNom.Size = new System.Drawing.Size(200, 23);
            this.txtBzzFlyNom.PlaceholderText = "ex: BzzFly Rapide";

            this.lblBzzFlyPV.Text = "Points de vie :";
            this.lblBzzFlyPV.Location = new System.Drawing.Point(20, 110);
            this.lblBzzFlyPV.Size = new System.Drawing.Size(115, 23);
            this.numBzzFlyPV.Location = new System.Drawing.Point(140, 110);
            this.numBzzFlyPV.Size = new System.Drawing.Size(80, 23);
            this.numBzzFlyPV.Minimum = 0;
            this.numBzzFlyPV.Maximum = 100;
            this.numBzzFlyPV.Value = 100;

            this.lblBzzFlyPos.Text = "Position (X, Y) :";
            this.lblBzzFlyPos.Location = new System.Drawing.Point(20, 148);
            this.lblBzzFlyPos.Size = new System.Drawing.Size(115, 23);
            this.lblBzzFlyX.Text = "X:";
            this.lblBzzFlyX.Location = new System.Drawing.Point(140, 148);
            this.lblBzzFlyX.Size = new System.Drawing.Size(20, 23);
            this.numBzzFlyX.Location = new System.Drawing.Point(162, 148);
            this.numBzzFlyX.Size = new System.Drawing.Size(70, 23);
            this.numBzzFlyX.Minimum = -10;
            this.numBzzFlyX.Maximum = 10;
            this.lblBzzFlyY.Text = "Y:";
            this.lblBzzFlyY.Location = new System.Drawing.Point(245, 148);
            this.lblBzzFlyY.Size = new System.Drawing.Size(20, 23);
            this.numBzzFlyY.Location = new System.Drawing.Point(267, 148);
            this.numBzzFlyY.Size = new System.Drawing.Size(70, 23);
            this.numBzzFlyY.Minimum = -10;
            this.numBzzFlyY.Maximum = 10;

            this.lblBzzFlyDanger.Text = "Niveau de danger :";
            this.lblBzzFlyDanger.Location = new System.Drawing.Point(20, 186);
            this.lblBzzFlyDanger.Size = new System.Drawing.Size(115, 23);
            this.numBzzFlyDanger.Location = new System.Drawing.Point(140, 186);
            this.numBzzFlyDanger.Size = new System.Drawing.Size(80, 23);
            this.numBzzFlyDanger.Minimum = 1;
            this.numBzzFlyDanger.Maximum = 10;
            this.numBzzFlyDanger.Value = 1;

            this.lblBzzFlyVitesse.Text = "Vitesse (sol) :";
            this.lblBzzFlyVitesse.Location = new System.Drawing.Point(20, 224);
            this.lblBzzFlyVitesse.Size = new System.Drawing.Size(115, 23);
            this.numBzzFlyVitesse.Location = new System.Drawing.Point(140, 224);
            this.numBzzFlyVitesse.Size = new System.Drawing.Size(80, 23);
            this.numBzzFlyVitesse.Minimum = 1;
            this.numBzzFlyVitesse.Maximum = 5;
            this.numBzzFlyVitesse.Value = 1;

            this.lblBzzFlyVitesseVol.Text = "Vitesse de vol :";
            this.lblBzzFlyVitesseVol.Location = new System.Drawing.Point(20, 262);
            this.lblBzzFlyVitesseVol.Size = new System.Drawing.Size(115, 23);
            this.numBzzFlyVitesseVol.Location = new System.Drawing.Point(140, 262);
            this.numBzzFlyVitesseVol.Size = new System.Drawing.Size(80, 23);
            this.numBzzFlyVitesseVol.Minimum = 1;
            this.numBzzFlyVitesseVol.Maximum = 20;
            this.numBzzFlyVitesseVol.Value = 1;
            this.lblVolInfo.Text = "(1-20)";
            this.lblVolInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblVolInfo.Location = new System.Drawing.Point(230, 262);
            this.lblVolInfo.Size = new System.Drawing.Size(60, 23);

            this.lblBruit.Text = "Bruit emis :";
            this.lblBruit.Location = new System.Drawing.Point(20, 300);
            this.lblBruit.Size = new System.Drawing.Size(115, 23);
            this.txtBruit.Location = new System.Drawing.Point(140, 300);
            this.txtBruit.Size = new System.Drawing.Size(150, 23);
            this.txtBruit.Text = "Bzzzz";

            this.chkBzzFlyVenimeux.Text = "Est venimeux";
            this.chkBzzFlyVenimeux.Location = new System.Drawing.Point(140, 338);
            this.chkBzzFlyVenimeux.Size = new System.Drawing.Size(150, 23);
            this.chkPeutVoler.Text = "Peut voler";
            this.chkPeutVoler.Location = new System.Drawing.Point(300, 338);
            this.chkPeutVoler.Size = new System.Drawing.Size(120, 23);
            this.chkPeutVoler.Checked = true;

            this.btnAjouterBzzFly.Text = "Ajouter BzzFly";
            this.btnAjouterBzzFly.Location = new System.Drawing.Point(140, 386);
            this.btnAjouterBzzFly.Size = new System.Drawing.Size(150, 35);
            this.btnAjouterBzzFly.BackColor = System.Drawing.Color.FromArgb(200, 120, 0);
            this.btnAjouterBzzFly.ForeColor = System.Drawing.Color.White;
            this.btnAjouterBzzFly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterBzzFly.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnAjouterBzzFly.Click += new System.EventHandler(this.btnAjouterBzzFly_Click);

            this.btnViderBzzFly.Text = "Vider";
            this.btnViderBzzFly.Location = new System.Drawing.Point(300, 386);
            this.btnViderBzzFly.Size = new System.Drawing.Size(90, 35);
            this.btnViderBzzFly.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnViderBzzFly.ForeColor = System.Drawing.Color.White;
            this.btnViderBzzFly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViderBzzFly.Click += new System.EventHandler(this.btnViderBzzFly_Click);

            this.tabBzzFly.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblBzzFlyTitre, this.sepBzzFly,
                this.lblBzzFlyNom, this.txtBzzFlyNom,
                this.lblBzzFlyPV, this.numBzzFlyPV,
                this.lblBzzFlyPos, this.lblBzzFlyX, this.numBzzFlyX,
                this.lblBzzFlyY, this.numBzzFlyY,
                this.lblBzzFlyDanger, this.numBzzFlyDanger,
                this.lblBzzFlyVitesse, this.numBzzFlyVitesse,
                this.lblBzzFlyVitesseVol, this.numBzzFlyVitesseVol, this.lblVolInfo,
                this.lblBruit, this.txtBruit,
                this.chkBzzFlyVenimeux, this.chkPeutVoler,
                this.btnAjouterBzzFly, this.btnViderBzzFly });

            // ════════════════════════════════════════════════════════════════
            //  ONGLET ITEMS
            //  Rows: titre=20, sep=60, type=72, desc=110, pos=155,
            //        val=193, prop=231, btn=284
            // ════════════════════════════════════════════════════════════════

            this.lblItemTitre.Text = "Placer un objet (Item) dans la foret";
            this.lblItemTitre.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblItemTitre.ForeColor = System.Drawing.Color.Purple;
            this.lblItemTitre.Location = new System.Drawing.Point(10, 20);
            this.lblItemTitre.Size = new System.Drawing.Size(500, 25);

            this.sepItems.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sepItems.Location = new System.Drawing.Point(10, 60);
            this.sepItems.Size = new System.Drawing.Size(510, 2);

            this.lblTypeItem.Text = "Type d'item :";
            this.lblTypeItem.Location = new System.Drawing.Point(20, 72);
            this.lblTypeItem.Size = new System.Drawing.Size(115, 23);
            this.cmbTypeItem.Location = new System.Drawing.Point(140, 72);
            this.cmbTypeItem.Size = new System.Drawing.Size(180, 23);
            this.cmbTypeItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeItem.Items.AddRange(new object[] { "Berry", "Red Potion", "Blue Potion" });
            this.cmbTypeItem.SelectedIndex = 0;
            this.cmbTypeItem.SelectedIndexChanged += new System.EventHandler(this.cmbTypeItem_SelectedIndexChanged);

            this.lblTypeDescription.Text = "Berry - Soigne la creature qui marche dessus.";
            this.lblTypeDescription.Location = new System.Drawing.Point(20, 110);
            this.lblTypeDescription.Size = new System.Drawing.Size(510, 35);
            this.lblTypeDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblTypeDescription.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);

            this.lblItemPos.Text = "Position (X, Y) :";
            this.lblItemPos.Location = new System.Drawing.Point(20, 155);
            this.lblItemPos.Size = new System.Drawing.Size(115, 23);
            this.lblItemX.Text = "X:";
            this.lblItemX.Location = new System.Drawing.Point(140, 155);
            this.lblItemX.Size = new System.Drawing.Size(20, 23);
            this.numItemX.Location = new System.Drawing.Point(162, 155);
            this.numItemX.Size = new System.Drawing.Size(70, 23);
            this.numItemX.Minimum = -10;
            this.numItemX.Maximum = 10;
            this.lblItemY.Text = "Y:";
            this.lblItemY.Location = new System.Drawing.Point(245, 155);
            this.lblItemY.Size = new System.Drawing.Size(20, 23);
            this.numItemY.Location = new System.Drawing.Point(267, 155);
            this.numItemY.Size = new System.Drawing.Size(70, 23);
            this.numItemY.Minimum = -10;
            this.numItemY.Maximum = 10;

            this.lblItemValeurInfo.Text = "Points de soin :";
            this.lblItemValeurInfo.Location = new System.Drawing.Point(20, 193);
            this.lblItemValeurInfo.Size = new System.Drawing.Size(115, 23);
            this.numItemValeur.Location = new System.Drawing.Point(140, 193);
            this.numItemValeur.Size = new System.Drawing.Size(80, 23);
            this.numItemValeur.Minimum = 1;
            this.numItemValeur.Maximum = 50;
            this.numItemValeur.Value = 5;

            this.lblSmurfProp.Text = "Proprietaire :";
            this.lblSmurfProp.Location = new System.Drawing.Point(20, 231);
            this.lblSmurfProp.Size = new System.Drawing.Size(115, 23);
            this.cmbSmurfProprietaire.Location = new System.Drawing.Point(140, 231);
            this.cmbSmurfProprietaire.Size = new System.Drawing.Size(250, 23);
            this.cmbSmurfProprietaire.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblPropInfo.Text = "(optionnel)";
            this.lblPropInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblPropInfo.Location = new System.Drawing.Point(400, 231);
            this.lblPropInfo.Size = new System.Drawing.Size(80, 23);

            this.btnAjouterItem.Text = "Placer l'Item";
            this.btnAjouterItem.Location = new System.Drawing.Point(140, 284);
            this.btnAjouterItem.Size = new System.Drawing.Size(160, 35);
            this.btnAjouterItem.BackColor = System.Drawing.Color.Purple;
            this.btnAjouterItem.ForeColor = System.Drawing.Color.White;
            this.btnAjouterItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterItem.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnAjouterItem.Click += new System.EventHandler(this.btnAjouterItem_Click);

            this.tabItems.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblItemTitre, this.sepItems,
                this.lblTypeItem, this.cmbTypeItem,
                this.lblTypeDescription,
                this.lblItemPos, this.lblItemX, this.numItemX,
                this.lblItemY, this.numItemY,
                this.lblItemValeurInfo, this.numItemValeur,
                this.lblSmurfProp, this.cmbSmurfProprietaire, this.lblPropInfo,
                this.btnAjouterItem });

            // ════════════════════════════════════════════════════════════════
            //  ONGLET JEU
            //  Rows: titre=20, sep=60, info=80, nom=145, btn_init=193,
            //        sep2=253, reset_info=273, btn_reset=311
            // ════════════════════════════════════════════════════════════════

            this.lblJeuTitre.Text = "Initialisation et Reset de la partie";
            this.lblJeuTitre.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblJeuTitre.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblJeuTitre.Location = new System.Drawing.Point(10, 20);
            this.lblJeuTitre.Size = new System.Drawing.Size(500, 25);

            this.sepInit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sepInit.Location = new System.Drawing.Point(10, 60);
            this.sepInit.Size = new System.Drawing.Size(510, 2);

            this.lblInitInfo.Text = "Initialise une partie : heros Smurf + 1 Spider + 1 BzzFly\n+ 1 Berry + 1 RedPotion + 1 BluePotion a des positions aleatoires.";
            this.lblInitInfo.Location = new System.Drawing.Point(20, 80);
            this.lblInitInfo.Size = new System.Drawing.Size(490, 55);
            this.lblInitInfo.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular);
            this.lblInitInfo.ForeColor = System.Drawing.Color.DimGray;

            this.lblInitNom.Text = "Nom du heros Smurf :";
            this.lblInitNom.Location = new System.Drawing.Point(20, 145);
            this.lblInitNom.Size = new System.Drawing.Size(160, 23);
            this.txtInitNom.Location = new System.Drawing.Point(185, 145);
            this.txtInitNom.Size = new System.Drawing.Size(200, 23);
            this.txtInitNom.PlaceholderText = "Schtroumpf";

            this.btnInitPartie.Text = "Demarrer une Partie";
            this.btnInitPartie.Location = new System.Drawing.Point(185, 193);
            this.btnInitPartie.Size = new System.Drawing.Size(200, 40);
            this.btnInitPartie.BackColor = System.Drawing.Color.FromArgb(30, 130, 200);
            this.btnInitPartie.ForeColor = System.Drawing.Color.White;
            this.btnInitPartie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInitPartie.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnInitPartie.Click += new System.EventHandler(this.btnInitPartie_Click);

            this.sepReset.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sepReset.Location = new System.Drawing.Point(10, 253);
            this.sepReset.Size = new System.Drawing.Size(510, 2);

            this.lblResetInfo.Text = "Le Reset supprime TOUTES les donnees (Smurfs, Bugs, Items).";
            this.lblResetInfo.Location = new System.Drawing.Point(20, 273);
            this.lblResetInfo.Size = new System.Drawing.Size(490, 23);
            this.lblResetInfo.ForeColor = System.Drawing.Color.DarkRed;
            this.lblResetInfo.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);

            this.btnResetPartie.Text = "Reset complet de la BD";
            this.btnResetPartie.Location = new System.Drawing.Point(185, 311);
            this.btnResetPartie.Size = new System.Drawing.Size(200, 40);
            this.btnResetPartie.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.btnResetPartie.ForeColor = System.Drawing.Color.White;
            this.btnResetPartie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPartie.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnResetPartie.Click += new System.EventHandler(this.btnResetPartie_Click);

            this.tabInit.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblJeuTitre, this.sepInit,
                this.lblInitInfo,
                this.lblInitNom, this.txtInitNom,
                this.btnInitPartie,
                this.sepReset,
                this.lblResetInfo,
                this.btnResetPartie });

            // ════════════════════════════════════════════════════════════════
            //  BARRE DU BAS
            // ════════════════════════════════════════════════════════════════
            this.lblStatut.Text = "Pret.";
            this.lblStatut.Location = new System.Drawing.Point(10, 600);
            this.lblStatut.Size = new System.Drawing.Size(430, 40);
            this.lblStatut.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular);
            this.lblStatut.ForeColor = System.Drawing.Color.DarkGreen;

            this.btnOuvrirDashboard.Text = "Voir les donnees (Form2)";
            this.btnOuvrirDashboard.Location = new System.Drawing.Point(440, 598);
            this.btnOuvrirDashboard.Size = new System.Drawing.Size(195, 40);
            this.btnOuvrirDashboard.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.btnOuvrirDashboard.ForeColor = System.Drawing.Color.White;
            this.btnOuvrirDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOuvrirDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnOuvrirDashboard.Click += new System.EventHandler(this.btnOuvrirDashboard_Click);

            // ════════════════════════════════════════════════════════════════
            //  FORM
            // ════════════════════════════════════════════════════════════════
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.tabControl, this.lblStatut, this.btnOuvrirDashboard });
            this.Text = "SmurfGame - Gestionnaire de la Foret Magique";
            this.Size = new System.Drawing.Size(660, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular);

            // ─── EndInit ─────────────────────────────────────────────────────
            this.tabControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numSmurfPV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSmurfX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSmurfY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderPV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderDanger)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpiderVitesse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyPV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyDanger)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyVitesse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBzzFlyVitesseVol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numItemX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numItemY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numItemValeur)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // ─── Déclarations des champs ─────────────────────────────────────────

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabSmurf, tabSpider, tabBzzFly, tabItems, tabInit;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.Button btnOuvrirDashboard;

        private System.Windows.Forms.Label lblSmurfTitre, sepSmurf, lblSmurfPVRange, lblSmurfPosRange;
        private System.Windows.Forms.Label lblSpiderTitre, sepSpider, lblSpiderDangerInfo, lblSpiderVitesseInfo;
        private System.Windows.Forms.Label lblBzzFlyTitre, sepBzzFly, lblVolInfo;
        private System.Windows.Forms.Label lblItemTitre, sepItems, lblPropInfo;
        private System.Windows.Forms.Label lblJeuTitre, sepInit, sepReset, lblResetInfo;

        private System.Windows.Forms.Label lblSmurfNom, lblSmurfPV, lblSmurfPos, lblSmurfX, lblSmurfY, lblCouleurBonnet;
        private System.Windows.Forms.TextBox txtSmurfNom, txtCouleurBonnet;
        private System.Windows.Forms.NumericUpDown numSmurfPV, numSmurfX, numSmurfY;
        private System.Windows.Forms.CheckBox chkGrandSchtroumpf;
        private System.Windows.Forms.Button btnAjouterSmurf, btnViderSmurf;

        private System.Windows.Forms.Label lblSpiderNom, lblSpiderPV, lblSpiderPos, lblSpiderX, lblSpiderY, lblSpiderDanger, lblSpiderVitesse;
        private System.Windows.Forms.TextBox txtSpiderNom;
        private System.Windows.Forms.NumericUpDown numSpiderPV, numSpiderX, numSpiderY, numSpiderDanger, numSpiderVitesse;
        private System.Windows.Forms.CheckBox chkSpiderVenimeux, chkWebActif;
        private System.Windows.Forms.Button btnAjouterSpider, btnViderSpider;

        private System.Windows.Forms.Label lblBzzFlyNom, lblBzzFlyPV, lblBzzFlyPos, lblBzzFlyX, lblBzzFlyY;
        private System.Windows.Forms.Label lblBzzFlyDanger, lblBzzFlyVitesse, lblBzzFlyVitesseVol, lblBruit;
        private System.Windows.Forms.TextBox txtBzzFlyNom, txtBruit;
        private System.Windows.Forms.NumericUpDown numBzzFlyPV, numBzzFlyX, numBzzFlyY, numBzzFlyDanger, numBzzFlyVitesse, numBzzFlyVitesseVol;
        private System.Windows.Forms.CheckBox chkBzzFlyVenimeux, chkPeutVoler;
        private System.Windows.Forms.Button btnAjouterBzzFly, btnViderBzzFly;

        private System.Windows.Forms.Label lblTypeItem, lblTypeDescription, lblItemX, lblItemY, lblItemValeurInfo, lblSmurfProp, lblItemPos;
        private System.Windows.Forms.ComboBox cmbTypeItem, cmbSmurfProprietaire;
        private System.Windows.Forms.NumericUpDown numItemX, numItemY, numItemValeur;
        private System.Windows.Forms.Button btnAjouterItem;

        private System.Windows.Forms.Label lblInitNom, lblInitInfo;
        private System.Windows.Forms.TextBox txtInitNom;
        private System.Windows.Forms.Button btnInitPartie, btnResetPartie;
    }
}