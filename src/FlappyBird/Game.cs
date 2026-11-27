namespace FlappyBird;
public enum GameState { Ready, Playing, GameOver }

public sealed class Bird
{
    public const float X = 150, Size = 30;
    public float Y { get; private set; }
    public float Velocity { get; private set; }
    public RectangleF Bounds => new(X, Y, Size, Size);
    public void Reset() { Y = 175; Velocity = 0; }
    public void Flap() => Velocity = -6.8f;
    public void Update() { Velocity += 0.34f; Y += Velocity; }
}
public sealed class PipePair
{
    public const int Width = 68, Gap = 160;
    public float X { get; private set; }
    public int GapY { get; private set; }
    public bool Scored { get; set; }
    public RectangleF Top => new(X, 0, Width, GapY);
    public RectangleF Bottom => new(X, GapY + Gap, Width, Game.GroundY - GapY - Gap);
    public void Reset(float x, int gapY) { X = x; GapY = gapY; Scored = false; }
    public void Move(float speed) => X -= speed;
}
public sealed class Game
{
    public const int Width = 950, GroundY = 390;
    private readonly Random random = new();
    public Bird Player { get; } = new();
    public PipePair[] Pipes { get; } = [new(), new(), new()];
    public int Score { get; private set; }
    public float Speed => 3.1f + Math.Min(Score, 20) * 0.08f;
    public GameState State { get; private set; }
    public Game() { Reset(); State = GameState.Ready; }
    public void Reset()
    {
        Score = 0; Player.Reset();
        for (int i = 0; i < Pipes.Length; i++) Pipes[i].Reset(650 + i * 330, random.Next(55, 180));
        State = GameState.Playing;
    }
    public void Flap() { if (State == GameState.Playing) Player.Flap(); }
    public void Tick()
    {
        if (State != GameState.Playing) return;
        Player.Update();
        foreach (var pipe in Pipes)
        {
            pipe.Move(Speed);
            if (Player.Bounds.IntersectsWith(pipe.Top) || Player.Bounds.IntersectsWith(pipe.Bottom)) State = GameState.GameOver;
            if (!pipe.Scored && pipe.X + PipePair.Width < Bird.X) { pipe.Scored = true; Score++; }
            if (pipe.X + PipePair.Width < 0) pipe.Reset(Pipes.Max(p => p.X) + 330, random.Next(55, 180));
        }
        if (Player.Y < 0 || Player.Y + Bird.Size >= GroundY) State = GameState.GameOver;
    }
}
