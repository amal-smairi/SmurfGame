using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    /// <summary>
    /// Dashboard Admin — onglets DataGridView pour Smurfs, Bugs, Items, Scores.
    /// Accessible depuis le menu principal via bouton "Admin".
    /// </summary>
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadAll();
        }

        private void LoadAll()
        {
            LoadSmurfs();
            LoadBugs();
            LoadItems();
        }

        private void LoadSmurfs()
        {
            dgvSmurfs.Rows.Clear();
            foreach (var s in GameManager.GetAllSmurfs())
            {
                string type = s.TypeSmurf switch
                {
                    SmurfType.Hefty     => "💪 Costaud",
                    SmurfType.Brainy    => "🤓 À Lunettes",
                    SmurfType.Smurfette => "🌸 Schtroumpfette",
                    SmurfType.Papa      => "🔮 Grand Schtroumpf",
                    _                   => "💙 Normal"
                };
                dgvSmurfs.Rows.Add(
                    s.Id, s.Nom, type, s.PointsDeVie,
                    $"({s.PositionX}, {s.PositionY})",
                    s.CouleurBonnet,
                    s.EstGrandSchtroumpf ? "Oui" : "Non",
                    s.SalsepareilleCollected,
                    s.Items?.Count.ToString() ?? "0"
                );
            }
            lblSmurfCount.Text = $"Smurfs en base : {GameManager.GetSmurfsCount()}";
        }

        private void LoadBugs()
        {
            dgvBugs.Rows.Clear();
            foreach (var b in GameManager.GetAllBugs())
            {
                string type  = b is Spider ? "🕷 Spider" : b is BzzFly ? "🦟 BzzFly" : "Bug";
                string extra = b is Spider sp
                    ? $"Web:{(sp.PossedeSiteWebActif?"Oui":"Non")} Vitesse:{sp.Vitesse}"
                    : b is BzzFly fly
                    ? $"Vol:{(fly.PeutVoler?"Oui":"Non")} VitVol:{fly.VitesseVol}"
                    : "";
                dgvBugs.Rows.Add(
                    b.Id, type, b.Nom, b.PointsDeVie,
                    $"({b.PositionX}, {b.PositionY})",
                    b.NiveauDanger, b.EstVenimeux ? "Oui" : "Non", extra
                );
            }
            lblBugCount.Text = $"Bugs en base : {GameManager.GetAllBugs().Count}";
        }

        private void LoadItems()
        {
            dgvItems.Rows.Clear();
            foreach (var i in GameManager.GetAllItems())
            {
                string type  = i is Berry ? "🫐 Berry" : i is RedPotion ? "🔴 RedPotion" : "🔵 BluePotion";
                int    val   = i is Berry be ? be.PointsDeSoin : i is RedPotion rp ? rp.PointsDeSoin : (i is BluePotion bp ? bp.PointsDeSoinGlobal : 0);
                string owner = i.Smurf?.Nom ?? "Libre";
                dgvItems.Rows.Add(i.Id, type, $"({i.PositionX}, {i.PositionY})", val, owner);
            }
            lblItemCount.Text = $"Items en base : {GameManager.GetAllItems().Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadAll();

        private void btnDeleteSmurfs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Vider tous les Smurfs ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { GameManager.ClearSmurfs(); LoadSmurfs(); }
        }

        private void btnDeleteBugs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Vider tous les Bugs ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { GameManager.ClearBugs(); LoadBugs(); }
        }

        private void btnDeleteItems_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Vider tous les Items ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { GameManager.ClearItems(); LoadItems(); }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Réinitialiser TOUTE la base (Smurfs + Bugs + Items) ?",
                "Confirmation Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                GameManager.ResetGame();
                LoadAll();
                MessageBox.Show("Base réinitialisée !", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
