using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using SmurfGameBD.Model;

namespace SmurfControlLibrary
{
    public partial class SmurfUc : UserControl
    {
        private int vitesseDeplacement = 10;
        private Direction directionActuelle = Direction.Bas;
        private SmurfType _smurfType = SmurfType.Normal;

        public enum Direction { Haut, Bas, Gauche, Droite }

        public SmurfUc()
        {
            InitializeComponent();
            ChargerImages();
            SetDirection(Direction.Bas);
        }

        public SmurfType SmurfType
        {
            get => _smurfType;
            set { _smurfType = value; ChargerImages(); SetDirection(directionActuelle); }
        }

        private void ChargerImages()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            string prefix = _smurfType switch
            {
                SmurfGameBD.Model.SmurfType.Hefty     => "hefty",
                SmurfGameBD.Model.SmurfType.Brainy    => "brainy",
                SmurfGameBD.Model.SmurfType.Smurfette => "smurfette",
                SmurfGameBD.Model.SmurfType.Papa      => "grandpa",
                _                                      => "smurf"
            };
            pBBas.Image    = LoadFile(dir, $"{prefix}_bas.png")    ?? LoadFile(dir, "smurf_bas.png")    ?? LoadRes("SmurfControlLibrary.images.smurf_bas.png");
            pBDroite.Image = LoadFile(dir, $"{prefix}_droite.png") ?? LoadFile(dir, "smurf_droite.png") ?? LoadRes("SmurfControlLibrary.images.smurf_droite.png");
            pBGauche.Image = LoadFile(dir, $"{prefix}_gauche.png") ?? LoadFile(dir, "smurf_gauche.png") ?? LoadRes("SmurfControlLibrary.images.smurf_gauche.png");
            pBHaut.Image   = LoadFile(dir, $"{prefix}_haut.png")   ?? LoadFile(dir, "smurf_haut.png")   ?? LoadRes("SmurfControlLibrary.images.smurf_haut.png");
            if (pBBas.Image == null) CreerFallback();
        }

        private static Image? LoadFile(string dir, string file)
        {
            string p = Path.Combine(dir, file);
            if (!File.Exists(p)) return null;
            try { return Image.FromStream(new MemoryStream(File.ReadAllBytes(p))); } catch { return null; }
        }

        private static Image? LoadRes(string name)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using Stream? s = asm.GetManifestResourceStream(name);
            if (s == null) return null;
            using var ms = new MemoryStream(); s.CopyTo(ms);
            return Image.FromStream(new MemoryStream(ms.ToArray()));
        }

        private void CreerFallback()
        {
            var boxes  = new[] { pBHaut, pBBas, pBGauche, pBDroite };
            var arrows = new[] { "↑", "↓", "←", "→" };
            for (int i = 0; i < 4; i++)
            {
                Bitmap bmp = new Bitmap(52, 52);
                using var g = Graphics.FromImage(bmp);
                g.Clear(Color.Transparent);
                using var body  = new SolidBrush(Color.FromArgb(30, 144, 255));
                g.FillEllipse(body, 16, 20, 20, 26); g.FillEllipse(body, 14, 8, 24, 22);
                using var hat   = new SolidBrush(Color.White);
                g.FillPolygon(hat, new[] { new PointF(18,14), new PointF(26,2), new PointF(34,14) });
                using var font  = new Font("Segoe UI", 9, FontStyle.Bold);
                using var brush = new SolidBrush(Color.White);
                var sz = g.MeasureString(arrows[i], font);
                g.DrawString(arrows[i], font, brush, (52-sz.Width)/2, (52-sz.Height)/2);
                boxes[i].Image = bmp;
            }
        }

        private void CacherToutesLesPictureBox() { pBHaut.Visible = pBBas.Visible = pBDroite.Visible = pBGauche.Visible = false; }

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

        private void SynchroniserPositions() { var z = new Point(0,0); pBHaut.Location = pBBas.Location = pBDroite.Location = pBGauche.Location = z; }
        protected override void OnLocationChanged(EventArgs e) { base.OnLocationChanged(e); SynchroniserPositions(); }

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

        public void DeplacerHaut()   { CacherToutesLesPictureBox(); pBHaut.Visible   = true; this.Top  -= vitesseDeplacement; SynchroniserPositions(); directionActuelle = Direction.Haut; }
        public void DeplacerBas()    { CacherToutesLesPictureBox(); pBBas.Visible    = true; this.Top  += vitesseDeplacement; SynchroniserPositions(); directionActuelle = Direction.Bas; }
        public void DeplacerGauche() { CacherToutesLesPictureBox(); pBGauche.Visible = true; this.Left -= vitesseDeplacement; SynchroniserPositions(); directionActuelle = Direction.Gauche; }
        public void DeplacerDroite() { CacherToutesLesPictureBox(); pBDroite.Visible = true; this.Left += vitesseDeplacement; SynchroniserPositions(); directionActuelle = Direction.Droite; }

        public int VitesseDeplacement { get => vitesseDeplacement; set => vitesseDeplacement = Math.Max(1, value); }
        public Direction DirectionActuelle => directionActuelle;
    }
}
