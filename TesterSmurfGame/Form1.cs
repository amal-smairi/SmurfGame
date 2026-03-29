using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    /// <summary>
    /// Form1 – Dashboard principal : Ajouter des entités (Smurf, Spider, BzzFly, Items)
    /// + bouton "Jouer" pour ouvrir le jeu de la grille.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurerForm();
        }

        private void ConfigurerForm()
        {
            this.Text = "🌲 SmurfGame – Gestionnaire de la Forêt Magique";
            this.MinimumSize = new Size(680, 700);
            ChargerSmurfsDansCombo();
            tabControl.SelectedIndex = 0;
        }

        private void ChargerSmurfsDansCombo()
        {
            cmbSmurfProprietaire.Items.Clear();
            cmbSmurfProprietaire.Items.Add("-- Aucun (item libre) --");
            foreach (Smurf s in GameManager.GetAllSmurfs())
                cmbSmurfProprietaire.Items.Add(s);
            cmbSmurfProprietaire.SelectedIndex = 0;
        }

        // ── Onglet Smurf ──────────────────────────────────────────────────
        private void btnAjouterSmurf_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSmurfNom.Text))
            { AfficherErreur("Le nom du Smurf est obligatoire.", "Smurf invalide"); return; }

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
            GameManager.AddSmurf(smurf);
            AfficherSucces($"✅ Smurf \"{smurf.Nom}\" ajouté (PV:{smurf.PointsDeVie}).");
            ViderChampsSmurfs();
            ChargerSmurfsDansCombo();
        }

        private void btnViderSmurf_Click(object sender, EventArgs e) => ViderChampsSmurfs();

        private void ViderChampsSmurfs()
        {
            txtSmurfNom.Clear(); numSmurfPV.Value=100;
            numSmurfX.Value=0; numSmurfY.Value=0;
            txtCouleurBonnet.Text="Blanc"; chkGrandSchtroumpf.Checked=false;
        }

        // ── Onglet Spider ─────────────────────────────────────────────────
        private void btnAjouterSpider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSpiderNom.Text))
            { AfficherErreur("Le nom de l'araignée est obligatoire.", "Spider invalide"); return; }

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
            GameManager.AddSpider(spider);
            AfficherSucces($"🕷️ Spider \"{spider.Nom}\" ajouté.");
            ViderChampsSpider();
        }

        private void btnViderSpider_Click(object sender, EventArgs e) => ViderChampsSpider();

        private void ViderChampsSpider()
        {
            txtSpiderNom.Clear(); numSpiderPV.Value=100;
            numSpiderX.Value=0; numSpiderY.Value=0;
            numSpiderDanger.Value=1; numSpiderVitesse.Value=1;
            chkSpiderVenimeux.Checked=false; chkWebActif.Checked=false;
        }

        // ── Onglet BzzFly ─────────────────────────────────────────────────
        private void btnAjouterBzzFly_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBzzFlyNom.Text))
            { AfficherErreur("Le nom du BzzFly est obligatoire.", "BzzFly invalide"); return; }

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
            GameManager.AddBzzFly(bzzFly);
            AfficherSucces($"🦟 BzzFly \"{bzzFly.Nom}\" ajouté.");
            ViderChampsBzzFly();
        }

        private void btnViderBzzFly_Click(object sender, EventArgs e) => ViderChampsBzzFly();

        private void ViderChampsBzzFly()
        {
            txtBzzFlyNom.Clear(); numBzzFlyPV.Value=100;
            numBzzFlyX.Value=0; numBzzFlyY.Value=0;
            numBzzFlyDanger.Value=1; numBzzFlyVitesse.Value=1;
            numBzzFlyVitesseVol.Value=1;
            chkBzzFlyVenimeux.Checked=false; chkPeutVoler.Checked=false;
            txtBruit.Text="Bzzzz";
        }

        // ── Onglet Items ──────────────────────────────────────────────────
        private void cmbTypeItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbTypeItem.SelectedIndex)
            {
                case 0:
                    lblItemValeurInfo.Text="Points de soin (1–10) :";
                    numItemValeur.Minimum=1; numItemValeur.Maximum=10; numItemValeur.Value=5;
                    lblTypeDescription.Text="🫐 Berry – Soigne la créature qui marche dessus."; break;
                case 1:
                    lblItemValeurInfo.Text="Points de soin (10–50) :";
                    numItemValeur.Minimum=10; numItemValeur.Maximum=50; numItemValeur.Value=20;
                    lblTypeDescription.Text="🔴 Red Potion – Soigne tous les Smurfs (×2)."; break;
                case 2:
                    lblItemValeurInfo.Text="Points de soin global (1–20) :";
                    numItemValeur.Minimum=1; numItemValeur.Maximum=20; numItemValeur.Value=5;
                    lblTypeDescription.Text="🔵 Blue Potion – Soigne TOUTES les créatures."; break;
            }
            bool peutProp = cmbTypeItem.SelectedIndex != 1;
            cmbSmurfProprietaire.Enabled = peutProp;
            if (!peutProp) cmbSmurfProprietaire.SelectedIndex = 0;
        }

        private void btnAjouterItem_Click(object sender, EventArgs e)
        {
            Smurf? owner = cmbSmurfProprietaire.SelectedItem as Smurf;
            Item item;
            switch (cmbTypeItem.SelectedIndex)
            {
                case 0: item = new Berry { PositionX=(int)numItemX.Value, PositionY=(int)numItemY.Value,
                    PointsDeSoin=(int)numItemValeur.Value, SmurfId=owner?.Id }; break;
                case 1: item = new RedPotion { PositionX=(int)numItemX.Value, PositionY=(int)numItemY.Value,
                    PointsDeSoin=(int)numItemValeur.Value }; break;
                default: item = new BluePotion { PositionX=(int)numItemX.Value, PositionY=(int)numItemY.Value,
                    PointsDeSoinGlobal=(int)numItemValeur.Value, SmurfId=owner?.Id }; break;
            }
            GameManager.AddItem(item);
            AfficherSucces($"✅ {cmbTypeItem.Text} ajouté en ({numItemX.Value},{numItemY.Value}).");
        }

        // ── Onglet Jeu ────────────────────────────────────────────────────
        private void btnInitPartie_Click(object sender, EventArgs e)
        {
            string nom = string.IsNullOrWhiteSpace(txtInitNom.Text) ? "Schtroumpf" : txtInitNom.Text.Trim();
            Smurf hero = new Smurf { Nom=nom, PointsDeVie=100, CouleurBonnet="Blanc", Items=new List<Item?>() };
            GameManager.InitializeGame(hero);
            ChargerSmurfsDansCombo();
            AfficherSucces($"🎮 Partie initialisée ! Smurf \"{nom}\" + ennemis + items placés.");
        }

        private void btnResetPartie_Click(object sender, EventArgs e)
        {
            var rep = MessageBox.Show("⚠️ Réinitialiser TOUTE la base de données ?",
                "Confirmation Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rep == DialogResult.Yes)
            { GameManager.ResetGame(); ChargerSmurfsDansCombo(); AfficherSucces("🗑️ Base réinitialisée."); }
        }

        // ── Navigation ────────────────────────────────────────────────────
        private void btnOuvrirDashboard_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
            ChargerSmurfsDansCombo();
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            new LeaderboardForm().ShowDialog();
        }

        private void btnJouer_Click(object sender, EventArgs e)
        {
            if (GameManager.GetSmurfsCount() == 0)
            {
                AfficherErreur("Aucun Smurf en base !\nInitialisez d'abord une partie (onglet Jeu).", "Pas de Smurf");
                return;
            }
            try
            {
                new GameGridForm().ShowDialog();
                ChargerSmurfsDansCombo();
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors du lancement du jeu:\n{ex.Message}\n\n{ex.StackTrace}", "Erreur Jeu");
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private void AfficherSucces(string message)
        { lblStatut.ForeColor=Color.DarkGreen; lblStatut.Text=message; }

        private void AfficherErreur(string message, string titre="Erreur")
        {
            lblStatut.ForeColor=Color.DarkRed; lblStatut.Text=$"❌ {message}";
            MessageBox.Show(message, titre, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
