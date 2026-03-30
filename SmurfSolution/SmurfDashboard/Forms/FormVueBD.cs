using SmurfGameBD.Model;
using SmurfGameBD.Services;

namespace SmurfDashboard.Forms;

/// <summary>
/// Vue base de données — 3 onglets : Smurfs | Bugs | Items.
/// Lecture seule avec rafraîchissement et suppression par entité.
/// </summary>
public partial class FormVueBD : Form
{
    private DataGridView dgvSmurfs=new(), dgvBugs=new(), dgvItems=new();
    private Label lblSmurfs=new(), lblBugs=new(), lblItems=new();

    public FormVueBD()
    {
        InitializeComponent();
        Rafraichir();
    }

    private void InitializeComponent()
    {
        Text="Vue BD - SmurfGame"; Size=new Size(820,460);
        FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false;
        MinimizeBox=false; StartPosition=FormStartPosition.CenterScreen;

        var tab = new TabControl { Location=new Point(10,10), Size=new Size(790,360) };
        var tSmurfs = new TabPage("Smurfs");
        var tBugs   = new TabPage("Bugs (Spider / BzzFly)");
        var tItems  = new TabPage("Items");

        SetupDGV(dgvSmurfs, new[]{("ID",6),("Nom",20),("PV",8),("Position",14),("Bonnet",14),("Grand Schtroumpf",18),("Items",8)});
        SetupDGV(dgvBugs,   new[]{("ID",6),("Type",12),("Nom",18),("PV",8),("Position",14),("Danger",10),("Venimeux",10),("Extra",22)});
        SetupDGV(dgvItems,  new[]{("ID",8),("Type",20),("Position",20),("Valeur soin",18),("Smurf proprietaire",34)});

        lblSmurfs = new Label { AutoSize=true, Location=new Point(5,5), Font=new Font("Segoe UI",9,FontStyle.Bold) };
        lblBugs   = new Label { AutoSize=true, Location=new Point(5,5), Font=new Font("Segoe UI",9,FontStyle.Bold) };
        lblItems  = new Label { AutoSize=true, Location=new Point(5,5), Font=new Font("Segoe UI",9,FontStyle.Bold) };

        dgvSmurfs.Location=new Point(5,28); dgvSmurfs.Size=new Size(770,270);
        dgvBugs.Location  =new Point(5,28); dgvBugs.Size  =new Size(770,270);
        dgvItems.Location =new Point(5,28); dgvItems.Size =new Size(770,270);

        Button BtnDel(string t, EventHandler h)
        { var b=new Button{Text=t,Location=new Point(5,304),Size=new Size(160,26),UseVisualStyleBackColor=true}; b.Click+=h; return b; }

        tSmurfs.Controls.AddRange(new Control[]{lblSmurfs,dgvSmurfs,BtnDel("Vider les Smurfs",(_, _)=>{if(Confirm())GameManagercs.ClearSmurfs();Rafraichir();})});
        tBugs.Controls.AddRange(  new Control[]{lblBugs,  dgvBugs,  BtnDel("Vider les Bugs",  (_, _)=>{if(Confirm())GameManagercs.ClearBugs();  Rafraichir();})});
        tItems.Controls.AddRange( new Control[]{lblItems, dgvItems, BtnDel("Vider les Items", (_, _)=>{if(Confirm())GameManagercs.ClearItems(); Rafraichir();})});

        tab.Controls.AddRange(new Control[]{tSmurfs,tBugs,tItems});
        Controls.Add(tab);

        Button B(string t, int x, EventHandler h)
        { var b=new Button{Text=t,Location=new Point(x,378),Size=new Size(140,30),UseVisualStyleBackColor=true}; b.Click+=h; return b; }

        Controls.AddRange(new Control[]{
            B("Rafraichir",280,   (_, _)=>Rafraichir()),
            B("Reset complet BD",435,(_, _)=>{if(Confirm(true)){GameManagercs.ResetGame();Rafraichir();}}),
            B("Fermer",        660, (_, _)=>Close())
        });
    }

    private static void SetupDGV(DataGridView dgv, (string name,int fw)[] cols)
    {
        dgv.ReadOnly=true; dgv.AllowUserToAddRows=false;
        dgv.SelectionMode=DataGridViewSelectionMode.FullRowSelect; dgv.MultiSelect=false;
        dgv.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        foreach (var (n,fw) in cols)
            dgv.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=n,FillWeight=fw,ReadOnly=true});
    }

    private void Rafraichir()
    {
        // Smurfs
        dgvSmurfs.Rows.Clear();
        var smurfs = GameManagercs.GetAllSmurfs();
        foreach (var s in smurfs)
            dgvSmurfs.Rows.Add(s.Id,s.Nom,s.PointsDeVie,$"({s.PositionX},{s.PositionY})",s.CouleurBonnet,s.EstGrandSchtroumpf?"Oui":"Non",s.Items?.Count??0);
        lblSmurfs.Text = $"Smurfs : {smurfs.Count}";

        // Bugs
        dgvBugs.Rows.Clear();
        var bugs = GameManagercs.GetAllBugs();
        foreach (var b in bugs)
        {
            string type  = b is Spider?"Spider":b is BzzFly?"BzzFly":"Bug";
            string extra = b is Spider sp?$"Web:{(sp.PossedeSiteWebActif?"Oui":"Non")}":
                           b is BzzFly f?$"Vol:{(f.PeutVoler?"Oui":"Non")} Bruit:{f.Bruit}":"";
            dgvBugs.Rows.Add(b.Id,type,b.Nom,b.PointsDeVie,$"({b.PositionX},{b.PositionY})",b.NiveauDanger,b.EstVenimeux?"Oui":"Non",extra);
        }
        lblBugs.Text = $"Bugs : {bugs.Count}";

        // Items
        dgvItems.Rows.Clear();
        var items = GameManagercs.GetAllItems();
        foreach (var i in items)
        {
            string type  = i is Berry?"Berry":i is RedPotion?"RedPotion":"BluePotion";
            int    val   = i is Berry be?be.PointsDeSoin:i is RedPotion rp?rp.PointsDeSoin:((BluePotion)i).PointsDeSoinGlobal;
            string owner = i.Smurf!=null?i.Smurf.Nom:"Libre";
            dgvItems.Rows.Add(i.Id,type,$"({i.PositionX},{i.PositionY})",val,owner);
        }
        lblItems.Text = $"Items : {items.Count}";
    }

    private static bool Confirm(bool reset=false)
        => MessageBox.Show(reset?"Reinitialiser TOUTE la BD ?":"Supprimer toutes les entites de ce type ?",
               "Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes;
}
