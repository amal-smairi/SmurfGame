using SmurfForestGame.Models;
using SmurfForestGame.ViewModels;

namespace SmurfForestGame.Forms;

public class LeaderboardForm : Form
{
    private readonly LeaderboardViewModel _vm = new();
    private static readonly Dictionary<SmurfType,Image?> _cache = new();

    private static Image? GetPortrait(SmurfType t)
    {
        if (_cache.TryGetValue(t, out var c)) return c;
        string prefix = t switch {SmurfType.Hefty=>"hefty",SmurfType.Brainy=>"brainy",
                                  SmurfType.Smurfette=>"smurfette",_=>"grandpa"};
        string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Resources",prefix+"_droite.png");
        Image? img=null; try{if(File.Exists(p))img=Image.FromFile(p);}catch{}
        _cache[t]=img; return img;
    }

    public LeaderboardForm()
    {
        Text="La Foret Magique - Classement"; Size=new Size(1000,680);
        StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(18,18,18);
        FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false; DoubleBuffered=true;
        BuildUI();
    }

    private void BuildUI()
    {
        var hdr = new Panel { Location=new Point(0,0), Size=new Size(1000,52), BackColor=Color.FromArgb(25,25,25) };
        hdr.Controls.Add(new Label { Text="CLASSEMENT GENERAL", Dock=DockStyle.Fill,
            Font=new Font("Segoe UI Black",16,FontStyle.Bold), ForeColor=Color.Gold,
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter });
        var btnClose = new Button { Text="Fermer", Location=new Point(910,10), Size=new Size(80,32),
            FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",9,FontStyle.Bold),
            ForeColor=Color.FromArgb(130,130,125), BackColor=Color.Transparent };
        btnClose.FlatAppearance.BorderSize=0; btnClose.Click+=(_, _)=>Close();
        hdr.Controls.Add(btnClose); Controls.Add(hdr);

        Controls.Add(new Label { Text="Sauvegarde en base de donnees via Entity Framework (SQLite)",
            Location=new Point(16,58), Size=new Size(700,24), Font=new Font("Segoe UI",9.5f),
            ForeColor=Color.FromArgb(140,140,135), BackColor=Color.Transparent });

        var scroll = new Panel { Location=new Point(10,86), Size=new Size(978,508),
            BackColor=Color.Transparent, AutoScroll=true };

        int ry=0;
        if (_vm.Scores.Count==0)
        {
            scroll.Controls.Add(new Label { Text="Aucun score enregistre. Joue une partie !",
                Location=new Point(0,40), Size=new Size(978,60), Font=new Font("Segoe UI",14),
                ForeColor=Color.FromArgb(130,130,125), BackColor=Color.Transparent,
                TextAlign=ContentAlignment.MiddleCenter });
        }
        else
        {
            for (int i=0;i<_vm.Scores.Count;i++)
            { var row=BuildRow(_vm.Scores[i],i+1,scroll.Width-20); row.Location=new Point(0,ry); scroll.Controls.Add(row); ry+=row.Height+8; }
        }
        Controls.Add(scroll);

        var fml = new Panel { Location=new Point(10,604), Size=new Size(978,42), BackColor=Color.FromArgb(30,30,28) };
        fml.Controls.Add(new Label { Text="Score = (Baies x 10) + (RedPotion x 30) + (BluePotion x 20) + (Salsepareille x 500)",
            Dock=DockStyle.Fill, Font=new Font("Segoe UI",10), ForeColor=Color.FromArgb(200,200,195),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(14,0,0,0) });
        Controls.Add(fml);
    }

    private Panel BuildRow(Score score, int rank, int w)
    {
        bool first = rank==1;
        var pnl = new Panel { Size=new Size(w,80),
            BackColor=first?Color.FromArgb(255,245,225):Color.FromArgb(255,255,255) };
        pnl.Paint += (s,e) =>
        {
            Color bc = rank switch{1=>Color.FromArgb(240,180,60),2=>Color.FromArgb(200,200,200),
                                   3=>Color.FromArgb(205,127,50),_=>Color.FromArgb(220,220,215)};
            using var pen = new Pen(bc,1); e.Graphics.DrawRectangle(pen,0,0,pnl.Width-1,pnl.Height-1);
        };

        // Badge
        Color badgeBg = rank switch{1=>Color.FromArgb(210,140,30),2=>Color.FromArgb(140,140,140),3=>Color.FromArgb(180,105,60),_=>Color.FromArgb(80,80,80)};
        var badge = new Panel { Location=new Point(14,24), Size=new Size(34,34), BackColor=Color.Transparent };
        badge.Paint += (s,e) =>
        {
            var g=e.Graphics; g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var b=new SolidBrush(badgeBg); g.FillEllipse(b,0,0,33,33);
            // CORRECTION: Font dans using()
            using var f=new Font("Segoe UI",rank<10?12f:10f,FontStyle.Bold);
            var sz=g.MeasureString(rank.ToString(),f);
            g.DrawString(rank.ToString(),f,Brushes.White,(34-sz.Width)/2f,(34-sz.Height)/2f);
        };
        pnl.Controls.Add(badge);

        // Avatar
        Color avBg = score.SmurfType switch{SmurfType.Hefty=>Color.FromArgb(210,230,250),SmurfType.Brainy=>Color.FromArgb(225,215,255),
            SmurfType.Smurfette=>Color.FromArgb(255,215,225),_=>Color.FromArgb(255,235,200)};
        var avt = new Panel { Location=new Point(56,16), Size=new Size(48,48), BackColor=Color.Transparent };
        var portrait = GetPortrait(score.SmurfType);
        avt.Paint += (s,e) =>
        {
            var g=e.Graphics; g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            using var b=new SolidBrush(avBg); g.FillEllipse(b,0,0,47,47);
            if (portrait!=null) g.DrawImage(portrait,5,5,38,38);
        };
        pnl.Controls.Add(avt);

        pnl.Controls.Add(new Label { Text=score.PlayerName, Location=new Point(114,14), Size=new Size(320,26),
            Font=new Font("Segoe UI",14,FontStyle.Bold),
            ForeColor=first?Color.FromArgb(160,90,10):Color.FromArgb(30,30,30), BackColor=Color.Transparent });
        pnl.Controls.Add(new Label { Text=score.SmurfDisplay, Location=new Point(114,44), Size=new Size(250,20),
            Font=new Font("Segoe UI",9), ForeColor=Color.FromArgb(100,100,95), BackColor=Color.Transparent });

        pnl.Controls.Add(new Label { Text=score.Points.ToString(),
            Location=new Point(w-130,14), Size=new Size(120,34),
            Font=new Font("Segoe UI Black",20,FontStyle.Bold),
            ForeColor=first?Color.FromArgb(200,120,10):Color.FromArgb(30,30,30),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleRight });
        pnl.Controls.Add(new Label { Text=score.Won?"Gagne":"Perdu",
            Location=new Point(w-130,52), Size=new Size(120,20),
            Font=new Font("Segoe UI",9), BackColor=Color.Transparent,
            ForeColor=score.Won?Color.FromArgb(60,170,80):Color.FromArgb(190,50,50),
            TextAlign=ContentAlignment.MiddleRight });

        return pnl;
    }
}
