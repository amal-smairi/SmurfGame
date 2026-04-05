using SmurfControlLibrary;
using SmurfGameBD.Model;
using SmurfGameBD.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace TesterSmurfGame
{
    /// <summary>
    /// GameGridForm amélioré — style Pac-Man avec support SmurfType.
    /// • Images spécifiques par type de smurf (hefty/brainy/smurfette/grandpa)
    /// • Stats différentes selon le type
    /// • Flux automatique : pas de formulaire à remplir
    /// • Écran de résultat GameResultDialog style SmurfForestV2
    /// </summary>
    public partial class GameGridForm : Form
    {
        // ── Constantes grille ──────────────────────────────────────────────
        private const int CELL    = 40;
        private const int COLS    = 19;
        private const int ROWS    = 19;
        private const int PANEL_W = 270;
        private const int MAX_LEVEL = 5;

        // ── Labyrinthe ─────────────────────────────────────────────────────
        private static readonly int[,] MAZE_TEMPLATE = new int[ROWS, COLS]
        {
            {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            {1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,1},
            {1,0,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,0,1},
            {1,0,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,0,1},
            {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            {1,0,1,1,0,1,0,1,1,1,1,1,0,1,0,1,1,0,1},
            {1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1},
            {1,1,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,1,1},
            {1,1,1,1,0,1,0,0,0,0,0,0,0,1,0,1,1,1,1},
            {0,0,0,0,0,1,0,1,1,0,1,1,0,1,0,0,0,0,0},
            {1,1,1,1,0,1,0,0,0,0,0,0,0,1,0,1,1,1,1},
            {1,1,1,1,0,1,0,1,1,1,1,1,0,1,0,1,1,1,1},
            {1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,1},
            {1,0,1,1,0,1,1,1,0,1,0,1,1,1,0,1,1,0,1},
            {1,0,0,1,0,0,0,0,0,0,0,0,0,0,0,1,0,0,1},
            {1,1,0,1,0,1,0,1,1,1,1,1,0,1,0,1,0,1,1},
            {1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1},
            {1,0,1,1,1,1,1,1,0,1,0,1,1,1,1,1,1,0,1},
            {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
        };

        // ── État du jeu ────────────────────────────────────────────────────
        private int[,] maze = new int[ROWS, COLS];
        private Smurf smurfActuel = null!;
        private List<Bug>  bugs  = new();
        private List<Item> items = new();

        private int smurfCol, smurfRow;
        private int starCol,  starRow;

        private bool gameWon   = false;
        private bool gameEnded = false;
        private int  currentLevel = 1, currentScore = 0;
        private int  itemsCollectedThisLevel = 0, secondsElapsed = 0;
        private bool musicMuted = false;

        // ── Ennemis ────────────────────────────────────────────────────────
        private class EnemyState
        {
            public int Id, Col, Row, NiveauDanger;
            public bool IsBzzFly;
            public int DirCol, DirRow;
            public int MoveInterval;
        }
        private List<EnemyState> enemies = new();

        // ── Images ────────────────────────────────────────────────────────
        private Image? imgHouse, imgTree, imgMushR, imgMushB, imgMushG;
        private Image? imgSpider, imgBzzFly, imgBerry, imgRedPotion, imgBluePotion, imgObjectif;
        private Image? imgSmurfBas, imgSmurfHaut, imgSmurfGauche, imgSmurfDroite;

        // ── Sons ──────────────────────────────────────────────────────────
        private SoundPlayer? sndCollect, sndAttack, sndBzzHit, sndVictory;
        private SoundPlayer? sndGameOver, sndLevelUp, sndObstacle, sndBgm;
        private System.Windows.Forms.Timer? bgmTimer;

        // ── UI ────────────────────────────────────────────────────────────
        private Panel pnlGrid = null!;
        private Panel pnlInfo = null!;
        private Label lblNom = null!, lblHP = null!, lblPos = null!;
        private Label lblItems = null!, lblScore = null!, lblMsg = null!;
        private Label lblLevel = null!, lblTimer = null!, lblType = null!;
        private ProgressBar pbHP = null!, pbLevel = null!;
        private Button btnMute = null!;

        // ── Timers ────────────────────────────────────────────────────────
        private System.Windows.Forms.Timer moveTimer   = null!;
        private System.Windows.Forms.Timer enemyTimer  = null!;
        private System.Windows.Forms.Timer redrawTimer = null!;
        private System.Windows.Forms.Timer chronoTimer = null!;

        // ── Input ─────────────────────────────────────────────────────────
        private bool kLeft, kRight, kUp, kDown;
        private readonly Random rand = new();

        // ── Rendu ─────────────────────────────────────────────────────────
        private Bitmap? bmpBackground;
        private int smurfDirC = 0, smurfDirR = 1;
        private readonly HashSet<(int, int)> _collectedDots = new();

        public GameGridForm(Smurf smurf)
        {
            smurfActuel  = smurf;
            currentLevel = 1;
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { e.Handled = true; SetKey(e.KeyCode, true); };
            this.KeyUp   += (s, e) => { e.Handled = true; SetKey(e.KeyCode, false); };
            ChargerImages();
            ChargerSons();
            ChargerPartie();
            StartBgm();
        }

        // ═══════════════════════════════════════════════════════════════
        //  CHARGEMENT IMAGES
        // ═══════════════════════════════════════════════════════════════
        private void ChargerImages()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            imgHouse      = Load(dir, "house.png");
            imgTree       = Load(dir, "tree.png");
            imgMushR      = Load(dir, "mushroom_red.png");
            imgMushB      = Load(dir, "mushroom_blue.png");
            imgMushG      = Load(dir, "mushroom_green.png");
            imgSpider     = Load(dir, "spider.png");
            imgBzzFly     = Load(dir, "bzzfly.png");
            imgBerry      = Load(dir, "berry.png");
            imgRedPotion  = Load(dir, "red_potion.png");
            imgBluePotion = Load(dir, "blue_potion.png");
            imgObjectif   = Load(dir, "objectif.png");

            // Images selon le type de smurf
            string prefix = smurfActuel.TypeSmurf switch
            {
                SmurfType.Hefty     => "hefty",
                SmurfType.Brainy    => "brainy",
                SmurfType.Smurfette => "smurfette",
                SmurfType.Papa      => "grandpa",
                _                   => "smurf"
            };
            imgSmurfBas    = Load(dir, $"{prefix}_bas.png")    ?? Load(dir, "smurf_bas.png");
            imgSmurfHaut   = Load(dir, $"{prefix}_haut.png")   ?? Load(dir, "smurf_haut.png");
            imgSmurfGauche = Load(dir, $"{prefix}_gauche.png") ?? Load(dir, "smurf_gauche.png");
            imgSmurfDroite = Load(dir, $"{prefix}_droite.png") ?? Load(dir, "smurf_droite.png");
        }

        private static Image? Load(string dir, string file)
        {
            string p = Path.Combine(dir, file);
            if (!File.Exists(p)) return null;
            try { return Image.FromStream(new MemoryStream(File.ReadAllBytes(p))); }
            catch { return null; }
        }

        private void ChargerSons()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sounds");
            sndCollect  = LS(dir, "collect.wav");
            sndAttack   = LS(dir, "attack.wav");
            sndBzzHit   = LS(dir, "bzzfly_hit.wav");
            sndVictory  = LS(dir, "victory.wav");
            sndGameOver = LS(dir, "gameover.wav");
            sndLevelUp  = LS(dir, "levelup.wav");
            sndObstacle = LS(dir, "obstacle.wav");
            sndBgm      = LS(dir, "bgm.wav");
        }
        private static SoundPlayer? LS(string dir, string f)
        {
            string p = Path.Combine(dir, f);
            if (!File.Exists(p)) return null;
            try
            {
                var sp = new SoundPlayer(p);
                sp.LoadAsync(); // FIX: précharger pour éviter silences au premier lancement
                return sp;
            }
            catch { return null; }
        }
        // FIX: Stop avant Play pour éviter blocage si le son précédent tourne encore
        private void PS(SoundPlayer? pl) { if (pl == null) return; try { pl.Stop(); pl.Play(); } catch { } }

        private void StartBgm()
        {
            if (sndBgm == null || musicMuted) return;
            // FIX: PlayLooping pour une musique continue sans silences entre les répétitions
            try { sndBgm.PlayLooping(); } catch { }
        }
        private void ToggleMute()
        {
            musicMuted = !musicMuted;
            btnMute.Text = musicMuted ? "🔇 Son Off" : "🔊 Son On";
            btnMute.BackColor = musicMuted ? Color.FromArgb(120, 80, 80) : Color.FromArgb(60, 120, 60);
            if (musicMuted) { bgmTimer?.Stop(); try { sndBgm?.Stop(); } catch { } }
            else { try { sndBgm?.PlayLooping(); } catch { } }
        }

        // ═══════════════════════════════════════════════════════════════
        //  INITIALISATION PARTIE
        // ═══════════════════════════════════════════════════════════════
        private void ChargerPartie()
        {
            // Recharger le smurf depuis la DB (pour avoir les dernières données)
            var fresh = GameManager.GetSmurfById(smurfActuel.Id);
            if (fresh != null) smurfActuel = fresh;

            gameWon = false; gameEnded = false;
            itemsCollectedThisLevel = 0;
            secondsElapsed = 0;
            _collectedDots.Clear();
            // ── FIX: réinitialiser l'état des touches pour éviter blocage flèches ──
            kLeft = kRight = kUp = kDown = false;

            Array.Copy(MAZE_TEMPLATE, maze, MAZE_TEMPLATE.Length);

            smurfCol = 1; smurfRow = ROWS - 2;
            starCol  = COLS - 2; starRow = 1;
            EnsureFreeMazeCells();

            bugs  = GameManager.GetAllBugs();
            items = GameManager.GetAvailableItems();

            PlacerEnnemis();
            PlacerItemsDansLabyrinthe();

            if (pnlGrid == null) BatirInterface();
            PrerenderBackground();
            StartTimers();
            MajInfo();
            this.ActiveControl = null;
            // FIX: BeginInvoke pour redonner le focus APRÈS que la MessageBox soit fermée
            this.Focus();
        }

        private void EnsureFreeMazeCells()
        {
            maze[smurfRow, smurfCol]  = 0;
            maze[1, COLS - 2]         = 0;
            maze[ROWS / 2, COLS / 2]  = 0;
        }

        private void PlacerEnnemis()
        {
            enemies.Clear();
            var corridors  = GetAllCorridors();
            int speedBase  = Math.Max(3, 10 - currentLevel);

            foreach (var bug in bugs)
            {
                Point pos = PickCorridorFarFrom(corridors, smurfCol, smurfRow, 6);
                var   dir = RandomDir(pos.X, pos.Y);
                bool isBzz = bug is BzzFly;
                enemies.Add(new EnemyState
                {
                    Id           = bug.Id,
                    Col = pos.X, Row = pos.Y,
                    NiveauDanger = bug.NiveauDanger,
                    IsBzzFly     = isBzz,
                    DirCol = dir.X, DirRow = dir.Y,
                    MoveInterval = isBzz ? Math.Max(2, speedBase) : speedBase
                });
            }
        }

        private void PlacerItemsDansLabyrinthe()
        {
            var corridors = GetAllCorridors();
            foreach (var item in items)
            {
                Point p;
                int tries = 0;
                do
                {
                    p = corridors[rand.Next(corridors.Count)];
                    tries++;
                } while (tries < 50 && (
                    (p.X == smurfCol && p.Y == smurfRow) ||
                    (p.X == starCol  && p.Y == starRow)  ||
                    IsEnemyAt(p.X, p.Y)));
                item.PositionX = p.X;
                item.PositionY = p.Y;
            }
        }

        private List<Point> GetAllCorridors()
        {
            var list = new List<Point>();
            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    if (maze[r, c] == 0) list.Add(new Point(c, r));
            return list;
        }

        private Point PickCorridorFarFrom(List<Point> corridors, int fc, int fr, int minDist)
        {
            for (int i = 0; i < 200; i++)
            {
                var p = corridors[rand.Next(corridors.Count)];
                if (Math.Abs(p.X - fc) + Math.Abs(p.Y - fr) >= minDist) return p;
            }
            return corridors[rand.Next(corridors.Count)];
        }

        private Point RandomDir(int col, int row)
        {
            var dirs = new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };
            foreach (var d in Shuffle(dirs))
                if (IsWalkable(col + d.X, row + d.Y)) return d;
            return new Point(1, 0);
        }

        private T[] Shuffle<T>(T[] arr)
        {
            for (int i = arr.Length - 1; i > 0; i--)
            { int j = rand.Next(i + 1); (arr[i], arr[j]) = (arr[j], arr[i]); }
            return arr;
        }

        private bool IsWalkable(int col, int row)
        {
            if (row == ROWS / 2) { col = ((col % COLS) + COLS) % COLS; return maze[row, col] == 0; }
            return col >= 0 && col < COLS && row >= 0 && row < ROWS && maze[row, col] == 0;
        }

        private bool IsEnemyAt(int col, int row) { foreach (var e in enemies) if (e.Col == col && e.Row == row) return true; return false; }

        // ═══════════════════════════════════════════════════════════════
        //  INTERFACE
        // ═══════════════════════════════════════════════════════════════
        private void BatirInterface()
        {
            int gPx = COLS * CELL, gPy = ROWS * CELL;

            pnlGrid = new DoubleBufferedPanel
            {
                Location = new Point(0, 0),
                Size     = new Size(gPx, gPy),
                BackColor = Color.Black,
                TabStop  = false
            };
            pnlGrid.Paint += PnlGrid_Paint;
            pnlGrid.Click += (s, e) => this.Focus();
            this.Controls.Add(pnlGrid);

            pnlInfo = new Panel
            {
                Location  = new Point(gPx + 4, 0),
                Size      = new Size(PANEL_W, gPy),
                BackColor = Color.FromArgb(238, 252, 222),
                BorderStyle = BorderStyle.FixedSingle,
                TabStop   = false
            };
            this.Controls.Add(pnlInfo);
            BatirPanelInfo();
            this.ClientSize = new Size(gPx + 4 + PANEL_W, gPy);
        }

        private void BatirPanelInfo()
        {
            int y = 8, W = PANEL_W - 16;
            var titleF = new Font("Segoe UI", 11f, FontStyle.Bold);
            var boldF  = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            var normF  = new Font("Segoe UI", 9f);
            var italF  = new Font("Segoe UI", 8.5f, FontStyle.Italic);

            var lT = AddLbl(pnlInfo, "🌲 La Forêt Magique", 8, y, W, 28, titleF, Color.FromArgb(0, 110, 40));
            lT.TextAlign = ContentAlignment.MiddleCenter; y += 32;

            // Type de smurf
            string typeLabel = smurfActuel.TypeSmurf switch
            {
                SmurfType.Hefty     => "💪 Costaud",
                SmurfType.Brainy    => "🤓 À Lunettes",
                SmurfType.Smurfette => "🌸 Schtroumpfette",
                SmurfType.Papa      => "🔮 Grand Schtroumpf",
                _                   => "💙 Schtroumpf"
            };
            lblType = AddLbl(pnlInfo, typeLabel, 8, y, W, 22, boldF, Color.FromArgb(60, 80, 180));
            lblType.TextAlign = ContentAlignment.MiddleCenter; y += 26;

            // Bandeau niveau
            var pnlLvl = new Panel { Location = new Point(8, y), Size = new Size(W, 34), BackColor = LevelColor(currentLevel) };
            pnlLvl.Paint += (s, e) =>
            {
                using var f = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                e.Graphics.DrawString($"NIVEAU {currentLevel}/{MAX_LEVEL} — {LevelName(currentLevel)}", f, Brushes.White, 6, 8);
            };
            pnlInfo.Controls.Add(pnlLvl); y += 40;

            pbLevel = new ProgressBar { Location = new Point(8, y), Size = new Size(W, 10), Minimum = 0, Maximum = NbItemsReq(), Style = ProgressBarStyle.Continuous };
            pnlInfo.Controls.Add(pbLevel); y += 14;
            lblLevel = AddLbl(pnlInfo, "", 8, y, W, 18, italF, Color.DimGray); y += 22;
            AddSep(pnlInfo, 8, y, W); y += 10;

            lblNom  = AddLbl(pnlInfo, "", 8, y, W, 22, boldF, Color.FromArgb(20, 60, 200)); y += 26;
            AddLbl(pnlInfo, "Points de vie :", 8, y, 110, 20, normF, Color.DimGray); y += 20;

            int maxHp = GameManager.GetMaxHp(smurfActuel.TypeSmurf);
            pbHP = new ProgressBar { Location = new Point(8, y), Size = new Size(W, 18), Minimum = 0, Maximum = maxHp, Style = ProgressBarStyle.Continuous };
            pnlInfo.Controls.Add(pbHP); y += 24;
            lblHP    = AddLbl(pnlInfo, "", 8, y, W, 20, normF, Color.DarkGreen); y += 22;
            lblPos   = AddLbl(pnlInfo, "", 8, y, W, 20, normF, Color.DimGray); y += 22;
            lblItems = AddLbl(pnlInfo, "", 8, y, W, 20, normF, Color.FromArgb(80, 40, 160)); y += 22;
            AddSep(pnlInfo, 8, y, W); y += 8;
            lblScore = AddLbl(pnlInfo, "Score: 0", 8, y, W, 24, boldF, Color.FromArgb(170, 100, 0)); y += 26;
            lblTimer = AddLbl(pnlInfo, "⏱  00:00", 8, y, W, 22, boldF, Color.FromArgb(40, 90, 160)); y += 26;
            AddSep(pnlInfo, 8, y, W); y += 8;

            AddLbl(pnlInfo, "Légende :", 8, y, W, 20, boldF, Color.Black); y += 20;
            string[] leg = { "⭐ Salsepareille → Victoire !", "🫐 Berry → +HP", "🔴 Red Potion → +HP×2", "🔵 Blue Potion → +HP all", "🕷 Spider → −HP contact", "🦟 BzzFly → piqûre rapide", "🏠 Maison = MUR" };
            Color[]  legC= { Color.FromArgb(160,110,0), Color.ForestGreen, Color.Crimson, Color.RoyalBlue, Color.FromArgb(90,20,90), Color.FromArgb(140,70,0), Color.Gray };
            for (int i = 0; i < leg.Length; i++) { AddLbl(pnlInfo, leg[i], 8, y, W, 17, normF, legC[i]); y += 17; }
            y += 6; AddSep(pnlInfo, 8, y, W); y += 8;
            AddLbl(pnlInfo, "↑↓←→  Déplacer le Smurf", 8, y, W, 17, italF, Color.SlateGray); y += 22;

            lblMsg = new Label { Location = new Point(8, y), Size = new Size(W, 52), Font = italF, ForeColor = Color.DarkGreen, AutoSize = false };
            pnlInfo.Controls.Add(lblMsg); y += 56;

            btnMute = MakeBtn("🔊 Son On", 8, y, W, 28, Color.FromArgb(60, 120, 60));
            btnMute.Click += (s, e) => ToggleMute(); pnlInfo.Controls.Add(btnMute); y += 34;

            var btnLB = MakeBtn("🏆 Leaderboard", 8, y, W, 28, Color.FromArgb(40, 100, 180));
            btnLB.Click += (s, e) => new LeaderboardForm().ShowDialog(); pnlInfo.Controls.Add(btnLB); y += 34;

            int bw = (W - 4) / 2;
            var btnRef = MakeBtn("↺ Rafraîchir", 8, y, bw, 28, Color.FromArgb(50, 130, 210));
            btnRef.Click += (s, e) => Recharger(); pnlInfo.Controls.Add(btnRef);
            var btnRst = MakeBtn("⚠ Reset", bw + 12, y, bw, 28, Color.FromArgb(180, 40, 40));
            btnRst.Click += (s, e) =>
            {
                if (MessageBox.Show("Réinitialiser ?", "Confirmer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                { GameManager.ResetGame(); this.Close(); }
            };
            pnlInfo.Controls.Add(btnRst);
        }

        // ═══════════════════════════════════════════════════════════════
        //  TIMERS
        // ═══════════════════════════════════════════════════════════════
        private void StartTimers()
        {
            moveTimer?.Dispose(); enemyTimer?.Dispose(); redrawTimer?.Dispose(); chronoTimer?.Dispose();

            int moveInterval = GameManager.GetMoveInterval(smurfActuel.TypeSmurf);
            moveTimer = new System.Windows.Forms.Timer { Interval = moveInterval };
            moveTimer.Tick += MoveTimer_Tick;
            moveTimer.Start();

            int eInterval = Math.Max(250, 500 - currentLevel * 30);
            enemyTimer = new System.Windows.Forms.Timer { Interval = eInterval };
            enemyTimer.Tick += EnemyTimer_Tick;
            enemyTimer.Start();

            redrawTimer = new System.Windows.Forms.Timer { Interval = 50 };
            redrawTimer.Tick += (s, e) => pnlGrid?.Invalidate();
            redrawTimer.Start();

            chronoTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            chronoTimer.Tick += (s, e) => { secondsElapsed++; MajTimer(); };
            chronoTimer.Start();
        }

        private void StopTimers()
        {
            moveTimer?.Stop(); enemyTimer?.Stop(); chronoTimer?.Stop();
        }

        // ═══════════════════════════════════════════════════════════════
        //  RENDU PRÉ-CALCULÉ
        // ═══════════════════════════════════════════════════════════════
        private void PrerenderBackground()
        {
            int W = COLS * CELL, H = ROWS * CELL;
            bmpBackground?.Dispose();
            bmpBackground = new Bitmap(W, H);
            using var g = Graphics.FromImage(bmpBackground);
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.Black);
            for (int row = 0; row < ROWS; row++)
                for (int col = 0; col < COLS; col++)
                {
                    int px = col * CELL, py = row * CELL;
                    if (maze[row, col] == 1) DrawWallCell(g, px, py, row, col);
                    else DrawCorridorCell(g, px, py);
                }
            using var gridPen = new Pen(Color.FromArgb(20, 20, 80, 20), 0.5f);
            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    if (maze[r, c] == 0)
                        g.DrawRectangle(gridPen, c * CELL, r * CELL, CELL, CELL);
        }

        private void DrawWallCell(Graphics g, int px, int py, int row, int col)
        {
            Color wallBase = currentLevel switch
            {
                1 => Color.FromArgb(30, 80, 200), 2 => Color.FromArgb(20, 120, 60),
                3 => Color.FromArgb(100, 60, 20), 4 => Color.FromArgb(120, 30, 120),
                _ => Color.FromArgb(60, 20, 100)
            };
            using var wb = new SolidBrush(wallBase);
            g.FillRectangle(wb, px, py, CELL, CELL);

            Color bLight = currentLevel switch
            {
                1 => Color.FromArgb(80, 140, 255), 2 => Color.FromArgb(100, 200, 100),
                3 => Color.FromArgb(220, 180, 80),  4 => Color.FromArgb(200, 100, 200),
                _ => Color.FromArgb(140, 80, 255)
            };
            bool fTop = row > 0 && maze[row-1,col] == 0, fBot = row < ROWS-1 && maze[row+1,col] == 0;
            bool fLft = col > 0 && maze[row,col-1] == 0, fRgt = col < COLS-1 && maze[row,col+1] == 0;
            using var pen = new Pen(bLight, 2.5f);
            if (fTop) g.DrawLine(pen, px+1, py+1, px+CELL-1, py+1);
            if (fBot) g.DrawLine(pen, px+1, py+CELL-1, px+CELL-1, py+CELL-1);
            if (fLft) g.DrawLine(pen, px+1, py+1, px+1, py+CELL-1);
            if (fRgt) g.DrawLine(pen, px+CELL-1, py+1, px+CELL-1, py+CELL-1);

            int hash = (row * 31 + col * 17) % 6;
            Image? decor = hash switch { 0 or 1 => imgHouse, 2 => imgTree, 3 => imgMushR, 4 => imgMushB, _ => imgMushG };
            if (decor != null) g.DrawImage(decor, px+2, py+2, CELL-4, CELL-4);
        }

        private void DrawCorridorCell(Graphics g, int px, int py)
        {
            Color grassColor = currentLevel switch
            {
                1 => Color.FromArgb(30, 100, 30), 2 => Color.FromArgb(20, 80, 40),
                3 => Color.FromArgb(80, 70, 20),  4 => Color.FromArgb(60, 20, 60),
                _ => Color.FromArgb(20, 20, 60)
            };
            using var gb = new SolidBrush(grassColor);
            g.FillRectangle(gb, px, py, CELL, CELL);
            using var lg = new SolidBrush(Color.FromArgb(15, 80, 200, 80));
            g.FillRectangle(lg, px+2, py+2, CELL/2-2, CELL/2-2);
        }

        // ═══════════════════════════════════════════════════════════════
        //  PAINT DYNAMIQUE
        // ═══════════════════════════════════════════════════════════════
        private void PnlGrid_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            if (bmpBackground != null) g.DrawImage(bmpBackground, 0, 0);
            float t = Environment.TickCount64 / 1000f;
            DrawDots(g);

            // Items
            foreach (var item in items)
            {
                int col = item.PositionX, row = item.PositionY;
                if (col < 0 || col >= COLS || row < 0 || row >= ROWS) continue;
                int px = col*CELL+2, py = row*CELL+2, sz = CELL-4;
                float pulse = (float)(Math.Sin(t * 2.8 + item.Id) * 0.3 + 0.7);
                Color halo = item is Berry ? Color.LightGreen : item is RedPotion ? Color.LightCoral : Color.LightBlue;
                using (var hb = new SolidBrush(Color.FromArgb((int)(90*pulse), halo)))
                    g.FillEllipse(hb, col*CELL, row*CELL, CELL, CELL);
                Image? img = item is Berry ? imgBerry : item is RedPotion ? imgRedPotion : imgBluePotion;
                if (img != null) g.DrawImage(img, px, py, sz, sz);
                else
                {
                    Color fc = item is Berry ? Color.LimeGreen : item is RedPotion ? Color.Red : Color.Blue;
                    using var sb = new SolidBrush(fc);
                    g.FillEllipse(sb, px+4, py+4, sz-8, sz-8);
                }
            }

            // Étoile objectif
            if (!gameWon)
            {
                int px2 = starCol*CELL, py2 = starRow*CELL;
                float p2 = (float)(Math.Sin(t*3)*0.4+0.6);
                using (var halo = new SolidBrush(Color.FromArgb((int)(150*p2),255,215,0)))
                    g.FillEllipse(halo, px2-6, py2-6, CELL+12, CELL+12);
                if (imgObjectif != null) g.DrawImage(imgObjectif, px2+2, py2+2, CELL-4, CELL-4);
                else DrawStar(g, px2+CELL/2, py2+CELL/2, 15, 7, Brushes.Gold);
                using var fS = new Font("Segoe UI", 6.5f, FontStyle.Bold);
                g.DrawString("★ Sortie!", fS, new SolidBrush(Color.FromArgb(200,255,200,0)), px2-4, py2+CELL);
            }

            // Ennemis
            foreach (var en in enemies)
            {
                int px = en.Col*CELL, py = en.Row*CELL, sz = CELL-4;
                using (var sh = new SolidBrush(Color.FromArgb(60,0,0,0)))
                    g.FillEllipse(sh, px+4, py+sz, sz-4, 6);
                Color haloC = en.IsBzzFly ? Color.FromArgb(80,255,150,0) : Color.FromArgb(80,180,0,180);
                using (var hb = new SolidBrush(haloC))
                    g.FillEllipse(hb, px-2, py-2, CELL+4, CELL+4);
                Image? eImg = en.IsBzzFly ? imgBzzFly : imgSpider;
                if (eImg != null) g.DrawImage(eImg, px+2, py+2, sz, sz);
                else
                {
                    using var sb = new SolidBrush(en.IsBzzFly ? Color.Orange : Color.DarkViolet);
                    g.FillEllipse(sb, px+4, py+4, sz-4, sz-4);
                }
                using var fd = new Font("Segoe UI", 7f, FontStyle.Bold);
                g.DrawString($"×{en.NiveauDanger}", fd, new SolidBrush(Color.FromArgb(220,255,50,50)), px+1, py);
            }

            // Smurf
            {
                int px = smurfCol*CELL, py = smurfRow*CELL;
                using (var sh = new SolidBrush(Color.FromArgb(60,0,0,0)))
                    g.FillEllipse(sh, px+6, py+CELL-4, CELL-12, 8);
                using (var hb = new SolidBrush(Color.FromArgb(50,30,144,255)))
                    g.FillEllipse(hb, px-4, py-4, CELL+8, CELL+8);
                Image? smImg = (smurfDirC==0 && smurfDirR==-1) ? imgSmurfHaut
                             : (smurfDirC==0 && smurfDirR== 1) ? imgSmurfBas
                             : (smurfDirC==-1)                 ? imgSmurfGauche
                             :                                   imgSmurfDroite;
                if (smImg != null) g.DrawImage(smImg, px+1, py+1, CELL-2, CELL-2);
                else
                {
                    using var sb = new SolidBrush(Color.FromArgb(30,144,255));
                    g.FillEllipse(sb, px+4, py+4, CELL-8, CELL-8);
                }
                // Barre HP
                int maxHp = GameManager.GetMaxHp(smurfActuel.TypeSmurf);
                int hpW = (int)((smurfActuel?.PointsDeVie ?? maxHp) / (float)maxHp * (CELL-4));
                using (var bg2 = new SolidBrush(Color.FromArgb(160,120,0,0)))
                    g.FillRectangle(bg2, px+2, py-7, CELL-4, 5);
                int hp = smurfActuel?.PointsDeVie ?? maxHp;
                Color hpC = hp > maxHp*0.6 ? Color.LimeGreen : hp > maxHp*0.25 ? Color.Orange : Color.Red;
                using (var hpb = new SolidBrush(Color.FromArgb(220,hpC)))
                    g.FillRectangle(hpb, px+2, py-7, Math.Max(0,hpW), 5);
            }

            // HUD
            using var fHud = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var sbHud = new SolidBrush(Color.FromArgb(210,255,215,0));
            g.DrawString($"⭐ {currentScore:N0}", fHud, sbHud, 4, 4);
            int mm = secondsElapsed/60, ss2 = secondsElapsed%60;
            g.DrawString($"⏱ {mm:D2}:{ss2:D2}", fHud, sbHud, 4, 20);
        }

        private void DrawDots(Graphics g)
        {
            for (int row = 0; row < ROWS; row++)
            for (int col = 0; col < COLS; col++)
            {
                if (maze[row,col] != 0) continue;
                if (_collectedDots.Contains((col,row))) continue;
                if (HasItemAt(col,row)) continue;
                if (col == smurfCol && row == smurfRow) continue;
                if (col == starCol  && row == starRow)  continue;
                int px = col*CELL+CELL/2-3, py = row*CELL+CELL/2-3;
                using var sb = new SolidBrush(Color.FromArgb(160,255,220,80));
                g.FillEllipse(sb, px, py, 6, 6);
            }
        }

        private bool HasItemAt(int col, int row) { foreach (var it in items) if (it.PositionX==col&&it.PositionY==row) return true; return false; }

        private static void DrawStar(Graphics g, int cx, int cy, int outer, int inner, Brush brush)
        {
            var pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double a = Math.PI/2 + i*Math.PI/5;
                double r = i%2==0 ? outer : inner;
                pts[i] = new PointF(cx+(float)(r*Math.Cos(a)), cy-(float)(r*Math.Sin(a)));
            }
            g.FillPolygon(brush, pts);
        }

        // ═══════════════════════════════════════════════════════════════
        //  DÉPLACEMENT SMURF
        // ═══════════════════════════════════════════════════════════════
        private void SetKey(Keys k, bool down)
        {
            if (k == Keys.Left)  kLeft  = down;
            if (k == Keys.Right) kRight = down;
            if (k == Keys.Up)    kUp    = down;
            if (k == Keys.Down)  kDown  = down;
        }

        private void MoveTimer_Tick(object? s, EventArgs e)
        {
            if (gameWon || gameEnded) return;
            int dc = 0, dr = 0;
            if (kLeft)       { dc=-1; dr=0; }
            else if (kRight) { dc= 1; dr=0; }
            else if (kUp)    { dc=0; dr=-1; }
            else if (kDown)  { dc=0; dr= 1; }
            else return;

            int nc = smurfCol+dc, nr = smurfRow+dr;
            if (smurfRow == ROWS/2) nc = ((nc%COLS)+COLS)%COLS;

            if (!IsWalkable(nc,nr)) { PS(sndObstacle); Msg("🏠 Mur ! Trouvez un couloir.", Color.FromArgb(130,80,20)); return; }

            smurfDirC = dc; smurfDirR = dr;
            smurfCol = nc; smurfRow = nr;
            _collectedDots.Add((smurfCol,smurfRow));

            GameManager.MoveSmurf(smurfActuel.Id, smurfCol, smurfRow);
            VerifierItem();
            VerifierContactEnnemis();
            VerifierObjectif();

            var upd = GameManager.GetSmurfById(smurfActuel.Id);
            if (upd != null) smurfActuel = upd;
            MajInfo();
        }

        // ═══════════════════════════════════════════════════════════════
        //  DÉPLACEMENT ENNEMIS
        // ═══════════════════════════════════════════════════════════════
        private void EnemyTimer_Tick(object? s, EventArgs e)
        {
            if (gameWon || gameEnded) return;
            foreach (var en in enemies) MoveEnemy(en);
            VerifierContactEnnemis();
        }

        private void MoveEnemy(EnemyState en)
        {
            int nc = en.Col+en.DirCol, nr = en.Row+en.DirRow;
            if (en.Row == ROWS/2) nc = ((nc%COLS)+COLS)%COLS;

            if (!IsWalkable(nc,nr))
            {
                var dirs = Shuffle(new[] { new Point(1,0), new Point(-1,0), new Point(0,1), new Point(0,-1) });
                bool found = false;
                foreach (var d in dirs)
                {
                    int tc=en.Col+d.X, tr=en.Row+d.Y;
                    if (en.Row==ROWS/2) tc=((tc%COLS)+COLS)%COLS;
                    if (IsWalkable(tc,tr) && !(d.X==-en.DirCol && d.Y==-en.DirRow))
                    { en.DirCol=d.X; en.DirRow=d.Y; nc=tc; nr=tr; found=true; break; }
                }
                if (!found) { en.DirCol=-en.DirCol; en.DirRow=-en.DirRow; nc=en.Col+en.DirCol; nr=en.Row+en.DirRow; if(!IsWalkable(nc,nr)) return; }
            }
            // Attraction vers smurf niveau 3+
            if (currentLevel >= 3 && rand.Next(3) == 0)
            {
                var chase = ChaseDir(en);
                int cc=en.Col+chase.X, cr=en.Row+chase.Y;
                if (IsWalkable(cc,cr)) { nc=cc; nr=cr; en.DirCol=chase.X; en.DirRow=chase.Y; }
            }
            en.Col=nc; en.Row=nr;
        }

        private Point ChaseDir(EnemyState en)
        {
            int dc=smurfCol-en.Col, dr2=smurfRow-en.Row;
            return Math.Abs(dc)>Math.Abs(dr2) ? new Point(Math.Sign(dc),0) : new Point(0,Math.Sign(dr2));
        }

        // ═══════════════════════════════════════════════════════════════
        //  VÉRIFICATIONS
        // ═══════════════════════════════════════════════════════════════
        private void VerifierItem()
        {
            var col = new List<Item>();
            foreach (var item in items)
            {
                if (item.PositionX!=smurfCol||item.PositionY!=smurfRow) continue;
                col.Add(item);
                itemsCollectedThisLevel++;
                int pts = item is Berry ? 50 : item is RedPotion ? 80 : 100;
                currentScore += pts;
                PS(sndCollect);
                string nom = item is Berry ? "🫐 Berry" : item is RedPotion ? "🔴 Red Potion" : "🔵 Blue Potion";
                Msg($"✨ {nom} ! +{pts} pts", Color.ForestGreen);
            }
            foreach (var i in col) items.Remove(i);
            if (pbLevel != null) pbLevel.Value = Math.Min(itemsCollectedThisLevel, NbItemsReq());
        }

        private void VerifierContactEnnemis()
        {
            if (gameWon || gameEnded) return;
            foreach (var en in enemies)
            {
                if (en.Col!=smurfCol||en.Row!=smurfRow) continue;
                float mult = GameManager.GetDamageMultiplier(smurfActuel.TypeSmurf);
                int dmg = (int)(en.NiveauDanger * (en.IsBzzFly ? 3 : 5) * mult);
                smurfActuel.PointsDeVie = Math.Max(0, smurfActuel.PointsDeVie - dmg);
                GameManager.UpdateSmurf(smurfActuel);
                PS(en.IsBzzFly ? sndBzzHit : sndAttack);
                string who = en.IsBzzFly ? "🦟 BzzFly" : "🕷 Spider";
                Msg($"{who} attaque ! −{dmg} HP !", Color.FromArgb(200,30,0));
                MajInfo();
                if (smurfActuel.PointsDeVie <= 0) { GameOver(); return; }
            }
        }

        private void VerifierObjectif()
        {
            if (smurfCol!=starCol||smurfRow!=starRow) return;

            int tb = Math.Max(0, 300-secondsElapsed)*currentLevel;
            int hb = smurfActuel.PointsDeVie * 2;
            int lb = currentLevel*150;
            currentScore += tb+hb+lb;
            smurfActuel.SalsepareilleCollected++;
            GameManager.UpdateSmurf(smurfActuel);

            if (currentLevel < MAX_LEVEL)
            {
                PS(sndLevelUp);
                StopTimers();
                string msgTxt = $"🎉 Niveau {currentLevel} réussi !\n+Bonus temps:{tb}  +HP:{hb}  +Niveau:{lb}\n\nScore: {currentScore:N0}\n\n→ Niveau {currentLevel+1}: {LevelName(currentLevel+1)}";
                if (MessageBox.Show(msgTxt, $"Niveau {currentLevel} ✅", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.Cancel)
                { EnregistrerScore(false); this.Close(); return; }
                PasserNiveauSuivant();
            }
            else
            {
                gameWon = true; gameEnded = true;
                StopTimers(); bgmTimer?.Stop();
                PS(sndVictory);
                EnregistrerScore(true);
                pnlGrid?.Invalidate();
                var dlg = new GameResultDialog(true, currentScore, smurfActuel.Nom, smurfActuel.TypeSmurf, secondsElapsed);
                dlg.ShowDialog(this);
                this.Close();
            }
        }

        private void GameOver()
        {
            if (gameEnded) return;
            gameEnded = true;
            StopTimers(); bgmTimer?.Stop();
            PS(sndGameOver);
            EnregistrerScore(false);
            var dlg = new GameResultDialog(false, currentScore, smurfActuel.Nom, smurfActuel.TypeSmurf, secondsElapsed);
            dlg.ShowDialog(this);
            GameManager.ResetGame();
            this.Close();
        }

        // ═══════════════════════════════════════════════════════════════
        //  NIVEAU SUIVANT
        // ═══════════════════════════════════════════════════════════════
        private void PasserNiveauSuivant()
        {
            currentLevel++;
            gameWon=false; gameEnded=false;
            itemsCollectedThisLevel=0; secondsElapsed=0;
            _collectedDots.Clear();

            GameManager.ClearBugs(); GameManager.ClearItems();
            GameManager.GenerateLevelContent(currentLevel);

            bugs  = GameManager.GetAllBugs();
            items = GameManager.GetAvailableItems();

            smurfCol=1; smurfRow=ROWS-2;
            Array.Copy(MAZE_TEMPLATE, maze, MAZE_TEMPLATE.Length);
            EnsureFreeMazeCells();
            PlacerEnnemis();
            PlacerItemsDansLabyrinthe();
            PrerenderBackground();

            foreach (Control c in pnlInfo.Controls)
                if (c is Panel p && p.Size.Height==34) { p.BackColor=LevelColor(currentLevel); p.Invalidate(); break; }
            if (pbLevel != null) { pbLevel.Maximum=NbItemsReq(); pbLevel.Value=0; }

            // ── FIX: réinitialiser les touches bloquées entre les niveaux ──
            kLeft = kRight = kUp = kDown = false;
            StartTimers();
            MajInfo();
            Msg($"🆙 Niveau {currentLevel} — {LevelName(currentLevel)} !", Color.FromArgb(0,120,60));
            this.ActiveControl = null;
        }

        // ═══════════════════════════════════════════════════════════════
        //  SCORES & HELPERS
        // ═══════════════════════════════════════════════════════════════
        private void EnregistrerScore(bool won)
        {
            try
            {
                GameManager.SaveScore(new ScoreRecord
                {
                    PlayerName    = smurfActuel.Nom,
                    Score         = currentScore,
                    Level         = currentLevel,
                    HpRestant     = smurfActuel.PointsDeVie,
                    DatePartie    = DateTime.Now,
                    CouleurBonnet = smurfActuel.CouleurBonnet,
                    TypeSmurf     = smurfActuel.TypeSmurf,
                    DureeSecondes = secondsElapsed
                });
            }
            catch (Exception ex) { Msg($"⚠️ Score non enregistré: {ex.Message}", Color.Orange); }
        }

        private void Recharger()
        {
            bugs  = GameManager.GetAllBugs();
            items = GameManager.GetAvailableItems();
            var s = GameManager.GetSmurfById(smurfActuel.Id);
            if (s!=null) smurfActuel=s;
            PlacerEnnemis(); PlacerItemsDansLabyrinthe();
            PrerenderBackground(); pnlGrid.Invalidate();
            gameWon=false; gameEnded=false; MajInfo();
            moveTimer.Start(); enemyTimer.Start(); chronoTimer.Start();
            Msg("✅ Jeu rechargé.", Color.DarkGreen);
        }

        private void MajInfo()
        {
            if (smurfActuel==null) return;
            lblNom.Text  = $"👤 {smurfActuel.Nom}";
            int maxHp    = GameManager.GetMaxHp(smurfActuel.TypeSmurf);
            int hp       = Math.Max(0, Math.Min(maxHp, smurfActuel.PointsDeVie));
            pbHP.Maximum = maxHp;
            pbHP.Value   = hp;
            lblHP.Text   = $"HP: {hp}/{maxHp}";
            lblHP.ForeColor = hp > maxHp*0.6 ? Color.DarkGreen : hp > maxHp*0.25 ? Color.DarkOrange : Color.DarkRed;
            lblPos.Text    = $"📍({smurfCol},{smurfRow}) → ⭐({starCol},{starRow})";
            lblItems.Text  = $"🎒 {itemsCollectedThisLevel}/{NbItemsReq()} items";
            lblScore.Text  = $"⭐ Score: {currentScore:N0}";
            lblLevel.Text  = $"Objectif: {NbItemsReq()} item(s) + Sortie";
            if (pbLevel!=null) pbLevel.Value = Math.Min(itemsCollectedThisLevel, NbItemsReq());
        }

        private void MajTimer()
        {
            int m=secondsElapsed/60, s2=secondsElapsed%60;
            lblTimer.Text = $"⏱  {m:D2}:{s2:D2}";
        }

        private void Msg(string t, Color c) { if (lblMsg!=null) { lblMsg.Text=t; lblMsg.ForeColor=c; } }
        private int NbItemsReq() => currentLevel + 1;

        private static string LevelName(int l) => l switch
        {
            1 => "La Clairière", 2 => "La Forêt Dense", 3 => "Le Marais Sombre",
            4 => "La Montagne Gargamel", 5 => "Le Repaire Final", _ => "???"
        };
        private static Color LevelColor(int l) => l switch
        {
            1 => Color.FromArgb(60,160,60), 2 => Color.FromArgb(50,120,50),
            3 => Color.FromArgb(120,100,30), 4 => Color.FromArgb(160,60,120),
            5 => Color.FromArgb(80,30,120), _ => Color.FromArgb(60,60,60)
        };

        // ── Helpers UI ────────────────────────────────────────────────────
        private Label AddLbl(Panel p, string t, int x, int y, int w, int h, Font f, Color c)
        {
            var l = new Label { Text=t, Location=new Point(x,y), Size=new Size(w,h), Font=f, ForeColor=c, AutoSize=false };
            p.Controls.Add(l); return l;
        }
        private void AddSep(Panel p, int x, int y, int w)
            => p.Controls.Add(new Label { Location=new Point(x,y), Size=new Size(w,2), BorderStyle=BorderStyle.Fixed3D });
        private Button MakeBtn(string t, int x, int y, int w, int h, Color bg)
        {
            var btn = new Button { Text=t, Location=new Point(x,y), Size=new Size(w,h), BackColor=bg, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",8.5f,FontStyle.Bold), TabStop=false };
            btn.GotFocus += (s, e) => this.Focus();
            return btn;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                moveTimer?.Dispose(); enemyTimer?.Dispose(); redrawTimer?.Dispose();
                chronoTimer?.Dispose(); bgmTimer?.Dispose(); bmpBackground?.Dispose();
                sndCollect?.Dispose(); sndAttack?.Dispose(); sndBzzHit?.Dispose();
                sndVictory?.Dispose(); sndGameOver?.Dispose(); sndLevelUp?.Dispose();
                sndObstacle?.Dispose(); sndBgm?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Panel double-buffered pour éviter le clignotement</summary>
    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel() { DoubleBuffered = true; }
    }
}
