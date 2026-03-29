using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace SmurfControlLibrary
{
    public partial class SmurfUc : UserControl
    {
        private int vitesseDeplacement = 10;
        private Direction directionActuelle = Direction.Bas;

        public enum Direction { Haut, Bas, Gauche, Droite }

        public SmurfUc()
        {
            InitializeComponent();
            ChargerImages();
            SetDirection(Direction.Bas);
        }

        private void ChargerImages()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            pBBas.Image    = ChargerImage(asm, "SmurfControlLibrary.images.smurf_bas.png");
            pBDroite.Image = ChargerImage(asm, "SmurfControlLibrary.images.smurf_droite.png");
            pBGauche.Image = ChargerImage(asm, "SmurfControlLibrary.images.smurf_gauche.png");
            pBHaut.Image   = ChargerImage(asm, "SmurfControlLibrary.images.smurf_haut.png");
            if (pBBas.Image == null) CreerFallback();
        }

        private void CreerFallback()
        {
            var colors = new[] { Color.Blue, Color.Blue, Color.Blue, Color.Blue };
            var boxes  = new[] { pBHaut, pBBas, pBGauche, pBDroite };
            var arrows = new[] { "↑", "↓", "←", "→" };
            for (int i = 0; i < 4; i++)
            {
                Bitmap bmp = new Bitmap(52, 52);
                using var g = Graphics.FromImage(bmp);
                g.Clear(Color.Transparent);
                using var pen = new Pen(Color.FromArgb(0, 100, 200), 2);
                g.DrawEllipse(pen, 2, 2, 48, 48);
                using var body = new SolidBrush(Color.FromArgb(30, 144, 255));
                g.FillEllipse(body, 16, 20, 20, 26);
                using var head = new SolidBrush(Color.FromArgb(30, 144, 255));
                g.FillEllipse(head, 14, 8, 24, 22);
                using var hat = new SolidBrush(Color.White);
                g.FillPolygon(hat, new[] { new PointF(18, 14), new PointF(26, 2), new PointF(34, 14) });
                using var font = new Font("Segoe UI", 9, FontStyle.Bold);
                using var brush = new SolidBrush(Color.White);
                var sz = g.MeasureString(arrows[i], font);
                g.DrawString(arrows[i], font, brush, (52 - sz.Width) / 2, (52 - sz.Height) / 2);
                boxes[i].Image = bmp;
            }
        }

        private static Image? ChargerImage(Assembly asm, string nom)
        {
            using Stream? stream = asm.GetManifestResourceStream(nom);
            if (stream == null) return null;
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return Image.FromStream(new MemoryStream(ms.ToArray()));
        }

        private void CacherToutesLesPictureBox()
        {
            pBHaut.Visible = pBBas.Visible = pBDroite.Visible = pBGauche.Visible = false;
        }

        public void SetDirection(Direction direction)
        {
            CacherToutesLesPictureBox();
            switch (direction)
            {
                case Direction.Haut:   pBHaut.Visible   = true; break;
                case Direction.Bas:    pBBas.Visible    = true; break;
                case Direction.Gauche: pBGauche.Visible = true; break;
                case Direction.Droite: pBDroite.Visible = true; break;
            }
            directionActuelle = direction;
        }

        private void SynchroniserPositions()
        {
            var z = new Point(0, 0);
            pBHaut.Location = pBBas.Location = pBDroite.Location = pBGauche.Location = z;
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            SynchroniserPositions();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Up:    DeplacerHaut();   return true;
                case Keys.Down:  DeplacerBas();    return true;
                case Keys.Left:  DeplacerGauche(); return true;
                case Keys.Right: DeplacerDroite(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void DeplacerHaut()
        {
            CacherToutesLesPictureBox();
            pBHaut.Visible = true; this.Top -= vitesseDeplacement;
            SynchroniserSur(new Point(0, 0)); directionActuelle = Direction.Haut;
        }
        public void DeplacerBas()
        {
            CacherToutesLesPictureBox();
            pBBas.Visible = true; this.Top += vitesseDeplacement;
            SynchroniserSur(new Point(0, 0)); directionActuelle = Direction.Bas;
        }
        public void DeplacerGauche()
        {
            CacherToutesLesPictureBox();
            pBGauche.Visible = true; this.Left -= vitesseDeplacement;
            SynchroniserSur(new Point(0, 0)); directionActuelle = Direction.Gauche;
        }
        public void DeplacerDroite()
        {
            CacherToutesLesPictureBox();
            pBDroite.Visible = true; this.Left += vitesseDeplacement;
            SynchroniserSur(new Point(0, 0)); directionActuelle = Direction.Droite;
        }

        private void SynchroniserSur(Point p)
        {
            pBHaut.Location = pBBas.Location = pBDroite.Location = pBGauche.Location = p;
        }

        public int VitesseDeplacement
        {
            get => vitesseDeplacement;
            set => vitesseDeplacement = Math.Max(1, value);
        }
        public Direction DirectionActuelle => directionActuelle;
    }
}
