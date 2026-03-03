using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmurfGameBD.Model;
using SmurfGameBD.Services;

namespace TesterSmurfGame
{
    /// <summary>
    /// Form1 – Dashboard principal : Ajouter des entités (Smurf, Spider, BzzFly, Items)
    /// Organisé en onglets clairs pour tester la base de données Entity Framework.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurerForm();
        }

        // ═══════════════════════════════════════════════════════════════
        //  INITIALISATION
        // ═══════════════════════════════════════════════════════════════

        private void ConfigurerForm()
        {
            this.Text = "🌲 SmurfGame – Gestionnaire de la Forêt Magique";
            this.MinimumSize = new Size(600, 700);

            // Remplir le combo du propriétaire d'item
            ChargerSmurfsDansCombo();

            // Onglet Smurf actif par défaut
            tabControl.SelectedIndex = 0;
        }

        private void ChargerSmurfsDansCombo()
        {
            cmbSmurfProprietaire.Items.Clear();
            cmbSmurfProprietaire.Items.Add("-- Aucun (item libre) --");

            List<Smurf> smurfs = GameManagercs.GetAllSmurfs();
            foreach (Smurf s in smurfs)
                cmbSmurfProprietaire.Items.Add(s);

            cmbSmurfProprietaire.SelectedIndex = 0;
        }

        // ═══════════════════════════════════════════════════════════════
        //  ONGLET 1 : SMURF
        // ═══════════════════════════════════════════════════════════════

        private void btnAjouterSmurf_Click(object sender, EventArgs e)
        {
            // --- Validation ---
            if (string.IsNullOrWhiteSpace(txtSmurfNom.Text))
            {
                AfficherErreur("Le nom du Smurf est obligatoire.", "Smurf invalide");
                txtSmurfNom.Focus();
                return;
            }

            // --- Création ---
            Smurf smurf = new Smurf
            {
                Nom = txtSmurfNom.Text.Trim(),
                PointsDeVie = (int)numSmurfPV.Value,
                PositionX = (int)numSmurfX.Value,
                PositionY = (int)numSmurfY.Value,
                CouleurBonnet = string.IsNullOrWhiteSpace(txtCouleurBonnet.Text) ? "Blanc" : txtCouleurBonnet.Text.Trim(),
                EstGrandSchtroumpf = chkGrandSchtroumpf.Checked,
                Items = new List<Item?>()
            };

            GameManagercs.AddSmurf(smurf);

            AfficherSucces($"✅ Smurf \"{smurf.Nom}\" ajouté (PV:{smurf.PointsDeVie}, Pos:({smurf.PositionX},{smurf.PositionY})).");
            ViderChampsSmurfs();
            ChargerSmurfsDansCombo();   // MAJ combo Items
        }

        private void btnViderSmurf_Click(object sender, EventArgs e) => ViderChampsSmurfs();

        private void ViderChampsSmurfs()
        {
            txtSmurfNom.Clear();
            numSmurfPV.Value = 100;
            numSmurfX.Value = 0;
            numSmurfY.Value = 0;
            txtCouleurBonnet.Text = "Blanc";
            chkGrandSchtroumpf.Checked = false;
        }

        // ═══════════════════════════════════════════════════════════════
        //  ONGLET 2 : SPIDER
        // ═══════════════════════════════════════════════════════════════

        private void btnAjouterSpider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSpiderNom.Text))
            {
                AfficherErreur("Le nom de l'araignée est obligatoire.", "Spider invalide");
                txtSpiderNom.Focus();
                return;
            }

            Spider spider = new Spider
            {
                Nom = txtSpiderNom.Text.Trim(),
                PointsDeVie = (int)numSpiderPV.Value,
                PositionX = (int)numSpiderX.Value,
                PositionY = (int)numSpiderY.Value,
                NiveauDanger = (int)numSpiderDanger.Value,
                EstVenimeux = chkSpiderVenimeux.Checked,
                Vitesse = (int)numSpiderVitesse.Value,
                PossedeSiteWebActif = chkWebActif.Checked
            };

            GameManagercs.AddSpider(spider);

            AfficherSucces($"🕷️ Spider \"{spider.Nom}\" ajouté (Danger:{spider.NiveauDanger}, Venimeux:{spider.EstVenimeux}).");
            ViderChampsSpider();
        }

        private void btnViderSpider_Click(object sender, EventArgs e) => ViderChampsSpider();

        private void ViderChampsSpider()
        {
            txtSpiderNom.Clear();
            numSpiderPV.Value = 100;
            numSpiderX.Value = 0;
            numSpiderY.Value = 0;
            numSpiderDanger.Value = 1;
            numSpiderVitesse.Value = 1;
            chkSpiderVenimeux.Checked = false;
            chkWebActif.Checked = false;
        }

        // ═══════════════════════════════════════════════════════════════
        //  ONGLET 3 : BZZFLY
        // ═══════════════════════════════════════════════════════════════

        private void btnAjouterBzzFly_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBzzFlyNom.Text))
            {
                AfficherErreur("Le nom du BzzFly est obligatoire.", "BzzFly invalide");
                txtBzzFlyNom.Focus();
                return;
            }

            BzzFly bzzFly = new BzzFly
            {
                Nom = txtBzzFlyNom.Text.Trim(),
                PointsDeVie = (int)numBzzFlyPV.Value,
                PositionX = (int)numBzzFlyX.Value,
                PositionY = (int)numBzzFlyY.Value,
                NiveauDanger = (int)numBzzFlyDanger.Value,
                EstVenimeux = chkBzzFlyVenimeux.Checked,
                Vitesse = (int)numBzzFlyVitesse.Value,
                VitesseVol = (int)numBzzFlyVitesseVol.Value,
                PeutVoler = chkPeutVoler.Checked,
                Bruit = string.IsNullOrWhiteSpace(txtBruit.Text) ? "Bzzzz" : txtBruit.Text.Trim()
            };

            GameManagercs.AddBzzFly(bzzFly);

            AfficherSucces($"🦟 BzzFly \"{bzzFly.Nom}\" ajouté (Vol:{bzzFly.PeutVoler}, Bruit:{bzzFly.Bruit}).");
            ViderChampsBzzFly();
        }

        private void btnViderBzzFly_Click(object sender, EventArgs e) => ViderChampsBzzFly();

        private void ViderChampsBzzFly()
        {
            txtBzzFlyNom.Clear();
            numBzzFlyPV.Value = 100;
            numBzzFlyX.Value = 0;
            numBzzFlyY.Value = 0;
            numBzzFlyDanger.Value = 1;
            numBzzFlyVitesse.Value = 1;
            numBzzFlyVitesseVol.Value = 1;
            chkBzzFlyVenimeux.Checked = false;
            chkPeutVoler.Checked = false;
            txtBruit.Text = "Bzzzz";
        }

        // ═══════════════════════════════════════════════════════════════
        //  ONGLET 4 : ITEMS
        // ═══════════════════════════════════════════════════════════════

        private void cmbTypeItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Adapter le libellé selon le type d'item
            switch (cmbTypeItem.SelectedIndex)
            {
                case 0: // Berry
                    lblItemValeurInfo.Text = "Points de soin (1–10) :";
                    numItemValeur.Minimum = 1;
                    numItemValeur.Maximum = 10;
                    numItemValeur.Value = 5;
                    lblTypeDescription.Text = "🫐 Berry – Soigne la créature qui marche dessus.";
                    break;
                case 1: // RedPotion
                    lblItemValeurInfo.Text = "Points de soin (10–50) :";
                    numItemValeur.Minimum = 10;
                    numItemValeur.Maximum = 50;
                    numItemValeur.Value = 20;
                    lblTypeDescription.Text = "🔴 Red Potion – Soigne tous les Smurfs (effet x2, Smurfs uniquement).";
                    break;
                case 2: // BluePotion
                    lblItemValeurInfo.Text = "Points de soin global (1–20) :";
                    numItemValeur.Minimum = 1;
                    numItemValeur.Maximum = 20;
                    numItemValeur.Value = 5;
                    lblTypeDescription.Text = "🔵 Blue Potion – Soigne TOUTES les créatures de la forêt.";
                    break;
            }

            // La RedPotion ne peut avoir de propriétaire Smurf (elle est du Grand Schtroumpf)
            bool peutAvoirProprietaire = cmbTypeItem.SelectedIndex != 1;
            cmbSmurfProprietaire.Enabled = peutAvoirProprietaire;
            if (!peutAvoirProprietaire) cmbSmurfProprietaire.SelectedIndex = 0;
        }

        private void btnAjouterItem_Click(object sender, EventArgs e)
        {
            // Smurf propriétaire (optionnel)
            Smurf? owner = cmbSmurfProprietaire.SelectedItem as Smurf;

            Item item;
            switch (cmbTypeItem.SelectedIndex)
            {
                case 0: // Berry
                    item = new Berry
                    {
                        PositionX = (int)numItemX.Value,
                        PositionY = (int)numItemY.Value,
                        PointsDeSoin = (int)numItemValeur.Value,
                        SmurfId = owner?.Id
                    };
                    break;
                case 1: // RedPotion
                    item = new RedPotion
                    {
                        PositionX = (int)numItemX.Value,
                        PositionY = (int)numItemY.Value,
                        PointsDeSoin = (int)numItemValeur.Value
                    };
                    break;
                default: // BluePotion
                    item = new BluePotion
                    {
                        PositionX = (int)numItemX.Value,
                        PositionY = (int)numItemY.Value,
                        PointsDeSoinGlobal = (int)numItemValeur.Value,
                        SmurfId = owner?.Id
                    };
                    break;
            }

            GameManagercs.AddItem(item);

            string ownerInfo = owner != null ? $", Propriétaire: {owner.Nom}" : ", Libre sur la grille";
            AfficherSucces($"✅ {cmbTypeItem.Text} ajouté en ({numItemX.Value},{numItemY.Value}){ownerInfo}.");
        }

        // ═══════════════════════════════════════════════════════════════
        //  ONGLET 5 : INITIALISATION RAPIDE
        // ═══════════════════════════════════════════════════════════════

        private void btnInitPartie_Click(object sender, EventArgs e)
        {
            string nom = txtInitNom.Text.Trim();
            if (string.IsNullOrWhiteSpace(nom)) nom = "Schtroumpf";

            Smurf hero = new Smurf
            {
                Nom = nom,
                PointsDeVie = 100,
                CouleurBonnet = "Blanc",
                Items = new List<Item?>()
            };

            GameManagercs.InitializeGame(hero);
            ChargerSmurfsDansCombo();

            AfficherSucces($"🎮 Partie initialisée !\nSmurf \"{nom}\" + 1 Spider + 1 BzzFly + 3 Items placés aléatoirement.");
        }

        private void btnResetPartie_Click(object sender, EventArgs e)
        {
            var rep = MessageBox.Show(
                "⚠️ Réinitialiser TOUTE la base de données ?\n\nTous les Smurfs, Bugs et Items seront supprimés.",
                "Confirmation Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (rep == DialogResult.Yes)
            {
                GameManagercs.ResetGame();
                ChargerSmurfsDansCombo();
                AfficherSucces("🗑️ Base de données réinitialisée complètement.");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  NAVIGATION
        // ═══════════════════════════════════════════════════════════════

        private void btnOuvrirDashboard_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
            // Après fermeture de Form2, on rafraîchit le combo des Smurfs
            ChargerSmurfsDansCombo();
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS UI
        // ═══════════════════════════════════════════════════════════════

        private void AfficherSucces(string message)
        {
            lblStatut.ForeColor = Color.DarkGreen;
            lblStatut.Text = message;
        }

        private void AfficherErreur(string message, string titre = "Erreur")
        {
            lblStatut.ForeColor = Color.DarkRed;
            lblStatut.Text = $"❌ {message}";
            MessageBox.Show(message, titre, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}