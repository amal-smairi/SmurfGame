using System.Windows.Forms;
using System.Drawing;

namespace SmurfControlLibrary
{
    partial class SmurfUc
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pBBas    = new PictureBox();
            pBDroite = new PictureBox();
            pBGauche = new PictureBox();
            pBHaut   = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pBBas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pBDroite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pBGauche).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pBHaut).BeginInit();
            SuspendLayout();

            foreach (var pb in new[]{pBBas, pBDroite, pBGauche, pBHaut})
            {
                pb.Location = new Point(0, 0);
                pb.Size     = new Size(52, 52);
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.TabStop  = false;
                pb.BackColor = Color.Transparent;
            }
            pBBas.Name = "pBBas"; pBDroite.Name = "pBDroite";
            pBGauche.Name = "pBGauche"; pBHaut.Name = "pBHaut";

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(pBHaut); Controls.Add(pBGauche);
            Controls.Add(pBDroite); Controls.Add(pBBas);
            Name = "SmurfUc";
            Size = new Size(52, 52);

            ((System.ComponentModel.ISupportInitialize)pBBas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pBDroite).EndInit();
            ((System.ComponentModel.ISupportInitialize)pBGauche).EndInit();
            ((System.ComponentModel.ISupportInitialize)pBHaut).EndInit();
            ResumeLayout(false);
        }

        private PictureBox pBBas, pBDroite, pBGauche, pBHaut;
    }
}
