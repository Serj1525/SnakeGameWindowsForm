namespace SnakeGame {
  public class Food
  {
    #region Поля и свойства
    
    public Point Position { get; private set; }
    
    #endregion
        
    #region Методы
    
    /// <summary>
    /// Создание положения еды случайным образом в пределах игрового поля
    /// </summary>
    /// <param name="snake">Положение змеи.</param>
    public void Generate(Snake snake)
    {
      Random random = new Random();
      do
      {
        Position = new Point(random.Next(0, 16) * 50, random.Next(0, 12) * 50);
      } while (snake.body.Contains(Position));
    }
    
    /// <summary>
    /// Отрисовка на поле изображения еды.
    /// </summary>
    /// <param name="g">Графическая часть поля формы.</param>
    /// <param name="imageManager">Управление изображениями.</param>
    public void Draw(Graphics g, ImageManager imageManager)
    {
      g.DrawImage(imageManager.GetFood(), Position.X, Position.Y, 50, 50);
    }
    
    #endregion
  }
}