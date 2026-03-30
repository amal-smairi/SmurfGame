using SmurfGameBD.Model;
using SmurfGameBD.Services;
using SmurfDashboard.Forms;

namespace SmurfDashboard.Forms;

/// <summary>
/// Dashboard principal de gestion de la base de données SmurfGameDB.
/// 5 onglets : Smurf | Spider | BzzFly | Items | Jeu
/// Les Items (Berry / RedPotion / BluePotion) sont gérés ICI, pas dans le jeu.
/// Conforme au sujet PDF (héritage TPH, logique items).
/// </summary>
public partial class FormGestion : Form
{
    // ─── Contrôles ───────────────────────────────────────────────────────────
    private TabControl tabControl = new();
    private TabPage tabSmurf=new(),tabSpider=new(),tabBzzFly=new(),tabItems=new(),tabJeu=new();
    private Label lblStatut = new();
    private Button btnVoirDonnees = new();

    // Smurf
    private TextBox txtSmurfNom=new(),txtCouleurBonnet=new();
    private NumericUpDown numSmurfPV=new(),numSmurfX=new(),numSmurfY=new();
    private CheckBox chkGrandSchtroumpf=new();

    // Spider
    private TextBox txtSpiderNom=new();
    private NumericUpDown numSpiderPV=new(),numSpiderX=new(),numSpiderY=new(),numSpiderDanger=new(),numSpiderVitesse=new();
    private CheckBox chkSpiderVenimeux=new(),chkWebActif=new();

    // BzzFly
    private TextBox txtBzzFlyNom=new(),txtBruit=new();
    private NumericUpDown numBzzFlyPV=new(),numBzzFlyX=new(),numBzzFlyY=new(),numBzzFlyDanger=new(),numBzzFlyVitesse=new(),numBzzFlyVitVol=new();
    private CheckBox chkBzzFlyVenimeux=new(),chkPeutVoler=new();

    // Items
    private ComboBox cmbTypeItem=new(),cmbSmurfOwner=new();
    private NumericUpDown numItemX=new(),numItemY=new(),numItemValeur=new();
    private Label lblTypeDesc=new(),lblItemValeurInfo=new();

    // Jeu
    private TextBox txtInitNom=new();

    public FormGestion()
    {
        InitializeComponent();
        ChargerSmurfsDansCombo();
        tabControl.SelectedIndex = 0;
    }

    private void InitializeComponent()
    {
        Text = "SmurfGame - Gestion Base de Donnees";
        Size = new Size(660, 720);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.WhiteSmoke;
        Font = new Font("Segoe UI", 9f);

        // NumericUpDown init helpers
        void InitNum(NumericUpDown n, decimal min, decimal max, decimal val=0)
        { n.Minimum=min; n.Maximum=max; n.Value=val; }

        InitNum(numSmurfPV, 0, 100, 100); InitNum(numSmurfX,-10,10); InitNum(numSmurfY,-10,10);
        InitNum(numSpiderPV,0,100,100); InitNum(numSpiderX,-10,10); InitNum(numSpiderY,-10,10);
        InitNum(numSpiderDanger,1,10,1); InitNum(numSpiderVitesse,1,5,1);
        InitNum(numBzzFlyPV,0,100,100); InitNum(numBzzFlyX,-10,10); InitNum(numBzzFlyY,-10,10);
        InitNum(numBzzFlyDanger,1,10,1); InitNum(numBzzFlyVitesse,1,5,1); InitNum(numBzzFlyVitVol,1,20,1);
        InitNum(numItemX,-10,10); InitNum(numItemY,-10,10);
        InitNum(numItemValeur,1,50,5);

        txtCouleurBonnet.Text = "Blanc"; txtBruit.Text = "Bzzzz"; chkPeutVoler.Checked = true;
        cmbTypeItem.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTypeItem.Items.AddRange(new object[]{"Berry","Red Potion","Blue Potion"});
        cmbTypeItem.SelectedIndex = 0;
        cmbTypeItem.SelectedIndexChanged += OnTypeItemChange;
        cmbSmurfOwner.DropDownStyle = ComboBoxStyle.DropDownList;

        BuildOngletSmurf();
        BuildOngletSpider();
        BuildOngletBzzFly();
        BuildOngletItems();
        BuildOngletJeu();

        tabControl.Controls.AddRange(new Control[]{tabSmurf,tabSpider,tabBzzFly,tabItems,tabJeu});
        tabControl.Font = new Font("Segoe UI",9.5f);
        tabControl.Location = new Point(10,10); tabControl.Size = new Size(622,580);
        tabSmurf.Text="Smurf"; tabSpider.Text="Spider"; tabBzzFly.Text="BzzFly";
        tabItems.Text="Items"; tabJeu.Text="Jeu";

        lblStatut.Text="Pret."; lblStatut.Location=new Point(10,598); lblStatut.Size=new Size(420,42);
        lblStatut.Font=new Font("Segoe UI",9f); lblStatut.ForeColor=Color.DarkGreen;

        btnVoirDonnees.Text="Voir les donnees (BD)"; btnVoirDonnees.Location=new Point(442,598);
        btnVoirDonnees.Size=new Size(200,40); btnVoirDonnees.FlatStyle=FlatStyle.Flat;
        btnVoirDonnees.BackColor=Color.FromArgb(50,50,50); btnVoirDonnees.ForeColor=Color.White;
        btnVoirDonnees.Font=new Font("Segoe UI",9.5f,FontStyle.Bold);
        btnVoirDonnees.Click += (_, _) => { new FormVueBD().ShowDialog(); ChargerSmurfsDansCombo(); };

        Controls.AddRange(new Control[]{tabControl,lblStatut,btnVoirDonnees});
    }

    // ── Helpers layout ────────────────────────────────────────────────────────
    private static Label Lbl(string t, int x, int y, int w=115) =>
        new() { Text=t, Location=new Point(x,y), Size=new Size(w,23) };

    private static Label Sep(int y) =>
        new() { BorderStyle=BorderStyle.Fixed3D, Location=new Point(10,y), Size=new Size(590,2) };

    private Button BtnAjouter(string t, Color c, EventHandler h)
    {
        var b = new Button { Text=t, Size=new Size(150,35), FlatStyle=FlatStyle.Flat,
            BackColor=c, ForeColor=Color.White, Font=new Font("Segoe UI",9.5f,FontStyle.Bold) };
        b.Click+=h; return b;
    }

    private Button BtnVider(EventHandler h)
    {
        var b = new Button { Text="Vider", Size=new Size(90,35), FlatStyle=FlatStyle.Flat,
            BackColor=Color.FromArgb(200,60,60), ForeColor=Color.White };
        b.Click+=h; return b;
    }

    // ═══════════════════════ ONGLET SMURF ════════════════════════════════════
    private void BuildOngletSmurf()
    {
        var btnA = BtnAjouter("Ajouter Smurf", Color.FromArgb(0,150,80), btnAjouterSmurf_Click);
        var btnV = BtnVider((_, _) => ViderSmurf());
        btnA.Location=new Point(140,272); btnV.Location=new Point(300,272);

        tabSmurf.Controls.AddRange(new Control[]
        {
            new Label{Text="Creer un nouveau Smurf",Font=new Font("Segoe UI",10f,FontStyle.Bold),
                ForeColor=Color.FromArgb(0,100,200),Location=new Point(10,20),Size=new Size(500,25)},
            Sep(60),
            Lbl("Nom :",20,72), PlaceCtrl(txtSmurfNom,140,72,200,"ex: Schtroumpf Grognon"),
            Lbl("Points de vie :",20,110), PlaceCtrl(numSmurfPV,140,110,80),
            new Label{Text="(0-100)",ForeColor=Color.Gray,Location=new Point(230,110),Size=new Size(70,23)},
            Lbl("Position (X,Y) :",20,148),
            new Label{Text="X:",Location=new Point(140,148),Size=new Size(20,23)}, PlaceCtrl(numSmurfX,162,148,70),
            new Label{Text="Y:",Location=new Point(245,148),Size=new Size(20,23)}, PlaceCtrl(numSmurfY,267,148,70),
            new Label{Text="(-10 a 10)",ForeColor=Color.Gray,Location=new Point(350,148),Size=new Size(80,23)},
            Lbl("Couleur bonnet :",20,186), PlaceCtrl(txtCouleurBonnet,140,186,150),
            PlaceCtrl(chkGrandSchtroumpf,140,224, txt:"Est le Grand Schtroumpf"),
            btnA, btnV
        });
    }

    private void btnAjouterSmurf_Click(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSmurfNom.Text)) { Err("Nom obligatoire."); return; }
        GameManagercs.AddSmurf(new Smurf
        {
            Nom=txtSmurfNom.Text.Trim(), PointsDeVie=(int)numSmurfPV.Value,
            PositionX=(int)numSmurfX.Value, PositionY=(int)numSmurfY.Value,
            CouleurBonnet=string.IsNullOrWhiteSpace(txtCouleurBonnet.Text)?"Blanc":txtCouleurBonnet.Text.Trim(),
            EstGrandSchtroumpf=chkGrandSchtroumpf.Checked, Items=new List<Item?>()
        });
        Ok($"Smurf \"{txtSmurfNom.Text.Trim()}\" ajoute."); ViderSmurf(); ChargerSmurfsDansCombo();
    }

    private void ViderSmurf() { txtSmurfNom.Clear(); numSmurfPV.Value=100; numSmurfX.Value=0; numSmurfY.Value=0; txtCouleurBonnet.Text="Blanc"; chkGrandSchtroumpf.Checked=false; }

    // ═══════════════════════ ONGLET SPIDER ════════════════════════════════════
    private void BuildOngletSpider()
    {
        var btnA = BtnAjouter("Ajouter Spider", Color.FromArgb(180,30,30), btnAjouterSpider_Click);
        var btnV = BtnVider((_, _) => ViderSpider());
        btnA.Location=new Point(140,310); btnV.Location=new Point(300,310);

        tabSpider.Controls.AddRange(new Control[]
        {
            new Label{Text="Creer une araignee (Spider) ennemie",Font=new Font("Segoe UI",10f,FontStyle.Bold),
                ForeColor=Color.DarkRed,Location=new Point(10,20),Size=new Size(500,25)},
            Sep(60),
            Lbl("Nom :",20,72), PlaceCtrl(txtSpiderNom,140,72,200,"ex: Araignee Noire"),
            Lbl("Points de vie :",20,110), PlaceCtrl(numSpiderPV,140,110,80),
            Lbl("Position (X,Y) :",20,148),
            new Label{Text="X:",Location=new Point(140,148),Size=new Size(20,23)}, PlaceCtrl(numSpiderX,162,148,70),
            new Label{Text="Y:",Location=new Point(245,148),Size=new Size(20,23)}, PlaceCtrl(numSpiderY,267,148,70),
            Lbl("Niveau danger :",20,186), PlaceCtrl(numSpiderDanger,140,186,80),
            new Label{Text="(1-10)",ForeColor=Color.Gray,Location=new Point(230,186),Size=new Size(60,23)},
            Lbl("Vitesse :",20,224), PlaceCtrl(numSpiderVitesse,140,224,80),
            new Label{Text="(1-5)",ForeColor=Color.Gray,Location=new Point(230,224),Size=new Size(60,23)},
            PlaceCtrl(chkSpiderVenimeux,140,262,txt:"Est venimeux"),
            PlaceCtrl(chkWebActif,300,262,txt:"Possede toile active"),
            btnA, btnV
        });
    }

    private void btnAjouterSpider_Click(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSpiderNom.Text)) { Err("Nom obligatoire."); return; }
        GameManagercs.AddSpider(new Spider
        {
            Nom=txtSpiderNom.Text.Trim(), PointsDeVie=(int)numSpiderPV.Value,
            PositionX=(int)numSpiderX.Value, PositionY=(int)numSpiderY.Value,
            NiveauDanger=(int)numSpiderDanger.Value, Vitesse=(int)numSpiderVitesse.Value,
            EstVenimeux=chkSpiderVenimeux.Checked, PossedeSiteWebActif=chkWebActif.Checked
        });
        Ok($"Spider \"{txtSpiderNom.Text.Trim()}\" ajoute."); ViderSpider();
    }

    private void ViderSpider() { txtSpiderNom.Clear(); numSpiderPV.Value=100; numSpiderX.Value=0; numSpiderY.Value=0; numSpiderDanger.Value=1; numSpiderVitesse.Value=1; chkSpiderVenimeux.Checked=false; chkWebActif.Checked=false; }

    // ═══════════════════════ ONGLET BZZFLY ════════════════════════════════════
    private void BuildOngletBzzFly()
    {
        var btnA = BtnAjouter("Ajouter BzzFly", Color.FromArgb(200,120,0), btnAjouterBzzFly_Click);
        var btnV = BtnVider((_, _) => ViderBzzFly());
        btnA.Location=new Point(140,386); btnV.Location=new Point(300,386);

        tabBzzFly.Controls.AddRange(new Control[]
        {
            new Label{Text="Creer un insecte volant (BzzFly)",Font=new Font("Segoe UI",10f,FontStyle.Bold),
                ForeColor=Color.DarkOrange,Location=new Point(10,20),Size=new Size(500,25)},
            Sep(60),
            Lbl("Nom :",20,72), PlaceCtrl(txtBzzFlyNom,140,72,200,"ex: BzzFly Rapide"),
            Lbl("Points de vie :",20,110), PlaceCtrl(numBzzFlyPV,140,110,80),
            Lbl("Position (X,Y) :",20,148),
            new Label{Text="X:",Location=new Point(140,148),Size=new Size(20,23)}, PlaceCtrl(numBzzFlyX,162,148,70),
            new Label{Text="Y:",Location=new Point(245,148),Size=new Size(20,23)}, PlaceCtrl(numBzzFlyY,267,148,70),
            Lbl("Niveau danger :",20,186), PlaceCtrl(numBzzFlyDanger,140,186,80),
            Lbl("Vitesse sol :",20,224),   PlaceCtrl(numBzzFlyVitesse,140,224,80),
            Lbl("Vitesse vol :",20,262),   PlaceCtrl(numBzzFlyVitVol,140,262,80),
            new Label{Text="(1-20)",ForeColor=Color.Gray,Location=new Point(230,262),Size=new Size(60,23)},
            Lbl("Bruit emis :",20,300),    PlaceCtrl(txtBruit,140,300,150),
            PlaceCtrl(chkBzzFlyVenimeux,140,338,txt:"Est venimeux"),
            PlaceCtrl(chkPeutVoler,300,338,txt:"Peut voler"),
            btnA, btnV
        });
    }

    private void btnAjouterBzzFly_Click(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBzzFlyNom.Text)) { Err("Nom obligatoire."); return; }
        GameManagercs.AddBzzFly(new BzzFly
        {
            Nom=txtBzzFlyNom.Text.Trim(), PointsDeVie=(int)numBzzFlyPV.Value,
            PositionX=(int)numBzzFlyX.Value, PositionY=(int)numBzzFlyY.Value,
            NiveauDanger=(int)numBzzFlyDanger.Value, Vitesse=(int)numBzzFlyVitesse.Value,
            VitesseVol=(int)numBzzFlyVitVol.Value, PeutVoler=chkPeutVoler.Checked,
            EstVenimeux=chkBzzFlyVenimeux.Checked,
            Bruit=string.IsNullOrWhiteSpace(txtBruit.Text)?"Bzzzz":txtBruit.Text.Trim()
        });
        Ok($"BzzFly \"{txtBzzFlyNom.Text.Trim()}\" ajoute."); ViderBzzFly();
    }

    private void ViderBzzFly() { txtBzzFlyNom.Clear(); numBzzFlyPV.Value=100; numBzzFlyX.Value=0; numBzzFlyY.Value=0; numBzzFlyDanger.Value=1; numBzzFlyVitesse.Value=1; numBzzFlyVitVol.Value=1; chkBzzFlyVenimeux.Checked=false; chkPeutVoler.Checked=true; txtBruit.Text="Bzzzz"; }

    // ═══════════════════════ ONGLET ITEMS ════════════════════════════════════
    private void BuildOngletItems()
    {
        lblTypeDesc = new Label { Location=new Point(20,110), Size=new Size(590,40),
            ForeColor=Color.DimGray, Font=new Font("Segoe UI",9f,FontStyle.Italic) };
        lblItemValeurInfo = new Label { Text="Points de soin :", Location=new Point(20,193), Size=new Size(115,23) };

        var btnA = BtnAjouter("Placer l'Item", Color.Purple, btnAjouterItem_Click);
        btnA.Location=new Point(140,290);

        tabItems.Controls.AddRange(new Control[]
        {
            new Label{Text="Placer un objet (Item) dans la foret",Font=new Font("Segoe UI",10f,FontStyle.Bold),
                ForeColor=Color.Purple,Location=new Point(10,20),Size=new Size(500,25)},
            new Label{Text="Conforme au PDF : Berry → soigne la creature / RedPotion → UNIQUEMENT Smurf (amplifie) / BluePotion → TOUTES les creatures",
                Font=new Font("Segoe UI",8f,FontStyle.Italic),ForeColor=Color.FromArgb(0,100,0),Location=new Point(10,46),Size=new Size(620,32)},
            Sep(85),
            Lbl("Type d'item :",20,96), PlaceCtrl(cmbTypeItem,140,96,180),
            lblTypeDesc,
            Lbl("Position (X,Y) :",20,160),
            new Label{Text="X:",Location=new Point(140,160),Size=new Size(20,23)}, PlaceCtrl(numItemX,162,160,70),
            new Label{Text="Y:",Location=new Point(245,160),Size=new Size(20,23)}, PlaceCtrl(numItemY,267,160,70),
            lblItemValeurInfo, PlaceCtrl(numItemValeur,140,193,80),
            Lbl("Proprietaire :",20,231), PlaceCtrl(cmbSmurfOwner,140,231,280),
            new Label{Text="(optionnel)",ForeColor=Color.Gray,Location=new Point(430,231),Size=new Size(80,23)},
            btnA
        });

        OnTypeItemChange(null, EventArgs.Empty); // init description
    }

    private void OnTypeItemChange(object? s, EventArgs e)
    {
        switch (cmbTypeItem.SelectedIndex)
        {
            case 0:
                lblItemValeurInfo.Text="Points de soin (1-10) :";
                numItemValeur.Minimum=1; numItemValeur.Maximum=10; numItemValeur.Value=5;
                lblTypeDesc.Text="Berry : soigne la creature qui marche dessus (+PointsDeSoin HP).";
                cmbSmurfOwner.Enabled=true; break;
            case 1:
                lblItemValeurInfo.Text="Points de soin (10-50) :";
                numItemValeur.Minimum=10; numItemValeur.Maximum=50; numItemValeur.Value=20;
                lblTypeDesc.Text="Red Potion : effet amplifie, UNIQUEMENT sur les Smurfs (faite par le Grand Schtroumpf).";
                cmbSmurfOwner.Enabled=false; cmbSmurfOwner.SelectedIndex=0; break;
            default:
                lblItemValeurInfo.Text="Points de soin global (1-20) :";
                numItemValeur.Minimum=1; numItemValeur.Maximum=20; numItemValeur.Value=5;
                lblTypeDesc.Text="Blue Potion : soigne TOUTES les creatures de la foret (Smurfs + Bugs).";
                cmbSmurfOwner.Enabled=true; break;
        }
    }

    private void btnAjouterItem_Click(object? s, EventArgs e)
    {
        Smurf? owner = cmbSmurfOwner.SelectedItem as Smurf;
        Item item = cmbTypeItem.SelectedIndex switch
        {
            0 => new Berry    { PositionX=(int)numItemX.Value, PositionY=(int)numItemY.Value, PointsDeSoin=(int)numItemValeur.Value, SmurfId=owner?.Id },
            1 => new RedPotion{ PositionX=(int)numItemX.Value, PositionY=(int)numItemY.Value, PointsDeSoin=(int)numItemValeur.Value },
            _ => new BluePotion{PositionX=(int)numItemX.Value, PositionY=(int)numItemY.Value, PointsDeSoinGlobal=(int)numItemValeur.Value, SmurfId=owner?.Id }
        };
        GameManagercs.AddItem(item);
        string own = owner!=null?$", Proprietaire: {owner.Nom}":"; libre sur la grille";
        Ok($"{cmbTypeItem.Text} ajoute en ({numItemX.Value},{numItemY.Value}){own}.");
    }

    // ═══════════════════════ ONGLET JEU ═══════════════════════════════════════
    private void BuildOngletJeu()
    {
        var btnInit = new Button { Text="Demarrer une Partie", Location=new Point(185,193), Size=new Size(200,40),
            FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(30,130,200), ForeColor=Color.White,
            Font=new Font("Segoe UI",10f,FontStyle.Bold) };
        btnInit.Click += (_, _) =>
        {
            string nom = txtInitNom.Text.Trim(); if (string.IsNullOrEmpty(nom)) nom="Schtroumpf";
            GameManagercs.InitializeGame(new Smurf{Nom=nom,PointsDeVie=100,CouleurBonnet="Blanc",Items=new List<Item?>()});
            ChargerSmurfsDansCombo();
            Ok($"Partie initialisee ! Smurf \"{nom}\" + 1 Spider + 1 BzzFly + 3 Items places aleatoirement.");
        };

        var btnReset = new Button { Text="Reset complet BD", Location=new Point(185,311), Size=new Size(200,40),
            FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(180,30,30), ForeColor=Color.White,
            Font=new Font("Segoe UI",10f,FontStyle.Bold) };
        btnReset.Click += (_, _) =>
        {
            if (MessageBox.Show("Reinitialiser TOUTE la base ?","Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            { GameManagercs.ResetGame(); ChargerSmurfsDansCombo(); Ok("Base de donnees reinitalisee."); }
        };

        tabJeu.Controls.AddRange(new Control[]
        {
            new Label{Text="Initialisation et Reset de la partie",Font=new Font("Segoe UI",10f,FontStyle.Bold),
                ForeColor=Color.DarkSlateBlue,Location=new Point(10,20),Size=new Size(500,25)},
            Sep(60),
            new Label{Text="Lance une partie : Smurf + 1 Spider + 1 BzzFly + 1 Berry + 1 RedPotion + 1 BluePotion.",
                Location=new Point(20,80),Size=new Size(560,40),ForeColor=Color.DimGray},
            Lbl("Nom du Smurf heros :",20,145,160), PlaceCtrl(txtInitNom,185,145,200,"Schtroumpf"),
            btnInit, Sep(260),
            new Label{Text="ATTENTION : le Reset supprime TOUTES les donnees (Smurfs, Bugs, Items).",
                Location=new Point(20,278),Size=new Size(560,23),ForeColor=Color.DarkRed,Font=new Font("Segoe UI",9f,FontStyle.Italic)},
            btnReset
        });
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────
    private void ChargerSmurfsDansCombo()
    {
        cmbSmurfOwner.Items.Clear();
        cmbSmurfOwner.Items.Add("-- Aucun (item libre) --");
        foreach (var s in GameManagercs.GetAllSmurfs()) cmbSmurfOwner.Items.Add(s);
        cmbSmurfOwner.SelectedIndex = 0;
    }

    private void Ok(string msg) { lblStatut.ForeColor=Color.DarkGreen; lblStatut.Text=msg; }
    private void Err(string msg) { lblStatut.ForeColor=Color.DarkRed; lblStatut.Text="ERREUR: "+msg; MessageBox.Show(msg,"Erreur",MessageBoxButtons.OK,MessageBoxIcon.Error); }

    // PlaceCtrl overloads
    private static Control PlaceCtrl(TextBox c, int x, int y, int w, string ph="") { c.Location=new Point(x,y); c.Size=new Size(w,23); c.PlaceholderText=ph; return c; }
    private static Control PlaceCtrl(NumericUpDown c, int x, int y, int w) { c.Location=new Point(x,y); c.Size=new Size(w,23); return c; }
    private static Control PlaceCtrl(ComboBox c, int x, int y, int w) { c.Location=new Point(x,y); c.Size=new Size(w,23); return c; }
    private static Control PlaceCtrl(CheckBox c, int x, int y, string txt="") { c.Location=new Point(x,y); c.Size=new Size(200,23); if(!string.IsNullOrEmpty(txt)) c.Text=txt; return c; }
}
