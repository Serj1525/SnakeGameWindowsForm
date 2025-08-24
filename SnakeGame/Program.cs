namespace SnakeGame
{
  static class Program
  {
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
      ApplicationConfiguration.Initialize();
      Game game = new Game(); // Создаем экземпляр Game
      Application.Run(game.GameForm); // Запускаем форму
    }
  }
}