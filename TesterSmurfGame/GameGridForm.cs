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
    /// GameGridForm — Style Pac-Man :
    ///   • Labyrinthe avec couloirs et murs (maisons/arbres Schtroumpfs)
    ///   • Smurf déplacement dans les couloirs aux flèches
    ///   • Spider/BzzFly = se déplacent aléatoirement dans les couloirs
    ///   • Items (Berry, RedPotion, BluePotion) = pastilles/bonus
    ///   • Étoile (Salsepareille) = sortie victorieuse
    ///   • Fond entièrement transparent pour les sprites
    /// </summary>
    public partial class GameGridForm : Form
    {
        // ── Constantes grille ────────────────────────────────────────────
        private const int CELL = 40;          // pixels par cellule
        private const int COLS = 19;          // colonnes du labyrinthe
        private const int ROWS = 19;          // lignes du labyrinthe
        private const int PANEL_W = 270;      // largeur panneau info
        private const int MAX_LEVEL = 5;

        // ── Labyrinthe  (0=couloir, 1=mur) ────────────────────────
        // Taille 19×19 — symétrique, avec sorties latérales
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

        // ── État du jeu ──────────────────────────────────────────────────
        private int[,] maze = new int[ROWS, COLS];
        private Smurf smurfActuel = null!;
        private List<Bug> bugs = new();
        private List<Item> items = new();

        private int smurfCol, smurfRow;    // position smurf dans la grille maze
        private int starCol, starRow;      // position étoile (objectif)

        private bool gameWon = false;
        private int currentLevel = 1, currentScore = 0;
        private int itemsCollectedThisLevel = 0, secondsElapsed = 0;
        private bool musicMuted = false;

        // ── Ennemis (fantômes style Pac-Man) ─────────────────────────────
        private class EnemyState
        {
            public int Id, Col, Row, NiveauDanger;
            public bool IsBzzFly;
            public int DirCol, DirRow;   // direction de déplacement (-1/0/1)
            public int MoveTimer;        // compteur de ticks avant déplacement
            public int MoveInterval;     // ticks entre chaque mouvement
        }
        private List<EnemyState> enemies = new();

        // ── Images ───────────────────────────────────────────────────────
        private Image? imgHouse, imgTree, imgMushR, imgMushB, imgMushG;
        private Image? imgSpider, imgBzzFly, imgBerry, imgRedPotion, imgBluePotion, imgObjectif;
        private Image? imgSmurfBas, imgSmurfHaut, imgSmurfGauche, imgSmurfDroite;

        // ── Sons ─────────────────────────────────────────────────────────
        private SoundPlayer? sndCollect, sndAttack, sndBzzHit, sndVictory;
        private SoundPlayer? sndGameOver, sndLevelUp, sndObstacle, sndBgm;
        private System.Windows.Forms.Timer? bgmTimer;

        // ── UI ───────────────────────────────────────────────────────────
        private Panel pnlGrid = null!;
        private Panel pnlInfo = null!;
        private Label lblNom = null!, lblHP = null!, lblPos = null!;
        private Label lblItems = null!, lblScore = null!, lblMsg = null!;
        private Label lblLevel = null!, lblTimer = null!;
        private ProgressBar pbHP = null!, pbLevel = null!;
        private Button btnMute = null!;

        // ── Timers ───────────────────────────────────────────────────────
        private System.Windows.Forms.Timer moveTimer = null!;
        private System.Windows.Forms.Timer enemyTimer = null!;
        private System.Windows.Forms.Timer redrawTimer = null!;
        private System.Windows.Forms.Timer chronoTimer = null!;

        // ── Input ────────────────────────────────────────────────────────
        private bool kLeft, kRight, kUp, kDown;
        private readonly Random rand = new();

        // ── Rendu ────────────────────────────────────────────────────────
        private Bitmap? bmpBackground;
        // Smurf animation
        private int smurfAnimFrame = 0;
        private int smurfDirC = 0, smurfDirR = 1; // direction courante (bas par défaut)

        public GameGridForm(int startLevel = 1)
        {
            currentLevel = Math.Clamp(startLevel, 1, MAX_LEVEL);
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { e.Handled = true; SetKey(e.KeyCode, true); };
            this.KeyUp   += (s, e) => { e.Handled = true; SetKey(e.KeyCode, false); };
            this.GotFocus += (s, e) => this.Focus();  // Garder le focus sur la form
            ChargerImages();
            ChargerSons();
            ChargerPartie();
            StartBgm();
        }

        // ═══════════════════════════════════════════════════════════════
        //  CHARGEMENT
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
            imgSmurfBas    = Load(dir, "smurf_bas.png");
            imgSmurfHaut   = Load(dir, "smurf_haut.png");
            imgSmurfGauche = Load(dir, "smurf_gauche.png");
            imgSmurfDroite = Load(dir, "smurf_droite.png");
        }

        private static Image? Load(string dir, string file)
        {
            string p = Path.Combine(dir, file);
            if (!File.Exists(p)) return null;
            return Image.FromStream(new MemoryStream(File.ReadAllBytes(p)));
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
            try { return new SoundPlayer(p); } catch { return null; }
        }
        private void PS(SoundPlayer? pl) { if (pl == null) return; try { pl.Play(); } catch { } }

        private void StartBgm()
        {
            if (sndBgm == null || musicMuted) return;
            bgmTimer = new System.Windows.Forms.Timer { Interval = 3500 };
            bgmTimer.Tick += (s, e) => { if (!musicMuted) PS(sndBgm); };
            PS(sndBgm);
            bgmTimer.Start();
        }
        private void ToggleMute()
        {
            musicMuted = !musicMuted;
            btnMute.Text = musicMuted ? "🔇 Son Off" : "🔊 Son On";
            btnMute.BackColor = musicMuted ? Color.FromArgb(120, 80, 80) : Color.FromArgb(60, 120, 60);
            if (musicMuted) bgmTimer?.Stop();
            else { bgmTimer?.Start(); PS(sndBgm); }
        }

        // ═══════════════════════════════════════════════════════════════
        //  INITIALISATION PARTIE
        // ═══════════════════════════════════════════════════════════════
        private void ChargerPartie()
        {
            var smurfs = GameManager.GetAllSmurfs();
            if (smurfs.Count == 0)
            {
                MessageBox.Show("Aucun Smurf en base !", "Pas de données",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); return;
            }
            smurfActuel = smurfs[0];
            gameWon = false;
            itemsCollectedThisLevel = 0;
            secondsElapsed = 0;

            // Copier le template de labyrinthe
            Array.Copy(MAZE_TEMPLATE, maze, MAZE_TEMPLATE.Length);

            // Positionner le Smurf en bas-gauche (couloir libre)
            smurfCol = 1; smurfRow = ROWS - 2;
            EnsureFreeMazeCells();

            // Étoile en haut-droit (loin du smurf)
            starCol = COLS - 2; starRow = 1;

            bugs  = GameManager.GetAllBugs();
            items = GameManager.GetAvailableItems();

            PlacerEnnemis();
            PlacerItemsDansLabyrinthe();

            if (pnlGrid == null) BatirInterface();
            PrerenderBackground();
            StartTimers();
            MajInfo();
            this.ActiveControl = null;  // Aucun contrôle n'a le focus, la form les reçoit
            this.Focus();  // Assurer que la form reçoit les événements clavier
        }

        /// <summary>S'assure que les cellules clés sont des couloirs (0)</summary>
        private void EnsureFreeMazeCells()
        {
            maze[smurfRow, smurfCol] = 0;
            maze[1, COLS - 2]        = 0; // position étoile
            maze[ROWS / 2, COLS / 2] = 0; // centre
        }

        private void PlacerEnnemis()
        {
            enemies.Clear();
            var corridors = GetAllCorridors();
            int speedBase = Math.Max(3, 10 - currentLevel);

            foreach (var bug in bugs)
            {
                // Choisir une position couloir aléatoire (bien loin du smurf)
                Point pos = PickCorridorFarFrom(corridors, smurfCol, smurfRow, 6);
                var dir = RandomDir(pos.X, pos.Y);

                bool isBzz = bug is BzzFly;
                int interval = isBzz ? Math.Max(2, speedBase) : speedBase;

                enemies.Add(new EnemyState
                {
                    Id = bug.Id,
                    Col = pos.X, Row = pos.Y,
                    NiveauDanger = bug.NiveauDanger,
                    IsBzzFly = isBzz,
                    DirCol = dir.X, DirRow = dir.Y,
                    MoveTimer = 0,
                    MoveInterval = interval
                });
            }
        }

        private void PlacerItemsDansLabyrinthe()
        {
            // Assigner des positions maze aux items de la DB
            var corridors = GetAllCorridors();
            int idx = 0;
            foreach (var item in items)
            {
                if (idx >= corridors.Count) break;
                // Éviter position smurf et étoile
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
                idx++;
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
            for (int attempt = 0; attempt < 200; attempt++)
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
            {
                int j = rand.Next(i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
            return arr;
        }

        private bool IsWalkable(int col, int row)
        {
            // Gestion tunnel (lignes 9 = sortie latérale)
            if (row == ROWS / 2)
            {
                col = ((col % COLS) + COLS) % COLS;
                return maze[row, col] == 0;
            }
            return col >= 0 && col < COLS && row >= 0 && row < ROWS && maze[row, col] == 0;
        }

        private bool IsEnemyAt(int col, int row)
        {
            foreach (var e in enemies)
                if (e.Col == col && e.Row == row) return true;
            return false;
        }

        // ═══════════════════════════════════════════════════════════════
        //  INTERFACE
        // ═══════════════════════════════════════════════════════════════
        private void BatirInterface()
        {
            int gPx = COLS * CELL;
            int gPy = ROWS * CELL;

            pnlGrid = new DoubleBufferedPanel
            {
                Location = new Point(0, 0),
                Size = new Size(gPx, gPy),
                BackColor = Color.Black,
                TabStop = false
            };
            pnlGrid.Paint += PnlGrid_Paint;
            pnlGrid.Click += (s, e) => this.Focus();  // Restaurer le focus au clic
            pnlGrid.GotFocus += (s, e) => this.Focus();  // Rediriger le focus à la form
            this.Controls.Add(pnlGrid);

            pnlInfo = new Panel
            {
                Location = new Point(gPx + 4, 0),
                Size = new Size(PANEL_W, gPy),
                BackColor = Color.FromArgb(238, 252, 222),
                BorderStyle = BorderStyle.FixedSingle,
                TabStop = false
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

            lblNom = AddLbl(pnlInfo, "", 8, y, W, 22, boldF, Color.FromArgb(20, 60, 200)); y += 26;
            AddLbl(pnlInfo, "Points de vie :", 8, y, 110, 20, normF, Color.DimGray); y += 20;
            pbHP = new ProgressBar { Location = new Point(8, y), Size = new Size(W, 18), Minimum = 0, Maximum = 100, Style = ProgressBarStyle.Continuous };
            pnlInfo.Controls.Add(pbHP); y += 24;
            lblHP    = AddLbl(pnlInfo, "", 8, y, W, 20, normF, Color.DarkGreen); y += 22;
            lblPos   = AddLbl(pnlInfo, "", 8, y, W, 20, normF, Color.DimGray); y += 22;
            lblItems = AddLbl(pnlInfo, "", 8, y, W, 20, normF, Color.FromArgb(80, 40, 160)); y += 22;
            AddSep(pnlInfo, 8, y, W); y += 8;
            lblScore = AddLbl(pnlInfo, "Score: 0", 8, y, W, 24, boldF, Color.FromArgb(170, 100, 0)); y += 26;
            lblTimer = AddLbl(pnlInfo, "⏱  00:00", 8, y, W, 22, boldF, Color.FromArgb(40, 90, 160)); y += 26;
            AddSep(pnlInfo, 8, y, W); y += 8;

            AddLbl(pnlInfo, "Légende :", 8, y, W, 20, boldF, Color.Black); y += 20;
            string[] leg = { "⭐ Salsepareille → Victoire !", "🫐 Berry → +HP", "🔴 Red Potion → +HP×2", "🔵 Blue Potion → +HP all", "🕷 Spider → −HP contact", "🦟 BzzFly → piqûre rapide", "🏠 Maison = MUR (obstacle)" };
            Color[] legC = { Color.FromArgb(160,110,0), Color.ForestGreen, Color.Crimson, Color.RoyalBlue, Color.FromArgb(90,20,90), Color.FromArgb(140,70,0), Color.Gray };
            for (int i = 0; i < leg.Length; i++) { AddLbl(pnlInfo, leg[i], 8, y, W, 17, normF, legC[i]); y += 17; }
            y += 6; AddSep(pnlInfo, 8, y, W); y += 8;
            AddLbl(pnlInfo, "↑↓←→  Déplacer le Smurf", 8, y, W, 17, italF, Color.SlateGray); y += 22;

            lblMsg = new Label { Location = new Point(8, y), Size = new Size(W, 56), Font = italF, ForeColor = Color.DarkGreen, AutoSize = false };
            pnlInfo.Controls.Add(lblMsg); y += 60;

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

            moveTimer = new System.Windows.Forms.Timer { Interval = 140 };
            moveTimer.Tick += MoveTimer_Tick;
            moveTimer.Start();

            // Ajuster la vitesse des ennemis selon le niveau (plus lent au début)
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
        //  RENDU PRÉ-CALCULÉ DU LABYRINTHE
        // ═══════════════════════════════════════════════════════════════
        private void PrerenderBackground()
        {
            int W = COLS * CELL, H = ROWS * CELL;
            bmpBackground?.Dispose();
            bmpBackground = new Bitmap(W, H);
            using var g = Graphics.FromImage(bmpBackground);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Fond noir Pac-Man
            g.Clear(Color.Black);

            // Dessiner chaque cellule
            for (int row = 0; row < ROWS; row++)
            {
                for (int col = 0; col < COLS; col++)
                {
                    int px = col * CELL, py = row * CELL;
                    if (maze[row, col] == 1)
                        DrawWallCell(g, px, py, row, col);
                    else
                        DrawCorridorCell(g, px, py, row, col);
                }
            }

            // Grille subtile sur les couloirs
            using var gridPen = new Pen(Color.FromArgb(20, 20, 80, 20), 0.5f);
            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    if (maze[r, c] == 0)
                        g.DrawRectangle(gridPen, c * CELL, r * CELL, CELL, CELL);
        }

        private void DrawWallCell(Graphics g, int px, int py, int row, int col)
        {
            // Couleur de mur selon niveau
            Color wallBase = currentLevel switch
            {
                1 => Color.FromArgb(30, 80, 200),
                2 => Color.FromArgb(20, 120, 60),
                3 => Color.FromArgb(100, 60, 20),
                4 => Color.FromArgb(120, 30, 120),
                _ => Color.FromArgb(60, 20, 100)
            };

            using var wallBrush = new SolidBrush(wallBase);
            g.FillRectangle(wallBrush, px, py, CELL, CELL);

            // Bordure lumineuse (style Pac-Man)
            Color borderLight = Color.FromArgb(80, 140, 255);
            if (currentLevel >= 3) borderLight = Color.FromArgb(100, 200, 100);
            if (currentLevel >= 4) borderLight = Color.FromArgb(200, 100, 200);

            bool freeTop    = row > 0 && maze[row - 1, col] == 0;
            bool freeBottom = row < ROWS - 1 && maze[row + 1, col] == 0;
            bool freeLeft   = col > 0 && maze[row, col - 1] == 0;
            bool freeRight  = col < COLS - 1 && maze[row, col + 1] == 0;

            using var pen = new Pen(borderLight, 2.5f);
            if (freeTop)    g.DrawLine(pen, px + 1, py + 1, px + CELL - 1, py + 1);
            if (freeBottom) g.DrawLine(pen, px + 1, py + CELL - 1, px + CELL - 1, py + CELL - 1);
            if (freeLeft)   g.DrawLine(pen, px + 1, py + 1, px + 1, py + CELL - 1);
            if (freeRight)  g.DrawLine(pen, px + CELL - 1, py + 1, px + CELL - 1, py + CELL - 1);

            // Décoration : maison ou arbre sur les murs, selon position
            Image? decor = null;
            int hash = (row * 31 + col * 17) % 6;
            decor = hash switch
            {
                0 => imgHouse,
                1 => imgHouse,
                2 => imgTree,
                3 => imgMushR,
                4 => imgMushB,
                _ => imgMushG
            };
            if (decor != null)
            {
                int margin = 2;
                g.DrawImage(decor, px + margin, py + margin, CELL - margin * 2, CELL - margin * 2);
            }
        }

        private void DrawCorridorCell(Graphics g, int px, int py, int row, int col)
        {
            // Sol herbeux
            Color grassColor = currentLevel switch
            {
                1 => Color.FromArgb(30, 100, 30),
                2 => Color.FromArgb(20, 80, 40),
                3 => Color.FromArgb(80, 70, 20),
                4 => Color.FromArgb(60, 20, 60),
                _ => Color.FromArgb(20, 20, 60)
            };
            using var gb = new SolidBrush(grassColor);
            g.FillRectangle(gb, px, py, CELL, CELL);

            // Petite texture d'herbe
            using var lg = new SolidBrush(Color.FromArgb(15, 80, 200, 80));
            g.FillRectangle(lg, px + 2, py + 2, CELL / 2 - 2, CELL / 2 - 2);
        }

        // ═══════════════════════════════════════════════════════════════
        //  PAINT DYNAMIQUE
        // ═══════════════════════════════════════════════════════════════
        private void PnlGrid_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Fond pré-rendu
            if (bmpBackground != null) g.DrawImage(bmpBackground, 0, 0);

            float t = Environment.TickCount64 / 1000f;

            // ── Pastilles (petits points dans les couloirs vides) ────────
            DrawDots(g);

            // ── Items ────────────────────────────────────────────────────
            foreach (var item in items)
            {
                int col = item.PositionX, row = item.PositionY;
                if (col < 0 || col >= COLS || row < 0 || row >= ROWS) continue;
                int px = col * CELL + 2, py = row * CELL + 2, sz = CELL - 4;
                float pulse = (float)(Math.Sin(t * 2.8 + item.Id) * 0.3 + 0.7);
                Color halo = item is Berry ? Color.LightGreen : item is RedPotion ? Color.LightCoral : Color.LightBlue;
                using (var hb = new SolidBrush(Color.FromArgb((int)(90 * pulse), halo)))
                    g.FillEllipse(hb, col * CELL, row * CELL, CELL, CELL);
                Image? img = item is Berry ? imgBerry : item is RedPotion ? imgRedPotion : imgBluePotion;
                if (img != null) g.DrawImage(img, px, py, sz, sz);
                else
                {
                    Color fc = item is Berry ? Color.LimeGreen : item is RedPotion ? Color.Red : Color.Blue;
                    using var sb = new SolidBrush(fc);
                    g.FillEllipse(sb, px + 4, py + 4, sz - 8, sz - 8);
                }
            }

            // ── Étoile objectif ──────────────────────────────────────────
            if (!gameWon)
            {
                int px2 = starCol * CELL, py2 = starRow * CELL;
                float p2 = (float)(Math.Sin(t * 3) * 0.4 + 0.6);
                using (var halo = new SolidBrush(Color.FromArgb((int)(150 * p2), 255, 215, 0)))
                    g.FillEllipse(halo, px2 - 6, py2 - 6, CELL + 12, CELL + 12);
                if (imgObjectif != null) g.DrawImage(imgObjectif, px2 + 2, py2 + 2, CELL - 4, CELL - 4);
                else DrawStar(g, px2 + CELL / 2, py2 + CELL / 2, 15, 7, Brushes.Gold);
                using var fS = new Font("Segoe UI", 6.5f, FontStyle.Bold);
                g.DrawString("★ Sortie!", fS, new SolidBrush(Color.FromArgb(200, 255, 200, 0)), px2 - 4, py2 + CELL);
            }

            // ── Ennemis (fantômes) ───────────────────────────────────────
            foreach (var en in enemies)
            {
                int px = en.Col * CELL, py = en.Row * CELL;
                int sz = CELL - 4;
                // Ombre
                using (var sh = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    g.FillEllipse(sh, px + 4, py + sz, sz - 4, 6);
                // Halo ennemi
                Color haloC = en.IsBzzFly ? Color.FromArgb(80, 255, 150, 0) : Color.FromArgb(80, 180, 0, 180);
                using (var hb = new SolidBrush(haloC))
                    g.FillEllipse(hb, px - 2, py - 2, CELL + 4, CELL + 4);
                // Sprite
                Image? eImg = en.IsBzzFly ? imgBzzFly : imgSpider;
                if (eImg != null) g.DrawImage(eImg, px + 2, py + 2, sz, sz);
                else
                {
                    Color fc = en.IsBzzFly ? Color.Orange : Color.DarkViolet;
                    using var sb = new SolidBrush(fc);
                    g.FillEllipse(sb, px + 4, py + 4, sz - 4, sz - 4);
                }
                // Indicateur danger
                using var fd = new Font("Segoe UI", 7f, FontStyle.Bold);
                g.DrawString($"×{en.NiveauDanger}", fd, new SolidBrush(Color.FromArgb(220, 255, 50, 50)), px + 1, py);
            }

            // ── Smurf (Pac-Man) ──────────────────────────────────────────
            {
                int px = smurfCol * CELL, py = smurfRow * CELL;
                // Ombre
                using (var sh = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    g.FillEllipse(sh, px + 6, py + CELL - 4, CELL - 12, 8);
                // Halo smurf
                using (var hb = new SolidBrush(Color.FromArgb(50, 30, 144, 255)))
                    g.FillEllipse(hb, px - 4, py - 4, CELL + 8, CELL + 8);

                // Choisir image selon direction
                Image? smImg = (smurfDirC == 0 && smurfDirR == -1) ? imgSmurfHaut
                             : (smurfDirC == 0 && smurfDirR ==  1) ? imgSmurfBas
                             : (smurfDirC == -1)                   ? imgSmurfGauche
                             : (smurfDirC ==  1)                   ? imgSmurfDroite
                             : imgSmurfBas;

                if (smImg != null) g.DrawImage(smImg, px + 1, py + 1, CELL - 2, CELL - 2);
                else
                {
                    using var sb = new SolidBrush(Color.FromArgb(30, 144, 255));
                    g.FillEllipse(sb, px + 4, py + 4, CELL - 8, CELL - 8);
                }

                // Barre HP au-dessus du smurf
                int hpW = (int)((smurfActuel?.PointsDeVie ?? 100) / 100f * (CELL - 4));
                using (var bg = new SolidBrush(Color.FromArgb(160, 120, 0, 0)))
                    g.FillRectangle(bg, px + 2, py - 7, CELL - 4, 5);
                Color hpC = (smurfActuel?.PointsDeVie ?? 100) > 60 ? Color.LimeGreen
                          : (smurfActuel?.PointsDeVie ?? 100) > 25 ? Color.Orange : Color.Red;
                using (var hpb = new SolidBrush(Color.FromArgb(220, hpC)))
                    g.FillRectangle(hpb, px + 2, py - 7, hpW, 5);
            }

            // ── HUD superposé ─────────────────────────────────────────────
            using var fHud = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var sbHud = new SolidBrush(Color.FromArgb(210, 255, 215, 0));
            g.DrawString($"⭐ {currentScore:N0}", fHud, sbHud, 4, 4);
            int m = secondsElapsed / 60, s = secondsElapsed % 60;
            g.DrawString($"⏱ {m:D2}:{s:D2}", fHud, sbHud, 4, 20);
        }

        // ── Pastilles Pac-Man dans les couloirs libres ────────────────────
        private readonly HashSet<(int, int)> _collectedDots = new();

        private void DrawDots(Graphics g)
        {
            for (int row = 0; row < ROWS; row++)
            {
                for (int col = 0; col < COLS; col++)
                {
                    if (maze[row, col] != 0) continue;
                    if (_collectedDots.Contains((col, row))) continue;
                    if (HasItemAt(col, row)) continue;
                    if (col == smurfCol && row == smurfRow) continue;
                    if (col == starCol  && row == starRow)  continue;

                    // Petite pastille jaune
                    int px = col * CELL + CELL / 2 - 3;
                    int py = row * CELL + CELL / 2 - 3;
                    using var sb = new SolidBrush(Color.FromArgb(160, 255, 220, 80));
                    g.FillEllipse(sb, px, py, 6, 6);
                }
            }
        }

        private bool HasItemAt(int col, int row)
        {
            foreach (var it in items)
                if (it.PositionX == col && it.PositionY == row) return true;
            return false;
        }

        private static void DrawStar(Graphics g, int cx, int cy, int outer, int inner, Brush brush)
        {
            var pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double a = Math.PI / 2 + i * Math.PI / 5;
                double r = i % 2 == 0 ? outer : inner;
                pts[i] = new PointF(cx + (float)(r * Math.Cos(a)), cy - (float)(r * Math.Sin(a)));
            }
            g.FillPolygon(brush, pts);
        }

        // ═══════════════════════════════════════════════════════════════
        //  DÉPLACEMENT SMURF (style Pac-Man : case par case)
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
            if (gameWon) return;

            int dc = 0, dr = 0;
            if (kLeft)  { dc = -1; dr = 0; }
            else if (kRight) { dc =  1; dr = 0; }
            else if (kUp)    { dc =  0; dr = -1; }
            else if (kDown)  { dc =  0; dr =  1; }
            else return;

            int nc = smurfCol + dc, nr = smurfRow + dr;

            // Tunnel latéral (ligne centrale)
            if (smurfRow == ROWS / 2)
            {
                nc = ((nc % COLS) + COLS) % COLS;
            }

            if (!IsWalkable(nc, nr))
            {
                PS(sndObstacle);
                Msg("🏠 Mur ! Trouvez un couloir.", Color.FromArgb(130, 80, 20));
                return;
            }

            smurfDirC = dc; smurfDirR = dr;
            smurfCol = nc; smurfRow = nr;

            // Collecter pastille
            _collectedDots.Add((smurfCol, smurfRow));

            // Mettre à jour DB position
            GameManager.MoveSmurf(smurfActuel.Id, smurfCol, smurfRow);

            VerifierItem();
            VerifierContactEnnemis();
            VerifierObjectif();

            var upd = GameManager.GetSmurfById(smurfActuel.Id);
            if (upd != null) smurfActuel = upd;
            MajInfo();
        }

        // ═══════════════════════════════════════════════════════════════
        //  DÉPLACEMENT ENNEMIS (fantômes Pac-Man)
        // ═══════════════════════════════════════════════════════════════
        private void EnemyTimer_Tick(object? s, EventArgs e)
        {
            if (gameWon) return;
            foreach (var en in enemies) MoveEnemy(en);
            VerifierContactEnnemis();
        }

        private void MoveEnemy(EnemyState en)
        {
            // Tentative direction courante
            int nc = en.Col + en.DirCol;
            int nr = en.Row + en.DirRow;

            // Tunnel
            if (en.Row == ROWS / 2) nc = ((nc % COLS) + COLS) % COLS;

            if (!IsWalkable(nc, nr))
            {
                // Changer direction : essayer toutes les directions
                var dirs = Shuffle(new[] {
                    new Point(1,0), new Point(-1,0),
                    new Point(0,1), new Point(0,-1)
                });
                bool found = false;
                foreach (var d in dirs)
                {
                    int tc = en.Col + d.X, tr = en.Row + d.Y;
                    if (en.Row == ROWS / 2) tc = ((tc % COLS) + COLS) % COLS;
                    if (IsWalkable(tc, tr) && !(d.X == -en.DirCol && d.Y == -en.DirRow))
                    {
                        en.DirCol = d.X; en.DirRow = d.Y;
                        nc = tc; nr = tr; found = true; break;
                    }
                }
                if (!found) // Demi-tour
                {
                    en.DirCol = -en.DirCol; en.DirRow = -en.DirRow;
                    nc = en.Col + en.DirCol; nr = en.Row + en.DirRow;
                    if (!IsWalkable(nc, nr)) return;
                }
            }

            // Légère attraction vers le smurf (niveau 3+)
            if (currentLevel >= 3 && rand.Next(3) == 0)
            {
                var chase = ChaseDir(en);
                int cc = en.Col + chase.X, cr = en.Row + chase.Y;
                if (IsWalkable(cc, cr)) { nc = cc; nr = cr; en.DirCol = chase.X; en.DirRow = chase.Y; }
            }

            en.Col = nc; en.Row = nr;
        }

        private Point ChaseDir(EnemyState en)
        {
            int dc = smurfCol - en.Col, dr = smurfRow - en.Row;
            if (Math.Abs(dc) > Math.Abs(dr))
                return new Point(Math.Sign(dc), 0);
            else
                return new Point(0, Math.Sign(dr));
        }

        // ═══════════════════════════════════════════════════════════════
        //  VÉRIFICATIONS
        // ═══════════════════════════════════════════════════════════════
        private void VerifierItem()
        {
            var col = new List<Item>();
            foreach (var item in items)
            {
                if (item.PositionX != smurfCol || item.PositionY != smurfRow) continue;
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
            if (gameWon) return;
            foreach (var en in enemies)
            {
                if (en.Col != smurfCol || en.Row != smurfRow) continue;
                int dmg = en.NiveauDanger * (en.IsBzzFly ? 3 : 5);
                smurfActuel.PointsDeVie = Math.Max(0, smurfActuel.PointsDeVie - dmg);
                GameManager.UpdateSmurf(smurfActuel);
                PS(en.IsBzzFly ? sndBzzHit : sndAttack);
                string who = en.IsBzzFly ? "🦟 BzzFly" : "🕷 Spider";
                Msg($"{who} attaque ! −{dmg} HP !", Color.FromArgb(200, 30, 0));
                MajInfo();
                if (smurfActuel.PointsDeVie <= 0) { GameOver(); return; }
            }
        }

        private void VerifierObjectif()
        {
            if (smurfCol != starCol || smurfRow != starRow) return;

            int tb = Math.Max(0, 300 - secondsElapsed) * currentLevel;
            int hb = smurfActuel.PointsDeVie * 2;
            int lb = currentLevel * 150;
            currentScore += tb + hb + lb;
            smurfActuel.SalsepareilleCollected++;
            GameManager.UpdateSmurf(smurfActuel);

            if (currentLevel < MAX_LEVEL)
            {
                PS(sndLevelUp);
                StopTimers();
                string msg = $"🎉 Niveau {currentLevel} réussi !\n+Bonus temps:{tb}  +HP:{hb}  +Niveau:{lb}\n\nScore: {currentScore:N0}\n\n→ Niveau {currentLevel + 1}: {LevelName(currentLevel + 1)}";
                if (MessageBox.Show(msg, $"Niveau {currentLevel} ✅", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.Cancel)
                { SaveAndClose(); return; }
                PasserNiveauSuivant();
            }
            else
            {
                gameWon = true; StopTimers(); bgmTimer?.Stop();
                PS(sndVictory);
                EnregistrerScore();
                string msg = $"🏆 FÉLICITATIONS {smurfActuel.Nom} !\n\nTous les {MAX_LEVEL} niveaux terminés !\n🌿 Salsepareilles: {smurfActuel.SalsepareilleCollected}\n🎯 Score FINAL: {currentScore:N0}\n\nScore enregistré !";
                Msg(msg, Color.FromArgb(0, 130, 0));
                pnlGrid?.Invalidate();
                MessageBox.Show(msg, "🏆 VICTOIRE !", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GameOver()
        {
            StopTimers(); bgmTimer?.Stop();
            PS(sndGameOver);
            EnregistrerScore();
            MessageBox.Show($"💀 {smurfActuel.Nom} KO !\nNiveau {currentLevel} | Score: {currentScore:N0}", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            GameManager.ResetGame();
            this.Close();
        }

        // ═══════════════════════════════════════════════════════════════
        //  NIVEAU SUIVANT
        // ═══════════════════════════════════════════════════════════════
        private void PasserNiveauSuivant()
        {
            currentLevel++;
            gameWon = false; itemsCollectedThisLevel = 0; secondsElapsed = 0;
            _collectedDots.Clear();

            GameManager.ClearBugs(); GameManager.ClearItems();
            var rng = new Random(); int dm = currentLevel;

            for (int i = 0; i < currentLevel; i++)
                GameManager.AddItem(new Berry { PositionX = 0, PositionY = 0, PointsDeSoin = rng.Next(1, 11) });
            GameManager.AddItem(new RedPotion { PositionX = 0, PositionY = 0, PointsDeSoin = rng.Next(10, 51) });
            if (currentLevel >= 2)
                GameManager.AddItem(new BluePotion { PositionX = 0, PositionY = 0, PointsDeSoinGlobal = rng.Next(1, 21) });

            // Nombre d'ennemis: 1-2 spiders, 0-1 buzzfly par niveau
            for (int i = 0; i < 1 + currentLevel / 3; i++)
                GameManager.AddSpider(new Spider
                {
                    Nom = $"Araignée {i + 1}", PositionX = 0, PositionY = 0,
                    NiveauDanger = Math.Min(8, 2 + rng.Next(1, 3) * dm),
                    EstVenimeux = currentLevel >= 4, Vitesse = Math.Min(3, currentLevel / 2 + 1)
                });
            // Beaucoup moins de BzzFlies: 1 au niveau 1, 2 au niveau 3, 3 au niveau 5
            for (int i = 0; i < 1 + (currentLevel - 1) / 2; i++)
                GameManager.AddBzzFly(new BzzFly
                {
                    Nom = $"BzzFly {i + 1}", PositionX = 0, PositionY = 0,
                    NiveauDanger = Math.Min(7, 2 + rng.Next(1, 3) * dm),
                    PeutVoler = true, Bruit = "Bzzzz",
                    VitesseVol = Math.Min(15, 3 + currentLevel)
                });

            bugs = GameManager.GetAllBugs();
            items = GameManager.GetAvailableItems();

            smurfCol = 1; smurfRow = ROWS - 2;
            Array.Copy(MAZE_TEMPLATE, maze, MAZE_TEMPLATE.Length);
            EnsureFreeMazeCells();
            PlacerEnnemis();
            PlacerItemsDansLabyrinthe();
            PrerenderBackground();

            // Mettre à jour bandeau niveau dans pnlInfo
            foreach (Control c in pnlInfo.Controls)
                if (c is Panel p && p.Size.Height == 34) { p.BackColor = LevelColor(currentLevel); p.Invalidate(); break; }
            if (pbLevel != null) { pbLevel.Maximum = NbItemsReq(); pbLevel.Value = 0; }

            StartTimers();
            MajInfo();
            Msg($"🆙 Niveau {currentLevel} — {LevelName(currentLevel)} !", Color.FromArgb(0, 120, 60));
            this.ActiveControl = null;  // Aucun contrôle n'a le focus, la form les reçoit
            this.Focus();  // Restaurer le focus pour continuer à recevoir les entrées clavier
        }

        // ═══════════════════════════════════════════════════════════════
        //  SCORES & HELPERS
        // ═══════════════════════════════════════════════════════════════
        private void EnregistrerScore()
        {
            try
            {
                GameManager.SaveScore(new ScoreRecord
                {
                    PlayerName = smurfActuel.Nom, Score = currentScore,
                    Level = currentLevel, HpRestant = smurfActuel.PointsDeVie,
                    DatePartie = DateTime.Now, CouleurBonnet = smurfActuel.CouleurBonnet
                });
            }
            catch (Exception ex)
            {
                Msg($"⚠️ Impossible d'enregistrer le score: {ex.Message}", Color.Orange);
            }
        }
        private void SaveAndClose() { EnregistrerScore(); this.Close(); }

        private void Recharger()
        {
            bugs = GameManager.GetAllBugs();
            items = GameManager.GetAvailableItems();
            var s = GameManager.GetSmurfById(smurfActuel.Id);
            if (s != null) smurfActuel = s;
            PlacerEnnemis(); PlacerItemsDansLabyrinthe();
            PrerenderBackground(); pnlGrid.Invalidate();
            gameWon = false; MajInfo();
            moveTimer.Start(); enemyTimer.Start(); chronoTimer.Start();
            Msg("✅ Jeu rechargé.", Color.DarkGreen);
        }

        private void MajInfo()
        {
            if (smurfActuel == null) return;
            lblNom.Text = $"👤 {smurfActuel.Nom}" + (smurfActuel.EstGrandSchtroumpf ? " ★" : "");
            int hp = Math.Max(0, Math.Min(100, smurfActuel.PointsDeVie));
            pbHP.Value = hp;
            lblHP.Text = $"HP: {hp}/100";
            lblHP.ForeColor = hp > 60 ? Color.DarkGreen : hp > 25 ? Color.DarkOrange : Color.DarkRed;
            lblPos.Text = $"📍({smurfCol},{smurfRow}) → ⭐({starCol},{starRow})";
            lblItems.Text = $"🎒 {itemsCollectedThisLevel}/{NbItemsReq()} items";
            lblScore.Text = $"⭐ Score: {currentScore:N0}";
            lblLevel.Text = $"Objectif: {NbItemsReq()} item(s) + Sortie";
            if (pbLevel != null) pbLevel.Value = Math.Min(itemsCollectedThisLevel, NbItemsReq());
        }

        private void MajTimer()
        {
            int m = secondsElapsed / 60, s = secondsElapsed % 60;
            lblTimer.Text = $"⏱  {m:D2}:{s:D2}";
        }

        private void Msg(string t, Color c) { lblMsg.Text = t; lblMsg.ForeColor = c; }
        private int NbItemsReq() => currentLevel + 1;

        private static string LevelName(int l) => l switch
        {
            1 => "La Clairière", 2 => "La Forêt Dense", 3 => "Le Marais Sombre",
            4 => "La Montagne Gargamel", 5 => "Le Repaire Final", _ => "???"
        };
        private static Color LevelColor(int l) => l switch
        {
            1 => Color.FromArgb(60, 160, 60), 2 => Color.FromArgb(50, 120, 50),
            3 => Color.FromArgb(120, 100, 30), 4 => Color.FromArgb(160, 60, 120),
            5 => Color.FromArgb(80, 30, 120), _ => Color.FromArgb(60, 60, 60)
        };

        // ── Helpers UI ────────────────────────────────────────────────────
        private Label AddLbl(Panel p, string t, int x, int y, int w, int h, Font f, Color c)
        {
            var l = new Label { Text = t, Location = new Point(x, y), Size = new Size(w, h), Font = f, ForeColor = c, AutoSize = false };
            p.Controls.Add(l); return l;
        }
        private void AddSep(Panel p, int x, int y, int w)
            => p.Controls.Add(new Label { Location = new Point(x, y), Size = new Size(w, 2), BorderStyle = BorderStyle.Fixed3D });
        private Button MakeBtn(string t, int x, int y, int w, int h, Color bg)
        {
            var btn = new Button { Text = t, Location = new Point(x, y), Size = new Size(w, h), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), TabStop = false };
            btn.GotFocus += (s, e) => this.Focus();  // Rediriger le focus à la form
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

    // ═══════════════════════════════════════════════════════════════
    //  PANEL AVEC DOUBLE BUFFERING (évite le clignotement)
    // ═══════════════════════════════════════════════════════════════
    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
        }
    }
}