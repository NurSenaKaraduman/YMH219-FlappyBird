using FlappyBird;
static void Check(bool condition, string name) { if (!condition) throw new Exception(name); Console.WriteLine("PASS " + name); }
var game = new Game();
Check(game.State == GameState.Ready, "Baslangic hazir"); game.Reset();
float y = game.Player.Y; game.Tick(); Check(game.Player.Y > y, "Yercekimi");
game.Flap(); game.Tick(); Check(game.Player.Y < y, "Ziplama");
game.Reset(); game.Pipes[0].Reset(80, 100); game.Tick(); Check(game.Score == 1, "Engel gecisinde skor");
game.Tick(); Check(game.Score == 1, "Ayni engelde ikinci skor yok");
game.Pipes[0].Reset(-80, 100); game.Tick(); Check(game.Pipes[0].X > 900, "Engel geri donusumu");
game.Reset(); game.Pipes[0].Reset(150, 200); game.Tick(); Check(game.State == GameState.GameOver, "Engel carpismasi");
float stoppedY = game.Player.Y; game.Tick(); Check(game.Player.Y == stoppedY, "Game Over hareketi durdurur");
game.Reset(); for (int i = 0; i < 100; i++) game.Tick(); Check(game.State == GameState.GameOver, "Zemin carpismasi");
game.Reset(); Check(game.Score == 0 && game.State == GameState.Playing, "Yeniden baslatma");
