using System.Drawing.Drawing2D;
namespace FlappyBird;

public sealed class MainForm : AppForm
{
    internal readonly Game Game = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
    private readonly GameCanvas canvas;
    private readonly Label score;
    private bool spaceHeld;
    public MainForm() : base("Flappy Bird", "Boşluk / Yukarı: zıpla    •    R: yeni oyun    •    F12: ekran görüntüsü")
    {
        score = LabelAt("SKOR  0", 26, 120, 540, 42); score.Font = new Font(Font.FontFamily, 15, FontStyle.Bold);
        ButtonAt("Yeni Oyun / Yeniden Başlat", 640, 114, 334, StartGame);
        canvas = new GameCanvas(Game) { Bounds = new Rectangle(25, 171, 950, 430) }; Controls.Add(canvas);
        timer.Tick += (_, _) => Advance();
        KeyUp += (_, e) => { if (e.KeyCode is Keys.Space or Keys.Up) spaceHeld = false; };
        Deactivate += (_, _) => spaceHeld = false;
        FormClosed += (_, _) => timer.Dispose();
        Report("Başlamak için Yeni Oyun'a veya Boşluk'a bas.");
    }
    internal void StartGame()
    {
        Game.Reset(); spaceHeld = false; score.Text = "SKOR  0";
        Report("Oynanıyor • Engelleri geç, yere ve tavana çarpma.");
        timer.Start(); canvas.Invalidate(); ActiveControl = null;
    }
    internal void Advance()
    {
        Game.Tick(); score.Text = $"SKOR  {Game.Score}    |    HIZ  {Game.Speed:F1}";
        if (Game.State == GameState.GameOver) { timer.Stop(); Report($"Game Over • Skor: {Game.Score}. R ile yeniden başlat."); }
        canvas.Invalidate();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is Keys.Space or Keys.Up)
        {
            if (!spaceHeld) { if (Game.State != GameState.Playing) StartGame(); Game.Flap(); spaceHeld = true; }
            return true;
        }
        if (keyData == Keys.R) { StartGame(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
internal sealed class GameCanvas : Control
{
    private readonly Game game;
    public GameCanvas(Game game) { this.game = game; DoubleBuffered = true; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.FromArgb(219, 237, 249));
        using var cloud = new SolidBrush(Color.FromArgb(245, 250, 255));
        for (int i = 0; i < 4; i++) { g.FillEllipse(cloud, 45 + i * 250, 58, 110, 36); g.FillEllipse(cloud, 80 + i * 250, 43, 70, 40); }
        using var pipeBrush = new SolidBrush(Color.FromArgb(47, 135, 123));
        foreach (var pipe in game.Pipes) { g.FillRectangle(pipeBrush, pipe.Top); g.FillRectangle(pipeBrush, pipe.Bottom); }
        using var ground = new SolidBrush(Color.FromArgb(44, 58, 86)); g.FillRectangle(ground, 0, Game.GroundY, Width, Height - Game.GroundY);
        using var bird = new SolidBrush(Color.FromArgb(233, 118, 150)); g.FillEllipse(bird, game.Player.Bounds);
        g.FillEllipse(Brushes.White, Bird.X + 17, game.Player.Y + 5, 10, 10); g.FillEllipse(Brushes.Black, Bird.X + 22, game.Player.Y + 8, 4, 4);
        g.FillPolygon(Brushes.DarkOrange, [new PointF(Bird.X + 28, game.Player.Y + 14), new PointF(Bird.X + 40, game.Player.Y + 18), new PointF(Bird.X + 28, game.Player.Y + 22)]);
        if (game.State != GameState.Playing)
        {
            using var shade = new SolidBrush(Color.FromArgb(180, 24, 39, 69)); g.FillRectangle(shade, 260, 135, 450, 118);
            using var title = new Font("Segoe UI", 22, FontStyle.Bold); using var small = new Font("Segoe UI", 11);
            g.DrawString(game.State == GameState.Ready ? "Uçmaya hazır mısın?" : "GAME OVER", title, Brushes.White, 308, 148);
            g.DrawString("Boşluk: başla / zıpla   •   R: yeniden başlat", small, Brushes.White, 307, 210);
        }
    }
}
