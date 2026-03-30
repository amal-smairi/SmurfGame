using SmurfForestGame.Controls;
using SmurfForestGame.Models;
using SmurfForestGame.ViewModels;

namespace SmurfForestGame.Forms;

public class CharacterSelectForm : Form
{
    private readonly CharacterSelectViewModel _vm = new();
    public Smurf? ChosenSmurf { get; private set; }

    private readonly List<Panel> _cards = new();
    private SmurfUc _preview = new();
    private Label   _lblName = new(), _lblDesc = new();
    private Panel   _barForce = new(), _barVit = new(), _barSante = new();
    private Label   _lblFV = new(), _lblVV = new(), _lblSV = new();

    private static readonly Dictionary<SmurfType, Image?> _portCache = new();
    private static Image? LoadPortrait(SmurfType t)
    {
        if (_portCache.TryGetValue(t, out var c)) return c;
        string prefix = t switch { SmurfType.Hefty=>"hefty", SmurfType.Brainy=>"brainy",
                                   SmurfType.Smurfette=>"smurfette", _=>"grandpa" };
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", prefix+"_droite.png");
        Image? img = null;
        try { if (File.Exists(path)) img = Image.FromFile(path); } catch { }
        _portCache[t] = img; return img;
    }

    public CharacterSelectForm()
    {
        Text = "Choisir ton Schtroumpf"; Size = new Size(940, 720);
        StartPosition = FormStartPosition.CenterScreen; BackColor = Color.FromArgb(248,248,244);
        FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; DoubleBuffered = true;
        BuildUI(); SelectSmurf(SmurfType.Hefty);
    }

    private void BuildUI()
    {
        // Titre — Font dans using via lambda paint pas possible → stocké dans control Font property (dispose auto)
        Controls.Add(new Label { Text="LA FORET MAGIQUE", Location=new Point(0,22), Size=new Size(940,20),
            Font=new Font("Segoe UI",9,FontStyle.Bold), ForeColor=Color.FromArgb(130,130,130),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter });
        Controls.Add(new Label { Text="Choisis ton Schtroumpf", Location=new Point(0,42), Size=new Size(940,46),
            Font=new Font("Segoe UI",26,FontStyle.Bold), ForeColor=Color.FromArgb(220,130,20),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter });
        Controls.Add(new Label { Text="Chaque personnage a des stats differentes", Location=new Point(0,88),
            Size=new Size(940,24), Font=new Font("Segoe UI",11), ForeColor=Color.FromArgb(150,150,145),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter });

        int cardW=196, cardH=240, startX=(940-4*196-3*20)/2, cardY=124, cx=startX;
        foreach (var info in _vm.AllSmurfs)
        {
            var card = BuildCard(info, cardW, cardH);
            card.Location = new Point(cx, cardY); Controls.Add(card); _cards.Add(card); cx += cardW+20;
        }

        // Panneau sélection
        var selPnl = new Panel { Location=new Point(20,cardY+cardH+18), Size=new Size(900,88), BackColor=Color.White };
        selPnl.Paint += (s,e) => { using var p=new Pen(Color.FromArgb(220,220,215),1); e.Graphics.DrawRectangle(p,0,0,selPnl.Width-1,selPnl.Height-1); };

        _preview = new SmurfUc { Location=new Point(14,14), Size=new Size(52,52) };
        _lblName = new Label { Location=new Point(76,10), Size=new Size(500,30),
            Font=new Font("Segoe UI",13,FontStyle.Bold), ForeColor=Color.FromArgb(30,30,30), BackColor=Color.Transparent };
        _lblDesc = new Label { Location=new Point(76,42), Size=new Size(600,32),
            Font=new Font("Segoe UI",10), ForeColor=Color.FromArgb(100,100,95), BackColor=Color.Transparent };

        var btnJouer = new Button { Text="Jouer", Location=new Point(770,22), Size=new Size(116,44),
            FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(35,130,35), ForeColor=Color.White,
            Font=new Font("Segoe UI",12,FontStyle.Bold), Cursor=Cursors.Hand };
        btnJouer.FlatAppearance.BorderSize=0; btnJouer.Click += OnJouer;
        selPnl.Controls.AddRange(new Control[]{_preview,_lblName,_lblDesc,btnJouer});
        Controls.Add(selPnl);

        // Stats
        var statPnl = new Panel { Location=new Point(20,cardY+cardH+118), Size=new Size(900,110), BackColor=Color.White };
        statPnl.Paint += (s,e) => { using var p=new Pen(Color.FromArgb(220,220,215),1); e.Graphics.DrawRectangle(p,0,0,statPnl.Width-1,statPnl.Height-1); };
        AddStat(statPnl,"Force",  Color.FromArgb(210,55,55),  10, 10, ref _barForce, ref _lblFV);
        AddStat(statPnl,"Vitesse",Color.FromArgb(60,130,230), 10, 45, ref _barVit,   ref _lblVV);
        AddStat(statPnl,"Sante",  Color.FromArgb(55,175,75),  10, 80, ref _barSante, ref _lblSV);
        Controls.Add(statPnl);

        // Nom joueur
        var nomPnl = new Panel { Location=new Point(20,cardY+cardH+240), Size=new Size(900,76), BackColor=Color.White };
        nomPnl.Paint += (s,e) => { using var p=new Pen(Color.FromArgb(220,220,215),1); e.Graphics.DrawRectangle(p,0,0,nomPnl.Width-1,nomPnl.Height-1); };
        nomPnl.Controls.Add(new Label { Text="Nom du joueur", Location=new Point(14,10), Size=new Size(500,18),
            Font=new Font("Segoe UI",9), ForeColor=Color.FromArgb(130,130,125), BackColor=Color.Transparent });
        var txtNom = new TextBox { Text=_vm.PlayerName, Location=new Point(14,32), Size=new Size(870,32),
            Font=new Font("Segoe UI",12), BorderStyle=BorderStyle.FixedSingle, BackColor=Color.White };
        txtNom.TextChanged += (_, _) => _vm.PlayerName = txtNom.Text;
        nomPnl.Controls.Add(txtNom);
        Controls.Add(nomPnl);
    }

    private void AddStat(Panel parent, string label, Color color, int x, int y, ref Panel fill, ref Label val)
    {
        parent.Controls.Add(new Label { Text=label, Location=new Point(x,y+2), Size=new Size(68,20),
            Font=new Font("Segoe UI",9), ForeColor=Color.FromArgb(130,130,125), BackColor=Color.Transparent });
        var track = new Panel { Location=new Point(x+72,y+5), Size=new Size(740,12), BackColor=Color.FromArgb(228,228,225) };
        var f = new Panel { Location=new Point(0,0), Size=new Size(0,12), BackColor=color };
        track.Controls.Add(f); fill = f;
        var v = new Label { Location=new Point(x+820,y+2), Size=new Size(40,20),
            Font=new Font("Segoe UI",9,FontStyle.Bold), ForeColor=Color.FromArgb(80,80,75),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleRight };
        val = v;
        parent.Controls.AddRange(new Control[]{track, v});
    }

    private Panel BuildCard(SmurfInfo info, int w, int h)
    {
        var pnl = new Panel { Size=new Size(w,h), BackColor=Color.FromArgb(248,247,242), Cursor=Cursors.Hand, Tag=info };
        pnl.Paint += (s,e) =>
        {
            bool sel = _vm.SelectedType == info.Type;
            var g = e.Graphics; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (sel) { g.FillRectangle(Brushes.White,0,0,pnl.Width,pnl.Height);
                using var sp=new Pen(Color.FromArgb(60,170,90),2.5f); g.DrawRectangle(sp,1,1,pnl.Width-3,pnl.Height-3); }
            else { using var np=new Pen(Color.FromArgb(215,215,210),1); g.DrawRectangle(np,0,0,pnl.Width-1,pnl.Height-1); }
        };

        Color avatarBg = info.Type switch {
            SmurfType.Hefty=>Color.FromArgb(210,230,250), SmurfType.Brainy=>Color.FromArgb(225,215,255),
            SmurfType.Smurfette=>Color.FromArgb(255,215,225), _=>Color.FromArgb(255,235,200) };

        var avt = new Panel { Location=new Point((w-72)/2,14), Size=new Size(72,72), BackColor=Color.Transparent };
        avt.Paint += (s,e) =>
        {
            var g = e.Graphics; g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            using var b = new SolidBrush(avatarBg); g.FillEllipse(b,0,0,71,71);
            var img = LoadPortrait(info.Type);
            if (img != null) g.DrawImage(img,6,6,60,60);
            else { using var skin=new SolidBrush(Color.FromArgb(30,144,255)); g.FillEllipse(skin,14,18,44,35); g.FillEllipse(skin,20,8,32,30); }
        };

        var lblN = new Label { Text=info.DisplayName, Location=new Point(4,94), Size=new Size(w-8,26),
            Font=new Font("Segoe UI",11,FontStyle.Bold), ForeColor=Color.FromArgb(30,30,30),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter };

        AddMiniStat(pnl,"Force",  Color.FromArgb(210,55,55),  info.Damage*4,     144);
        AddMiniStat(pnl,"Vitesse",Color.FromArgb(60,130,230), info.Speed*45,     170);
        AddMiniStat(pnl,"Sante",  Color.FromArgb(55,175,75),  info.MaxHp/2,      196);

        pnl.Controls.AddRange(new Control[]{avt,lblN});

        void Click(object? s, EventArgs ev2)
        { SelectSmurf(info.Type); foreach(var c in _cards) c.Invalidate(true); }
        pnl.Click+=Click; avt.Click+=Click; lblN.Click+=Click;
        return pnl;
    }

    private void AddMiniStat(Panel parent, string lbl, Color color, int pct, int y)
    {
        int tw = parent.Width-54;
        parent.Controls.Add(new Label { Text=lbl, Location=new Point(8,y), Size=new Size(40,16),
            Font=new Font("Segoe UI",7), ForeColor=Color.FromArgb(140,140,135), BackColor=Color.Transparent });
        var track = new Panel { Location=new Point(50,y+3), Size=new Size(tw,8), BackColor=Color.FromArgb(224,224,220) };
        var fill  = new Panel { Location=new Point(0,0), Size=new Size(tw*Math.Min(pct,100)/100,8), BackColor=color };
        track.Controls.Add(fill);
        parent.Controls.Add(track);
        parent.Controls.Add(new Label { Text=pct.ToString(), Location=new Point(parent.Width-34,y-1), Size=new Size(30,16),
            Font=new Font("Segoe UI",7,FontStyle.Bold), ForeColor=Color.FromArgb(100,100,95),
            BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleRight });
    }

    private void SelectSmurf(SmurfType type)
    {
        _vm.SelectedType = type; var info = _vm.SelectedInfo;
        _preview.SmurfType = type;
        _lblName.Text = info.DisplayName;
        _lblDesc.Text = info.Description.Replace("\n"," — ");
        UpdateBar(_barForce, _lblFV, info.Damage*4);
        UpdateBar(_barVit,   _lblVV, info.Speed*45);
        UpdateBar(_barSante, _lblSV, info.MaxHp/2);
        foreach (var c in _cards) c.Invalidate(true);
    }

    private static void UpdateBar(Panel fill, Label val, int pct)
    {
        if (fill.Parent == null) return;
        fill.Width = fill.Parent.Width * Math.Min(pct,100) / 100;
        val.Text   = pct.ToString();
    }

    private void OnJouer(object? s, EventArgs e)
    { ChosenSmurf=_vm.CreateSmurf(); DialogResult=DialogResult.OK; Close(); }
}
