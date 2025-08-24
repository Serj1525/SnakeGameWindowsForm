namespace SnakeGame
{
  public class SnakeGame : Form
  {
    private Game game;

    public SnakeGame(Game gameInstance)
    {
      game = gameInstance;
      this.Text = "SnakeGameWindowsForm";
      this.BackgroundImage = Image.FromFile("Picture/Background/defaultbackground.jpg");
      this.BackgroundImageLayout = ImageLayout.Stretch;
      this.Width = 820;
      this.Height = 650;
      this.DoubleBuffered = true;
      // Устанавливаем свойства формы для масштабирования
      this.FormBorderStyle = FormBorderStyle.Fixed3D;
      this.FormBorderStyle = FormBorderStyle.FixedSingle;
      this.AutoSize = true; // Выключаем авторазмер
      this.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; // Закрепляем форму к краям
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      game.Draw(e.Graphics);
    }
  }
}