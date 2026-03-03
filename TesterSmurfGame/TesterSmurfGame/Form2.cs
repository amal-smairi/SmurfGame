using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadSmurfs();
        }

        // ── Charger les Smurfs ────────────────────────────────────────────
        private void LoadSmurfs()
        {
            dgvSmurfs.Rows.Clear();
            List<Smurf> smurfs = GameManagercs.GetAllSmurfs();

            foreach (Smurf s in smurfs)
            {
                string grandSchtroumpf = s.EstGrandSchtroumpf ? "Oui" : "Non";
                string nbItems = s.Items != null ? s.Items.Count.ToString() : "0";

                dgvSmurfs.Rows.Add(
                    s.Id,
                    s.Nom,
                    s.PointsDeVie,
                    $"({s.PositionX}, {s.PositionY})",
                    s.CouleurBonnet,
                    grandSchtroumpf,
                    nbItems
                );
            }
            lblSmurfCount.Text = $"Smurfs : {smurfs.Count}";
        }

        // ── Charger les Bugs ──────────────────────────────────────────────
        private void LoadBugs()
        {
            dgvBugs.Rows.Clear();
            List<Bug> bugs = GameManagercs.GetAllBugs();

            foreach (Bug b in bugs)
            {
                string type = b is Spider ? "Spider" : b is BzzFly ? "BzzFly" : "Bug";
                string extra = "";
                if (b is Spider sp)
                    extra = $"Web:{(sp.PossedeSiteWebActif ? "Oui" : "Non")}";
                else if (b is BzzFly fly)
                    extra = $"Vol:{(fly.PeutVoler ? "Oui" : "Non")} Bruit:{fly.Bruit}";

                dgvBugs.Rows.Add(
                    b.Id,
                    type,
                    b.Nom,
                    b.PointsDeVie,
                    $"({b.PositionX}, {b.PositionY})",
                    b.NiveauDanger,
                    b.EstVenimeux ? "Oui" : "Non",
                    extra
                );
            }
            lblBugCount.Text = $"Bugs : {bugs.Count}";
        }

        // ── Charger les Items ─────────────────────────────────────────────
        private void LoadItems()
        {
            dgvItems.Rows.Clear();
            List<Item> items = GameManagercs.GetAllItems();

            foreach (Item i in items)
            {
                string type = i is Berry ? "Berry" : i is RedPotion ? "RedPotion" : "BluePotion";
                int valeur = 0;
                if (i is Berry be) valeur = be.PointsDeSoin;
                else if (i is RedPotion rp) valeur = rp.PointsDeSoin;
                else if (i is BluePotion bp) valeur = bp.PointsDeSoinGlobal;

                string owner = i.Smurf != null ? i.Smurf.Nom : "Libre";

                dgvItems.Rows.Add(
                    i.Id,
                    type,
                    $"({i.PositionX}, {i.PositionY})",
                    valeur,
                    owner
                );
            }
            lblItemCount.Text = $"Items : {items.Count}";
        }

        // ── Bouton Rafraîchir ─────────────────────────────────────────────
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSmurfs();
            LoadBugs();
            LoadItems();
        }

        // ── Bouton Vider Smurfs ───────────────────────────────────────────
        private void btnDeleteSmurfs_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Vider tous les Smurfs ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                GameManagercs.ClearSmurfs();
                LoadSmurfs();
            }
        }

        // ── Bouton Vider Bugs ─────────────────────────────────────────────
        private void btnDeleteBugs_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Vider tous les Bugs ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                GameManagercs.ClearBugs();
                LoadBugs();
            }
        }

        // ── Bouton Vider Items ────────────────────────────────────────────
        private void btnDeleteItems_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Vider tous les Items ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                GameManagercs.ClearItems();
                LoadItems();
            }
        }

        // ── Bouton Reset complet ──────────────────────────────────────────
        private void btnReset_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Réinitialiser TOUTE la base de données (Items + Bugs + Smurfs) ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                GameManagercs.ResetGame();
                LoadSmurfs();
                LoadBugs();
                LoadItems();
                MessageBox.Show("Base de données réinitialisée !", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}